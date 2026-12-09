using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace Base.DataHubPackage.Editor.Lists
{
    /// <summary>
    /// The one text box for the counts of a list tab. It knows the line it edits, so a typed count lands on that
    /// line, also when lines before it come or go before the count is written.
    /// </summary>
    internal sealed class DataCountBox
    {
        private const string ControlName = "Base.DataHubPackage.CountBox";
        private const string MixedText = "-";

        private static readonly GUIContent Number = new();

        private readonly DataTextBox _box = new(ControlName);

        private object _line;

        /// <summary>
        /// Draws the count of one line: the number or the text box while the line is typed into. A click on the
        /// number starts typing.
        /// </summary>
        /// <param name="area">Where the count sits.</param>
        /// <param name="line">What tells the line apart from every other line, compared by value.</param>
        /// <param name="count">The count the line shows.</param>
        /// <param name="isMixed">True when the selected assets have different counts.</param>
        /// <param name="style">The style of the number.</param>
        /// <param name="typed">The typed count, when this returns true.</param>
        /// <returns>True when a count was typed for this line in this event.</returns>
        internal bool TryDraw(Rect area, object line, int count, bool isMixed, GUIStyle style, out int typed)
        {
            typed = count;

            if (!_box.IsEditing
                || !Equals(_line, line))
            {
                DrawNumber(area, line, count, isMixed, style);
                return false;
            }

            EDataTextBoxResult result = _box.Draw(area, style);

            if (result == EDataTextBoxResult.Editing)
                return false;

            string text = _box.Text;
            bool isChanged = _box.IsChanged;

            _line = null;
            _box.End();

            // Text that is no number keeps the count, like any number field.
            return result != EDataTextBoxResult.Cancel
                && isChanged
                && ExpressionEvaluator.Evaluate(text, out typed);
        }

        private void DrawNumber(Rect area, object line, int count, bool isMixed, GUIStyle style)
        {
            Event current = Event.current;

            string text = isMixed
                ? MixedText
                : count.ToString(CultureInfo.InvariantCulture);

            if (current.type == EventType.Repaint)
            {
                Number.text = text;
                style.Draw(area, Number, false, false, false, false);
            }

            EditorGUIUtility.AddCursorRect(area, MouseCursor.Text);

            if (current.type != EventType.MouseDown
                || current.button != 0
                || !area.Contains(current.mousePosition))
                return;

            // Mixed counts start empty, so the typed number sets every selected asset to it.
            _line = line;

            _box.Begin(isMixed
                ? string.Empty
                : text);

            current.Use();
        }
    }
}