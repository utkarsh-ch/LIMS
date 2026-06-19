//using Blazored.Toast.Services;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Components;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using NCLims.Business.FileParsers;
//using NCLims.Models.Enums;
//using NCLims.Utilities.HmacAuthentication;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
////using Microsoft.CodeAnalysis.VisualBasic.Syntax;

//namespace NCLims.App.Controllers;
//[Microsoft.AspNetCore.Mvc.Route("api/Sudoku")]
//[Authorize(AuthenticationSchemes = HmacAuthenticationDefaults.AuthenticationScheme)]
//public class SudokuController : Controller
//{
//    private readonly SudokuFileParser _sudokuFileParser;
//    public SudokuController(SudokuFileParser sudokuFileParser)
//    {
//        _sudokuFileParser = sudokuFileParser;
//    }

//    [HttpPost("Import/{tableId}/{stateId}/{labId}")]
//    public async Task<IActionResult> Import(IEnumerable<IFormFile> files, int tableId, int stateId, int labId)
//    {
//        try
//        {
//            var file = files.FirstOrDefault();
//            await using var stream = new MemoryStream();
//            await file.CopyToAsync(stream);
//            var bytes = stream.ToArray();
//            var errors = new List<string>();

//            switch (tableId)
//            {
//                case (int)SudokuTablesEnum.AnalyteLimit:
//                    errors = await _sudokuFileParser.ProcessAnalyteLimits(bytes, tableId, stateId, labId);
//                    break;
//                case (int)SudokuTablesEnum.AnalyteStateFileFormat:
//                    errors = await _sudokuFileParser.ProcessAnalyteStateFileFormat(bytes, tableId, stateId, labId);
//                    break;
//                case (int)SudokuTablesEnum.InstrumentTypeAnalyteLoq:
//                    errors = await _sudokuFileParser.ProcessInstrumentTypeAnalyteLoq(bytes, tableId, stateId, labId);
//                    break;
//                case (int)SudokuTablesEnum.AnalyteCoAFormat:
//                    errors = await _sudokuFileParser.ProcessAnalyteCoAFormat(bytes, tableId, stateId, labId);
//                    break;
//                case (int)SudokuTablesEnum.DefaultManifestSampleType:
//                    errors = await _sudokuFileParser.ProcessDefaultManifestSampleType(bytes, tableId, stateId, labId);
//                    break;
//                case (int)SudokuTablesEnum.NeededBy:
//                    errors = await _sudokuFileParser.ProcessNeededBy(bytes, tableId);
//                    break;
//            }
//            if (errors.Any())
//            {
//                return BadRequest(errors);
//            }
//            else
//            {
//                return Ok(errors);
//            }
//        }
//        catch (System.Exception ex)
//        {

//            var errors =  new List<string> {$"{ex.Message}, {ex.InnerException?.Message}"};
//            return BadRequest(errors);
//        }
//    }

//}

