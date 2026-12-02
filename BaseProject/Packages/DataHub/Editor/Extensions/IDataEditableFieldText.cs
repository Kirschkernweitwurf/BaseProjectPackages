using UnityEditor;

namespace Base.DataHubPackage.Editor.Extensions
{
    /// <summary>
    /// A field text column whose cells are text boxes, so a designer writes the text right in the table. The
    /// table hands over what was typed. Writing it, with an undo step of its own, is the extension's job, since
    /// such a text often lives outside the asset, like in a string table. An edit reaches its own row only.
    /// </summary>
    public interface IDataEditableFieldText : IDataFieldText
    {
        /// <summary>
        /// False for a field that can't take a text yet, like a localized string without a key. Its cell shows
        /// read-only text then. Called on repaint, so keep it cheap.
        /// </summary>
        /// <param name="property">The property of the field on one asset.</param>
        /// <returns>True when <see cref="SetText"/> can write the field.</returns>
        bool CanEdit(SerializedProperty property);

        /// <summary>Writes the text typed into the cell of <paramref name="property"/>.</summary>
        /// <param name="property">The property of the field on one asset.</param>
        /// <param name="text">The new text.</param>
        void SetText(SerializedProperty property, string text);
    }
}