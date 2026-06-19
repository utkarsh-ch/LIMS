using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using NCLims.Business.FileParsers;
using NCLims.Models;
using NCLims.Models.Enums;
using Xunit;

namespace NCLims.Data.AcquisitionService.Tests
{
    public class ReadADataFileTest

    {
        [Fact]
        public void ReadADataFile()
        {
            var fileText = File.ReadAllText("c:/159215 - Test (2).txt");
            var stringReader = new StringReader(fileText);


            while (true)
            {
                var line = stringReader.ReadLine();
                if (line == null) break;
                Debug.WriteLine(line);
            }
        }

        [Fact]
        public void ReadAndParseGcmsDataFile()
        {
            try
            {
                //var fileText = File.ReadAllText("c:/Northcoast/Debugging/148157 NewTerps.txt");
                //var compressed = RawDataFile.Compress(fileText);
                //var uncompressed = RawDataFile.Decompress(compressed);

                var fileBytes = File.ReadAllBytes("c:/Northcoast/Debugging/148157 NewTerps.txt");
                var fileText = System.Text.Encoding.UTF8.GetString(fileBytes);



                var parser = RawDataFileParser.Create(InstrumentFileParserType.ShimadzuGcMs);
                var y = parser.Parse(fileText);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [Fact]
        public void ReadAndParseHplcDataFile()
        {
            try
            {
                var fileText = File.ReadAllText("c:/Northcoast/Debugging/159215 - POT.txt");

                var parser = RawDataFileParser.Create(InstrumentFileParserType.ShimadzuHplc);
                var x = parser.ParseFileInfo(fileText);
                var y = parser.Parse(fileText);
            }
            catch (Exception ex)
            {

                throw;
            }
        }


    }
}
