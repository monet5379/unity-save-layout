using System;
using System.IO;
using UnityEngine;

namespace SaveLayout
{
    /// <summary>
    /// Write to .tmp then replace/move into place. Temps are never cloud canonicals.
    /// </summary>
    public static class AtomicFile
    {
        public static void Write(string path, string contents)
        {
            if (string.IsNullOrEmpty(path))
                throw new ArgumentException("path is required", nameof(path));

            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            var tempPath = path + ".tmp";
            try
            {
                File.WriteAllText(tempPath, contents ?? string.Empty);

                if (File.Exists(path))
                {
                    var backupTemp = path + ".bak_tmp";
                    try
                    {
                        File.Replace(tempPath, path, backupTemp);
                    }
                    finally
                    {
                        if (File.Exists(backupTemp))
                        {
                            try { File.Delete(backupTemp); }
                            catch (Exception e)
                            {
                                Debug.LogWarning($"[SaveLayout] Failed to delete replace backup temp: {e.Message}");
                            }
                        }
                    }
                }
                else
                {
                    File.Move(tempPath, path);
                }
            }
            catch
            {
                // Leave existing Main untouched; clean temp if present.
                try
                {
                    if (File.Exists(tempPath))
                        File.Delete(tempPath);
                }
                catch
                {
                    // ignore cleanup failure
                }

                throw;
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    try { File.Delete(tempPath); }
                    catch
                    {
                        // ignore
                    }
                }
            }
        }

        public static string TryReadAllText(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return null;
            return File.ReadAllText(path);
        }

        public static void DeleteIfExists(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return;
            File.Delete(path);
        }
    }
}
