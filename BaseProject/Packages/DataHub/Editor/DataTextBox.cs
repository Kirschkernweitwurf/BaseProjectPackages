using UnityEditor;
using UnityEngine;

namespace Base.DataHubPackage.Editor
{
    /// <summary>
    /// A text box for one value at a time, like a table cell or the count of a list line. Its owner remembers what
    /// it edits, so the typed text always lands there. With a box for every value, Unity matched a commit to its box
    /// by control ID. Those IDs move as soon as rows or lines come, go or draw other controls, which wrote values
    /// into other cells.
    /// </summary>
    internal sealed class DataTextBox
    {
        private const char EnterCharacter = '\n';
        private const char ReturnCharacter = '\r';
        private const char TabCharacter = '\t';

        private readonly string _controlName;

        private int _controlId;
        private bool _isFocusPending;
        private string _startText;

        /// <summary>Creates a box.</summary>
        /// <param name="controlName">A name no other control of the window has, so the box knows its focus.</param>
        internal DataTextBox(string controlName) => _controlName = controlName;

        /// <summary>True while a value is being edited.</summary>
        internal bool IsEditing { get; private set; }

        /// <summary>The text in the box.</summary>
        internal string Text { get; private set; }

        /// <summary>True when the text differs from the text the edit began with.</summary>
        internal bool IsChanged => Text != _startText;

        /// <summary>Where the box was last drawn, in screen space, so a click outside of it ends the edit.</summary>
        internal Rect ScreenRect { get; private set; }

        /// <summary>
        /// Takes the control ID of a box while nothing is edited, so the controls drawn after it keep their IDs when
        /// an edit starts or ends.
        /// </summary>
        /// <param name="style">The style of the box.</param>
        internal static void DrawIdle(GUIStyle style)
        {
            using (new EditorGUI.DisabledScope(true))
                EditorGUI.TextField(Rect.zero, string.Empty, style);
        }

        /// <summary>Starts an edit. The box takes the focus on its next draw.</summary>
        /// <param name="text">The value as editable text.</param>
        internal void Begin(string text)
        {
            IsEditing = true;
            Text = text;
            _startText = text;
            _controlId = 0;
            _isFocusPending = true;
            ScreenRect = default;

            // Unity's text editor keeps the typed text of the control that had the focus. Dropping the focus lets
            // the next draw end that edit, so the box starts with this value's text.
            GUIUtility.keyboardControl = 0;
        }

        /// <summary>Stops editing without writing anything.</summary>
        internal void End()
        {
            bool hasFocus = _controlId != 0
                && GUIUtility.keyboardControl == _controlId;

            IsEditing = false;
            Text = null;
            _startText = null;
            _controlId = 0;
            _isFocusPending = false;
            ScreenRect = default;

            if (!hasFocus)
                return;

            GUIUtility.keyboardControl = 0;
            EditorGUIUtility.editingTextField = false;
        }

        /// <summary>Draws the box over the edited value and reads the keys that end the edit.</summary>
        /// <param name="rect">Where the value sits, one line high.</param>
        /// <param name="style">The style of the box.</param>
        /// <returns>What the user asked for in this event.</returns>
        internal EDataTextBoxResult Draw(Rect rect, GUIStyle style)
        {
            Event current = Event.current;
            EDataTextBoxResult result = EDataTextBoxResult.Editing;

            // Read before the box, which would use Enter and Escape for its own editing state.
            if (current.type == EventType.KeyDown
                && HasFocus()
                && TryReadKey(current, out result))
                current.Use();

            // Drawn in every event, also when the edit just ended, so the controls after it keep their IDs.
            GUI.SetNextControlName(_controlName);
            Text = EditorGUI.TextField(rect, Text, style);

            if (current.type == EventType.Repaint)
                ScreenRect = GUIUtility.GUIToScreenRect(rect);

            if (result != EDataTextBoxResult.Editing)
                return result;

            if (GUI.GetNameOfFocusedControl() == _controlName)
            {
                _controlId = GUIUtility.keyboardControl;
                _isFocusPending = false;

                return EDataTextBoxResult.Editing;
            }

            // Asked again until the box has it, since a named control can only take the focus once it was drawn.
            if (_isFocusPending)
            {
                EditorGUI.FocusTextInControl(_controlName);
                return EDataTextBoxResult.Editing;
            }

            // Another control took the focus or the box got another control ID because the controls before it
            // changed. Either way the text belongs to the value the edit began on.
            return EDataTextBoxResult.Commit;
        }

        // Some platforms send Enter and Tab as a key event and again as a character event.
        private static bool TryReadKey(Event current, out EDataTextBoxResult result)
        {
            if (current.keyCode == KeyCode.Return
                || current.keyCode == KeyCode.KeypadEnter
                || current.character == EnterCharacter
                || current.character == ReturnCharacter)
            {
                result = EDataTextBoxResult.Commit;
                return true;
            }

            if (current.keyCode == KeyCode.Escape)
            {
                result = EDataTextBoxResult.Cancel;
                return true;
            }

            if (current.keyCode == KeyCode.Tab
                || current.character == TabCharacter)
            {
                result = current.shift
                    ? EDataTextBoxResult.CommitPrevious
                    : EDataTextBoxResult.CommitNext;

                return true;
            }

            result = EDataTextBoxResult.Editing;
            return false;
        }

        private bool HasFocus() => !_isFocusPending
            && _controlId != 0
            && GUIUtility.keyboardControl == _controlId;
    }
}