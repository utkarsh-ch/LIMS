using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System;
using NCLims.Business.FileStorage;
using NCLims.Data;
using Microsoft.AspNetCore.Authorization;
using NCLims.Business.Lims6000.LabAssets;
using NCLims.Utilities.HmacAuthentication;

namespace NCLims.App.Controllers
{
    [Route("api/labdocument")]
    [Authorize(AuthenticationSchemes = HmacAuthenticationDefaults.AuthenticationScheme)]
    [Produces("application/json")]
    public class LabDocumentFileUploadController : BaseController
    {
        private readonly ILabDocumentService _labDocumentService;

        public LabDocumentFileUploadController(
            NCLimsContextFactory ctxFactory,
            ILabDocumentService labDocumentService) : base(ctxFactory)
        {
            _labDocumentService = labDocumentService;
        }

        [HttpPost("UploadLabAssetTypeFile/{labId}/{LabDocumentId}/{Version?}")]
        public async Task<IActionResult> UploadLabAssetTypeFile(IEnumerable<IFormFile> files, int labId, int LabDocumentId, string? Version)
        {
            var file = files.FirstOrDefault();

            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded or the file is empty.");
            }

            var date = DateTime.Now;
            await using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            var bytes = stream.ToArray();
            var errors = new List<string>();

            try
            {
                var labDocument = await _labDocumentService.GetLabAssetTypeDocument(LabDocumentId);

                var result = _labDocumentService.AddDocument(labId, file.FileName, bytes, Version, date);
                labDocument.DocumentVersions.Add(result);

                await _labDocumentService.UpsertLabAssetTypeLabDocument(labDocument);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest("Failed to upload document.");
            }
        }

        [HttpPost("UploadLabAssetFile/{labId}/{LabDocumentId}/{Version?}")]
        public async Task<IActionResult> UploadLabAssetFile(IEnumerable<IFormFile> files, int labId, int LabDocumentId, string? Version)
        {
            var file = files.FirstOrDefault();

            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded or the file is empty.");
            }

            var date = DateTime.Now;
            await using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            var bytes = stream.ToArray();
            var errors = new List<string>();

            try
            {
                var labDocument = await _labDocumentService.GetLabAssetDocument(LabDocumentId);

                var result = _labDocumentService.AddDocument(labId, file.FileName, bytes, Version, date);
                labDocument.DocumentVersions.Add(result);

                await _labDocumentService.UpsertLabAssetLabDocument(labDocument);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest("Failed to upload document.");
            }
        }

    }
}
