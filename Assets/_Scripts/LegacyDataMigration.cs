using System;
using System.IO;
using UnityEngine;

/// <summary>
/// One-time move of user data from the folder used before the publisher was renamed
/// (<c>LocalLow/I5UCC/&lt;productName&gt;</c>) into the current <c>Application.persistentDataPath</c>.
/// Runs before the first scene loads, so no service has touched the new folder yet.
/// Entries that already exist at the new location are left alone.
/// </summary>
internal static class LegacyDataMigration
{
    private const string LegacyCompanyName = "I5UCC";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Run()
    {
        try
        {
            var newRoot = Application.persistentDataPath;
            var localLow = Path.GetDirectoryName(Path.GetDirectoryName(newRoot));
            if (string.IsNullOrEmpty(localLow)) return;

            var oldRoot = Path.Combine(localLow, LegacyCompanyName, Application.productName);
            if (!Directory.Exists(oldRoot)) return;
            if (string.Equals(Path.GetFullPath(oldRoot), Path.GetFullPath(newRoot), StringComparison.OrdinalIgnoreCase)) return;

            Directory.CreateDirectory(newRoot);
            var moved = 0;

            foreach (var dir in Directory.GetDirectories(oldRoot))
            {
                var dest = Path.Combine(newRoot, Path.GetFileName(dir));
                if (Directory.Exists(dest) || File.Exists(dest)) continue;
                Directory.Move(dir, dest);
                moved++;
            }

            foreach (var file in Directory.GetFiles(oldRoot))
            {
                var name = Path.GetFileName(file);
                // Unity's own Player.log / Player-prev.log are per-run and not worth carrying over.
                if (name.StartsWith("Player", StringComparison.OrdinalIgnoreCase) && name.EndsWith(".log", StringComparison.OrdinalIgnoreCase)) continue;
                var dest = Path.Combine(newRoot, name);
                if (File.Exists(dest) || Directory.Exists(dest)) continue;
                File.Move(file, dest);
                moved++;
            }

            if (moved > 0)
            {
                Debug.Log($"[LegacyDataMigration] Moved {moved} item(s) from '{oldRoot}' to '{newRoot}'.");
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[LegacyDataMigration] Could not move data from the legacy folder: {e}");
        }
    }
}
