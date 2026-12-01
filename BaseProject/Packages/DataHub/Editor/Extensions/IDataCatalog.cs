using System;

namespace Base.DataHubPackage.Editor.Extensions
{
    /// <summary>
    /// Marks <see cref="TargetType"/> as a catalog: an asset that lists every asset of a kind, like a save catalog
    /// or a collection book. Being listed there says nothing about whether an asset is used, so the usage checks
    /// look past it.
    /// </summary>
    public interface IDataCatalog
    {
        /// <summary>The catalog type, including derived types.</summary>
        Type TargetType { get; }
    }
}