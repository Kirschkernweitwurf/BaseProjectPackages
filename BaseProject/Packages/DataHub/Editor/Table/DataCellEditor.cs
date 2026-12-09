using UnityEngine;

namespace Base.DataHubPackage.Editor.Table
{
    /// <summary>The one text box of the table, with the row and the column of the cell it edits.</summary>
    internal sealed class DataCellEditor
    {
        private const string ControlName = "Base.DataHubPackage.CellEditor";

        private readonly DataTextBox _box = new(ControlName);

        /// <summary>True while a cell is being edited.</summary>
        internal bool IsEditing => _box.IsEditing;

        /// <summary>The row of the edited cell, or null.</summary>
        internal DataRow Row { get; private set; }

        /// <summary>The column of the edited cell, or null.</summary>
        internal DataColumn Column { get; private set; }

        /// <summary>The text in the box.</summary>
        internal string Text => _box.Text;

        /// <summary>True when the text differs from the value the cell had when the edit began.</summary>
        internal bool IsChanged => _box.IsChanged;

        /// <summary>Where the box was last drawn, in screen space, so a click outside of it ends the edit.</summary>
        internal Rect ScreenRect => _box.ScreenRect;

        /// <summary>Takes the control ID of the box while nothing is edited.</summary>
        /// <param name="style">The style of the box.</param>
        internal static void DrawIdle(GUIStyle style) => DataTextBox.DrawIdle(style);

        /// <summary>Starts editing a cell. The box takes the focus on its next draw.</summary>
        /// <param name="row">The row of the cell.</param>
        /// <param name="column">The column of the cell.</param>
        /// <param name="text">The value of the cell as editable text.</param>
        internal void Begin(DataRow row, DataColumn column, string text)
        {
            Row = row;
            Column = column;
            _box.Begin(text);
        }

        /// <summary>Points the edit at the new row of the same asset, after the table loaded its rows again.</summary>
        /// <param name="row">The new row.</param>
        internal void MoveTo(DataRow row) => Row = row;

        /// <summary>Stops editing without writing anything.</summary>
        internal void End()
        {
            Row = null;
            Column = null;
            _box.End();
        }

        /// <summary>Draws the box over the edited cell and reads the keys that end the edit.</summary>
        /// <param name="rect">The cell, one line high.</param>
        /// <param name="style">The style of the box.</param>
        /// <returns>What the user asked for in this event.</returns>
        internal EDataTextBoxResult Draw(Rect rect, GUIStyle style) => _box.Draw(rect, style);
    }
}