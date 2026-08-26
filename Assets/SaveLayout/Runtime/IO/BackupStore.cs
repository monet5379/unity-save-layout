using System;
using System.IO;
using UnityEngine;

namespace SaveLayout
{
    /// <summary>
    /// Local recovery only. Do not register Backup/ as cloud canonical files.
    /// </summary>
    public static class BackupStore
    {
        public static string BackupProfile(int slotIndex, string sourcePath)
        {
            if (string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath))
                return null;

            SavePaths.EnsureBackupDirectory();
            var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var destName = $"{stamp}_Profile{slotIndex}{(SaveLayoutConfig.UseDevSuffix ? "_Dev" : string.Empty)}.json";
            var destPath = Path.Combine(SavePaths.BackupDirectory, destName);

            File.Copy(sourcePath, destPath, overwrite: true);
            try
            {
                File.Delete(sourcePath);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveLayout] Backed up profile {slotIndex} but failed to delete source: {e.Message}");
            }

            return destPath;
        }

        public static string BackupSide(int slotIndex, string sourcePath)
        {
            if (string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath))
                return null;

            SavePaths.EnsureBackupDirectory();
            var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var destName = $"{stamp}_Profile{slotIndex}_Side{(SaveLayoutConfig.UseDevSuffix ? "_Dev" : string.Empty)}.json";
            var destPath = Path.Combine(SavePaths.BackupDirectory, destName);

            File.Copy(sourcePath, destPath, overwrite: true);
            try
            {
                File.Delete(sourcePath);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveLayout] Backed up side {slotIndex} but failed to delete source: {e.Message}");
            }

            return destPath;
        }
    }
}
