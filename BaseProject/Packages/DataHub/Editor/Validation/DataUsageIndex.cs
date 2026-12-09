using System;
using System.Collections.Generic;
using Base.DataHubPackage.Editor.AssetActions;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Base.DataHubPackage.Editor.Validation
{
    /// <summary>
    /// Which assets other data assets or scenes refer to. Data assets are read as they are loaded, not from
    /// the saved dependency data, so a card added to a deck counts as used before the deck is saved. Scenes
    /// are read from the dependency data, once per rebuild, because they change rarely and are expensive to
    /// open. Collections and catalogs are left out, also on the way from a scene: every card is in its collection
    /// and its catalog, which says nothing about whether it is played. Reading an asset is the slow part and an edit
    /// changes only one or a few, so an asset is read again only once its dirty count moved.
    /// </summary>
    internal sealed class DataUsageIndex
    {
        private readonly DataAssetIndex _assets;
        private readonly DataHubRegistry _registry;

        private const string ScenesFilter = "t:Scene";

        private readonly Dictionary<string, (int Edits, List<Object> References)> _readOwners = new();

        private HashSet<string> _sceneDependencies;
        private HashSet<Object> _used;

        /// <summary>Creates the index over the project's data assets.</summary>
        /// <param name="assets">The assets of the project.</param>
        /// <param name="registry">The extensions, to tell collections apart.</param>
        internal DataUsageIndex(DataAssetIndex assets, DataHubRegistry registry)
        {
            _assets = assets;
            _registry = registry;
        }

        /// <summary>Forgets what the data assets hold, after an edit. Scenes are kept until the next rebuild.</summary>
        internal void Clear() => _used = null;

        /// <summary>Forgets what the assets at <paramref name="paths"/> hold, before they are saved.</summary>
        /// <param name="paths">The assets about to be saved.</param>
        internal void Forget(string[] paths)
        {
            foreach (string path in paths)
                _readOwners.Remove(path);
        }

        /// <summary>Forgets everything, after the project changed on disk.</summary>
        internal void ClearAll()
        {
            _used = null;
            _sceneDependencies = null;
            _readOwners.Clear();
        }

        /// <summary>True when another data asset that is not a collection refers to <paramref name="asset"/>.</summary>
        /// <param name="asset">The asset to look for.</param>
        /// <returns>True when it is used.</returns>
        internal bool IsUsed(Object asset)
        {
            _used ??= Collect();
            _sceneDependencies ??= CollectSceneDependencies();

            return _used.Contains(asset)
                || _sceneDependencies.Contains(AssetDatabase.GetAssetPath(asset));
        }

        private HashSet<Object> Collect()
        {
            HashSet<Object> used = new();

            foreach (DataAssetEntry entry in _assets.Entries)
            {
                if (IsListType(entry.Type))
                    continue;

                Object owner = AssetDatabase.LoadMainAssetAtPath(entry.Path);

                if (owner != null)
                    used.UnionWith(ReferencesOf(owner, entry.Path));
            }

            return used;
        }

        // Every edit counts up the asset's dirty count, also one that is not saved yet or one undone. A save sets it
        // back to zero, which is why a saved asset is forgotten.
        private List<Object> ReferencesOf(Object owner, string path)
        {
            int edits = EditorUtility.GetDirtyCount(owner);

            if (_readOwners.TryGetValue(path, out (int Edits, List<Object> References) known)
                && known.Edits == edits)
                return known.References;

            List<Object> references = new();
            CollectReferences(owner, references);
            _readOwners[path] = (edits, references);
            return references;
        }

        // Follows the scenes step by step and stops at a collection or a catalog: a scene that shows a catalog,
        // like a collection book, would otherwise count every asset in it as used.
        private HashSet<string> CollectSceneDependencies()
        {
            HashSet<string> lists = new();

            foreach (DataAssetEntry entry in _assets.Entries)
            {
                if (IsListType(entry.Type))
                    lists.Add(entry.Path);
            }

            HashSet<string> reached = new();
            Queue<string> open = new();

            foreach (string guid in AssetDatabase.FindAssets(ScenesFilter, new[] { DataAssetActions.AssetsRoot }))
            {
                string scene = AssetDatabase.GUIDToAssetPath(guid);

                if (reached.Add(scene))
                    open.Enqueue(scene);
            }

            while (open.Count > 0)
            {
                foreach (string dependency in AssetDatabase.GetDependencies(open.Dequeue(), false))
                {
                    if (reached.Add(dependency)
                        && !lists.Contains(dependency))
                        open.Enqueue(dependency);
                }
            }

            return reached;
        }

        private bool IsListType(Type type) => _registry.IsCollectionType(type)
            || _registry.IsCatalogType(type);

        private static void CollectReferences(Object owner, List<Object> references)
        {
            using SerializedObject serialized = new(owner);
            SerializedProperty iterator = serialized.GetIterator();

            while (iterator.Next(true))
            {
                if (iterator.propertyType != SerializedPropertyType.ObjectReference)
                    continue;

                Object value = iterator.objectReferenceValue;

                // A reference to itself, like a card pointing at its own upgrade slot, is no use by others.
                if (value != null
                    && value != owner)
                    references.Add(value);
            }
        }
    }
}