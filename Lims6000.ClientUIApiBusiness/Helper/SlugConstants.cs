namespace Lims6000.ClientUIApiBusiness.Helper
{
    /// <summary>
    /// Constants for Slug values used throughout the application
    /// </summary>
    public static class SlugConstants
    {
        /// <summary>
        /// Assay.Slug constants (replaces Panel.Slug)
        /// </summary>
        public static class Assays
        {
            /// <summary>
            /// Cannabinoids Flower assay
            /// </summary>
            public const string CANNABINOID_FLOWER = "POTF";

            /// <summary>
            /// Cannabinoids PP (Processed Product) assay
            /// </summary>
            public const string CANNABINOID_PP = "POTP";

            /// <summary>
            /// Alias for cannabinoid queries (matches both POTF and POTP)
            /// </summary>
            public const string POTENCY = "POT"; // Used for partial match queries

            /// <summary>
            /// Terpenes assay
            /// </summary>
            public const string TERPENES = "TERPS";

            /// <summary>
            /// Microbials assay
            /// </summary>
            public const string MICROBIALS = "MICRO";

            /// <summary>
            /// Moisture Content assay
            /// </summary>
            public const string MOISTURE_CONTENT = "MC";

            /// <summary>
            /// Water Activity assay
            /// </summary>
            public const string WATER_ACTIVITY = "WA";

            /// <summary>
            /// Foreign Matter assay
            /// </summary>
            public const string FOREIGN_MATTER = "FM";

            /// <summary>
            /// Heavy Metals assay
            /// </summary>
            public const string HEAVY_METALS = "HM";

            /// <summary>
            /// Pesticides and Mycotoxins combined assay
            /// </summary>
            public const string PESTICIDES_MYCOTOXINS = "PEST_MYCO";

            /// <summary>
            /// Residual Solvents assay
            /// </summary>
            public const string RESIDUAL_SOLVENTS = "RSA";

            /// <summary>
            /// Virus assay
            /// </summary>
            public const string VIRUS = "VIR";

            /// <summary>
            /// Plant Sex assay
            /// </summary>
            public const string PLANT_SEX = "SEX";

            /// <summary>
            /// Elemental Analysis assay
            /// </summary>
            public const string ELEMENTAL_ANALYSIS = "EA";

            /// <summary>
            /// Total Sulfur assay
            /// </summary>
            public const string TOTAL_SULFUR = "SULF";

            /// <summary>
            /// Total Nitrogen assay
            /// </summary>
            public const string TOTAL_NITROGEN = "NITRO";

            /// <summary>
            /// Conversion Oil assay
            /// </summary>
            public const string CONVERSION_OIL = "CO";

            /// <summary>
            /// Chemical Residue GC assay
            /// </summary>
            public const string CHEMICAL_RESIDUE_GC = "CRGC";

            /// <summary>
            /// Chemical Residue LC assay
            /// </summary>
            public const string CHEMICAL_RESIDUE_LC = "CRLC";

            /// <summary>
            /// Chemical Residue LC1 assay
            /// </summary>
            public const string CHEMICAL_RESIDUE_LC1 = "CRLC1";

            /// <summary>
            /// Chemical Residue LC2 assay
            /// </summary>
            public const string CHEMICAL_RESIDUE_LC2 = "CRLC2";

            /// <summary>
            /// Homogeneity assay
            /// </summary>
            public const string HOMOGENEITY = "HOM";

            /// <summary>
            /// Vitamin E Acetate assay
            /// </summary>
            public const string VITAMIN_E_ACETATE = "VEA_MCT";

            /// <summary>
            /// Dispensary Plant Material assays
            /// </summary>
            public const string DISPENSARY_PLANT_MATERIAL = "DPM";
        }

        /// <summary>
        /// Panel.Slug constants (DEPRECATED - use Assays instead)
        /// </summary>
        [Obsolete("Use Assays instead - Panel model has been replaced by Assay model")]
        public static class Panels
        {
            /// <summary>
            /// Potency panels
            /// </summary>
            public const string POTENCY = "POT";

            /// <summary>
            /// Terpenes panels
            /// </summary>
            public const string TERPENES = "TERPS";

            /// <summary>
            /// Microbials panels
            /// </summary>
            public const string MICROBIALS = "MICRO";

            /// <summary>
            /// Moisture Content panels
            /// </summary>
            public const string MOISTURE_CONTENT = "MC";

            /// <summary>
            /// Water Activity panels
            /// </summary>
            public const string WATER_ACTIVITY = "WA";

            /// <summary>
            /// Foreign Matter panels
            /// </summary>
            public const string FOREIGN_MATTER = "FM";

            /// <summary>
            /// Dispensary Plant Material panels
            /// </summary>
            public const string DISPENSARY_PLANT_MATERIAL = "DPM";
        }

        /// <summary>
        /// Lab.Slug constants
        /// </summary>
        public static class Labs
        {
            /// <summary>
            /// North Coast Testing Laboratory - Ohio
            /// </summary>
            public const string NCTL_OHIO = "NCTL";

            /// <summary>
            /// North Coast Testing Laboratory - Michigan
            /// </summary>
            public const string NCTL_MICHIGAN = "NCTLM";
        }

        /// <summary>
        /// ManifestSampleType.Slug constants
        /// </summary>
        public static class ManifestSampleTypes
        {
            /// <summary>
            /// Flower sample type
            /// </summary>
            public const string FLOWER = "FLOWER";

            /// <summary>
            /// Concentrate sample type
            /// </summary>
            public const string CONCENTRATE = "CONC";
        }

        /// <summary>
        /// State filter constants
        /// </summary>
        public static class States
        {
            /// <summary>
            /// Ohio state
            /// </summary>
            public const string OHIO = "OH";

            /// <summary>
            /// Michigan state
            /// </summary>
            public const string MICHIGAN = "MI";
        }

        /// <summary>
        /// Test category constants
        /// </summary>
        public static class TestCategories
        {
            /// <summary>
            /// Dispensary Plant Material test category
            /// </summary>
            public const string DPM = "Dispensary Plant Material";
        }
    }
}