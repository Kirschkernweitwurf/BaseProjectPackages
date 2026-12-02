using System;
using System.Collections.Generic;
using Base.DataHubPackage.Editor.Extensions;

namespace Base.DataHubPackage.Editor.Table
{
    /// <summary>
    /// What the column builder asks about each field while it walks a type: whether the table hides it, and
    /// which extensions, if any, show it as text.
    /// </summary>
    internal readonly struct DataFieldRules
    {
        private readonly Func<Type, List<IDataFieldText>> _fieldTextsFor;
        private readonly Func<string, bool> _isHidden;

        /// <summary>Bundles the two lookups.</summary>
        /// <param name="fieldTextsFor">The extensions that show a field type as text, empty for none.</param>
        /// <param name="isHidden">True for a field path the table leaves out.</param>
        internal DataFieldRules(Func<Type, List<IDataFieldText>> fieldTextsFor, Func<string, bool> isHidden)
        {
            _fieldTextsFor = fieldTextsFor;
            _isHidden = isHidden;
        }

        /// <summary>The extensions that show <paramref name="fieldType"/> as text, one column each.</summary>
        /// <param name="fieldType">The declared type of a field.</param>
        /// <returns>The extensions in column order. Empty for none.</returns>
        internal List<IDataFieldText> FieldTextsFor(Type fieldType) => _fieldTextsFor(fieldType);

        /// <summary>True when the table leaves the field at <paramref name="path"/> out.</summary>
        /// <param name="path">The property path of the field.</param>
        /// <returns>True to skip the field.</returns>
        internal bool IsHidden(string path) => _isHidden(path);
    }
}