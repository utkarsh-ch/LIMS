using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NCLims.Business;
using NCLims.Business.FileStorage;
using NCLims.Data;
using NCLims.Models;
using NCLims.Utilities.HmacAuthentication;

namespace NCLims.App.Controllers;

[Route("api/upload")]
[Authorize(AuthenticationSchemes = HmacAuthenticationDefaults.AuthenticationScheme)]
public class UploadController : BaseController
{
    public IWebHostEnvironment HostingEnvironment { get; set; }
    private readonly AzureFileStorageFolder _azureFileStorageFolder;
    private readonly IFileStorageService _fileStorageService;

    public UploadController(IWebHostEnvironment hostingEnvironment, NCLimsContextFactory ctxFactory, AzureFileStorageFolder azureFileStorageFolder, IFileStorageService fileStorageService) : base(ctxFactory)
    {
        _azureFileStorageFolder = azureFileStorageFolder;
        _fileStorageService = fileStorageService;
        HostingEnvironment = hostingEnvironment;
    }

    [HttpPost("SaveClientLogo/{clientId}")]
    public async Task<IActionResult> SaveClientLogo(int clientId, IEnumerable<IFormFile> files)
    {
        try
        {
            var file = files.FirstOrDefault();
            byte[] bytes = null;

            if (file != null)
            {
                await using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                bytes = stream.ToArray();
            }
            else
                bytes = null;



            await using var ctx = _ctxFactory.Create;
            var client = await ctx.Clients
                .Where(c => c.Id == clientId).Include(x => x.FileStorage)
                .SingleOrDefaultAsync();

            string folderpath = Path.Combine(Lab.Slug, _azureFileStorageFolder.ClientLogoFolder);
            var fileStorage = _fileStorageService.SaveFile(folderpath, file.FileName, bytes);
            try
            {
                //client.Logo = bytes;
                if (client.FileStorage == null)
                {
                    client.FileStorage = fileStorage;
                }
                else
                {
                    _fileStorageService.DeleteFile(client.FileStorage);
                    client.FileStorage.FileName = fileStorage.FileName;
                    client.FileStorage.NewFileName = fileStorage.NewFileName;
                    client.FileStorage.FolderPath = fileStorage.FolderPath;
                    client.FileStorage.FileModifiedOn = DateTime.UtcNow;
                }
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _fileStorageService.DeleteFile(fileStorage);
                Response.StatusCode = 500;
                await Response.WriteAsync(ex.Message);
            }
        }
        catch (System.Exception ex)
        {
            Response.StatusCode = 500;
            await Response.WriteAsync(ex.Message);
        }
        return new EmptyResult();
    }

    [HttpPost("SaveSampleImage/{sampleId}")]
    public async Task<IActionResult> SaveSampleImage(int sampleId, IEnumerable<IFormFile> files)
    {
        try
        {
            var file = files.FirstOrDefault();
            byte[] bytes = null;

            if (file != null)
            {
                await using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                bytes = stream.ToArray();
            }
            else
                bytes = null;

            await using var ctx = _ctxFactory.Create;
            var sample = await ctx.Samples
                .Include(x => x.FileStorage)
                .Where(s => 
                    s.Id == sampleId
                    && s.LabId == Lab.Id)
                .SingleOrDefaultAsync();

            var folderpath = Path.Combine(Lab.Slug, _azureFileStorageFolder.SampleFolder);
            var fileStorage = _fileStorageService.SaveFile(folderpath, file.FileName, bytes);

            try
            {
                if (sample.FileStorage == null)
                {
                    sample.FileStorage = fileStorage;
                }
                else
                {
                    _fileStorageService.DeleteFile(sample.FileStorage);
                    sample.FileStorage.FileName = fileStorage.FileName;
                    sample.FileStorage.NewFileName = fileStorage.NewFileName;
                    sample.FileStorage.FolderPath = fileStorage.FolderPath;
                    sample.FileStorage.FileModifiedOn = DateTime.UtcNow;
                }

                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _fileStorageService.DeleteFile(fileStorage);
                Response.StatusCode = 500;
                await Response.WriteAsync(ex.Message);
            }
        }
        catch (System.Exception ex)
        {
            Response.StatusCode = 500;
            await Response.WriteAsync(ex.Message);
        }
        return new EmptyResult();
    }
}