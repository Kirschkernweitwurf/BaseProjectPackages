using System;
using System.Reflection;
using Base.AttributesPackage;
using UnityEditor;

namespace Base.DataHubPackage.Editor.Table
{
    /// <summary>
    /// Turns a serialized field into a column title: its <see cref="LabelAttribute"/> when it names one, like the
    /// inspector shows, else its name. An auto-property with <c>[field: SerializeField]</c> is stored as
    /// "&lt;Electrified&gt;k__BackingField", which no designer should have to read, so that wrapper is stripped once
    /// here.
    /// </summary>
    internal static class DataColumnLabel
    {
        private const string BackingFieldEnd = ">k__BackingField";
        private const char BackingFieldStart = '<';

        // A label that starts with it is computed from a member in the inspector, which a column title can't be.
        private const char MemberPrefix = '$';

        /// <summary>The title of a field's column: its plain <see cref="LabelAttribute"/> or its name.</summary>
        /// <param name="field">The serialized field.</param>
        /// <returns>The title.</returns>
        internal static string Of(FieldInfo field)
        {
            LabelAttribute label = field.GetCustomAttribute<LabelAttribute>();

            return label == null
                || string.IsNullOrEmpty(label.Text)
                || label.Text[0] == MemberPrefix
                    ? Clean(field.Name)
                    : label.Text;
        }

        /// <summary>The readable title for a serialized field name.</summary>
        /// <param name="fieldName">The name as the serializer stores it.</param>
        /// <returns>The title, nicified the way the inspector does it.</returns>
        internal static string Clean(string fieldName) => ObjectNames.NicifyVariableName(StripBackingField(fieldName));

        private static string StripBackingField(string fieldName)
        {
            if (string.IsNullOrEmpty(fieldName)
                || fieldName[0] != BackingFieldStart
                || !fieldName.EndsWith(BackingFieldEnd, StringComparison.Ordinal))
                return fieldName;

            return fieldName.Substring(1, fieldName.Length - 1 - BackingFieldEnd.Length);
        }
    }
}