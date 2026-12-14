using System;
using System.Linq;
using UnityEditor;

namespace Base.DataHubPackage.Editor.Validation
{
    /// <summary>
    /// Names the assets an import, move or delete changed on disk, so a cache can forget just those instead of
    /// everything it read.
    /// </summary>
    internal sealed class DataImportWatcher : AssetPostprocessor
    {
        /// <summary>Raised with the paths of the imported, deleted and moved assets, old paths included.</summary>
        internal static event Action<string[]> Changed;

#region Unity Callbacks
        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets,
            string[] movedAssets, string[] movedFromAssetPaths)
        {
            if (Changed == null)
                return;

            Changed.Invoke(importedAssets.Concat(deletedAssets).Concat(movedAssets).Concat(movedFromAssetPaths)
                .ToArray());
        }
#endregion
    }
}