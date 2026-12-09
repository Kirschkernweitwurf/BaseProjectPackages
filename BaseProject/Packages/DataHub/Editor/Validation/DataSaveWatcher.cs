using System;
using UnityEditor;

namespace Base.DataHubPackage.Editor.Validation
{
    /// <summary>
    /// Names the assets about to be saved. A save sets an asset's dirty count back to zero and is no project change,
    /// so a cache that tells an edited asset by its dirty count has to forget a saved one.
    /// </summary>
    internal sealed class DataSaveWatcher : AssetModificationProcessor
    {
        /// <summary>Raised with the paths of the assets about to be saved.</summary>
        internal static event Action<string[]> Saving;

        private static string[] OnWillSaveAssets(string[] paths)
        {
            Saving?.Invoke(paths);
            return paths;
        }
    }
}