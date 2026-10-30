using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SaveLayout
{
    public static class SavePaths
    {
        public static string RootDirectory => Application.persistentDataPath;

        public static string BackupDirectory => Path.Combine(RootDirectory, "Backup");

        static string DevSuffix => SaveLayoutConfig.UseDevSuffix ? "_Dev" : string.Empty;

        public static string MetaFileName =>
            $"{SaveLayoutConfig.ProductName}_Meta{DevSuffix}.json";

        public static string MetaPath => Path.Combine(RootDirectory, MetaFileName);

        public static string ProfileFileName(int slotIndex) =>
            $"{SaveLayoutConfig.ProductName}_Profile{slotIndex}{DevSuffix}.json";

        public static string ProfilePath(int slotIndex) =>
            Path.Combine(RootDirectory, ProfileFileName(slotIndex));

        public static string SideFileName(int slotIndex) =>
            $"{SaveLayoutConfig.ProductName}_Profile{slotIndex}_Side{DevSuffix}.json";

        public static string SidePath(int slotIndex) =>
            Path.Combine(RootDirectory, SideFileName(slotIndex));

        public static IReadOnlyList<string> GetCanonicalPaths()
        {
            var list = new List<string> { MetaPath };
            for (var i = 0; i < SaveLayoutConfig.SlotCount; i++)
            {
                list.Add(ProfilePath(i));
                list.Add(SidePath(i));
            }

            return list;
        }

        /// <summary>
        /// Meta or Profile Main only. Side alone does not count as an existing layout.
        /// </summary>
        public static bool AnyLayoutFileExists()
        {
            if (File.Exists(MetaPath))
                return true;
            for (var i = 0; i < SaveLayoutConfig.SlotCount; i++)
            {
                if (File.Exists(ProfilePath(i)))
                    return true;
            }

            return false;
        }

        public static void EnsureBackupDirectory()
        {
            if (!Directory.Exists(BackupDirectory))
                Directory.CreateDirectory(BackupDirectory);
        }
    }
}
