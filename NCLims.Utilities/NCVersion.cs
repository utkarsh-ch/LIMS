using System;
using System.Diagnostics.CodeAnalysis;

namespace NCLims.Utilities
{
    public class NcVersion
    {
        [NotNull] private readonly string _versionString;
        [NotNull] protected internal readonly Version Version;
        public int Major => Version.Major;
        public int Minor => Version.Minor;
        public int Revision => Version.Build;
        public NcVersion([NotNull] string ncVersion)
        {
            _versionString = ncVersion ?? throw new ArgumentNullException(nameof(ncVersion));
            if (!Version.TryParse(ncVersion, out Version))
                throw new ArgumentOutOfRangeException(nameof(ncVersion), $"{ncVersion} is not a valid version");
        }

        public int CompareTo(string otherVersion)
        {
            return Version.CompareTo(otherVersion);
        }

        public int CompareTo(NcVersion otherVersion)
        {
            return CompareTo(otherVersion.ToString());
        }

        public NcVersion Clone()
        {
            return new NcVersion(_versionString);
        }

        public override string ToString()
        {
            return Version.ToString();
        }

        public static bool TryParse(string version, out NcVersion ncVersion)
        {
            try
            {
                ncVersion =  new NcVersion(version);
                return true;
            }
            catch (Exception e)
            {
                ncVersion = null;
                return false;
            }
        }
    }
}
