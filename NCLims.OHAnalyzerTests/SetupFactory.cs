using NCLims.Business;
using NCLims.Models;

namespace NCLims.OHAnalyzerTests
{
    public class SetupFactory
    {
        public static SampleGraph.AliquotInfo CreateAliquotInfo(
            double? extractionVolumeL,
            double? dilution,
            double? wetWeightG,
            double instrumentLoq,
            double measuredResult,
            string itemTypeName,
            double scaleFactor = 1,
            double? moistureContentPc = null)
        {
            var itemType = new ItemType { Name = itemTypeName };

            var replicate = new ReplicateResult
            {
                MeasuredResult = measuredResult,
                InstrumentLLoq = instrumentLoq,
            };

            var aliquotInfo = new SampleGraph.AliquotInfo
            {
                ExtractionVolumeL = extractionVolumeL,
                FinalDilutionFactor = dilution,
                WetWeightG = wetWeightG,
                IsPlantMaterial = itemTypeName == "Plant",
                MoistureContentPc = moistureContentPc,
                ScaleFactor = scaleFactor
            };

            var sample = new Sample();
            var samplePanel = new SamplePanel();
            var samplePanelAnalyte = new SamplePanelAnalyte();
            var itemCategory = new ItemCategory();

            aliquotInfo.ReplicateResult = replicate;
            replicate.SamplePanelAnalyte = samplePanelAnalyte;
            samplePanelAnalyte.SamplePanel = samplePanel;
            samplePanel.Sample = sample;
            sample.ItemCategory = itemCategory;
            itemCategory.ItemType = itemType;

            return aliquotInfo;
        }

        public static SamplePanel CreateSamplePanelForMicrobials(
            double? sampleWeightG,
            double? extractionVolumeL,
            double? dilution,
            int? manualCount,
            double instrumentLoq,
            double? upperLimit,
            string analyteCas)
        {
            var samplePanelAnalyte = new SamplePanelAnalyte();
            var samplePanel = new SamplePanel();
            var analyte = new Analyte();
            var analyteLimit = new AnalyteLimit();

            analyteLimit.UpperLimit = upperLimit;
            analyte.Cas = analyteCas;
            samplePanel.Dilution = dilution;
            samplePanel.ExtractionVolume = extractionVolumeL;
            samplePanel.SampleWeight = sampleWeightG;
            samplePanelAnalyte.ManualCount = manualCount;

            samplePanelAnalyte.SamplePanel = samplePanel;
            samplePanel.SamplePanelAnalytes.Add(samplePanelAnalyte);
            samplePanelAnalyte.Analyte = analyte;
            analyte.AnalyteLimits.Add(analyteLimit);

            return samplePanel;
        }

        public static SamplePanel CreateSamplePanelForHeavyMetals(
            double? sampleWeightG,
            double? extractionVolumeL,
            double? dilution,
            double? manualResult,
            double instrumentLoq,
            double? upperLimit,
            string analyteCas)
        {
            var samplePanelAnalyte = new SamplePanelAnalyte();
            var samplePanel = new SamplePanel();
            var analyte = new Analyte();
            var analyteLimit = new AnalyteLimit();
            var instrumentAnalyteLoq = new InstrumentTypeAnalyteLoq();

            analyteLimit.UpperLimit = upperLimit;
            analyte.Cas = analyteCas;
            samplePanel.Dilution = dilution;
            samplePanel.ExtractionVolume = extractionVolumeL;
            samplePanel.SampleWeight = sampleWeightG;
            samplePanelAnalyte.ManualResult = manualResult;
            instrumentAnalyteLoq.InstrumentLLoq = instrumentLoq;

            samplePanelAnalyte.SamplePanel = samplePanel;
            samplePanel.SamplePanelAnalytes.Add(samplePanelAnalyte);
            samplePanelAnalyte.Analyte = analyte;
            analyte.AnalyteLimits.Add(analyteLimit);
            analyte.InstrumentTypeAnalyteLoqs.Add(instrumentAnalyteLoq);
            instrumentAnalyteLoq.Analyte = analyte;

            return samplePanel;
        }

    }


}
