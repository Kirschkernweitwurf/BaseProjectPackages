using System;
using System.Globalization;
using Base.EditorUIPackage.Editor;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Base.DataHubPackage.Editor.Table
{
    /// <summary>
    /// Reads, draws, edits and copies one cell through its <see cref="SerializedProperty"/>, so every
    /// change in the table gets Undo, multi-edit and dirty-marking exactly like the inspector.
    /// </summary>
    internal static class DataCell
    {
        private const string BoolNo = "No";
        private const string BoolYes = "Yes";
        private const string DropdownArrow = "▾";
        private const float DropdownArrowWidth = 12f;
        private const string FloatFormat = "0.###";
        private const string ItemsFormat = "{0} entries";
        private const string NoItemsText = "Empty";
        private const string NoneText = "None";
        private const string OneItemText = "1 entry";
        private const float PickerButtonWidth = 19f;
        private const string RoundTripFormat = "R";
        private const float ToggleSize = 14f;

        private static readonly GUIContent Content = new();
        private static readonly Vector2 ObjectIconSize = new(12f, 12f);

        /// <summary>The cell as text, for display, search and sorting.</summary>
        /// <param name="property">The property of the cell.</param>
        /// <returns>The text.</returns>
        internal static string Text(SerializedProperty property)
        {
            if (property == null)
                return string.Empty;

            if (property.isArray
                && property.propertyType != SerializedPropertyType.String)
                return ItemsText(property.arraySize);

            return property.propertyType switch
            {
                SerializedPropertyType.Integer => property.longValue.ToString(CultureInfo.InvariantCulture),
                SerializedPropertyType.Float => property.doubleValue.ToString(FloatFormat,
                    CultureInfo.InvariantCulture),
                SerializedPropertyType.Boolean => property.boolValue
                    ? BoolYes
                    : BoolNo,
                SerializedPropertyType.String => property.stringValue,
                SerializedPropertyType.Enum => EnumText(property),
                SerializedPropertyType.ObjectReference => ObjectText(property.objectReferenceValue),
                SerializedPropertyType.ManagedReference => ManagedReferenceText(property),
                _ => property.type
            };
        }

        /// <summary>
        /// Draws the cell. An editable cell looks like its field but stays a drawing without a control, so no
        /// control ID moves when the selection or the scroll changes what the rows draw. The table handles the
        /// clicks and edits text in its one <see cref="DataCellEditor"/>.
        /// </summary>
        /// <param name="cell">The cell rectangle, one line high.</param>
        /// <param name="property">The property of the cell.</param>
        /// <param name="column">The column, for its editability, field type and alignment.</param>
        /// <param name="isRowSelected">
        /// True on a selected row, where an asset reference looks like a real picker. Elsewhere it stays text,
        /// because a column of boxed pickers buries the names they hold.
        /// </param>
        /// <param name="styles">The built window styles.</param>
        internal static void DrawValue(Rect cell, SerializedProperty property, DataColumn column, bool isRowSelected,
            DataHubStyles styles)
        {
            if (!column.IsEditable)
            {
                DrawReadOnly(cell, property, styles);
                return;
            }

            if (Event.current.type != EventType.Repaint)
                return;

            switch (property.propertyType)
            {
                case SerializedPropertyType.Integer:
                case SerializedPropertyType.Float:
                    DrawBox(cell, EditText(property, column), styles.CellNumber);
                    break;

                case SerializedPropertyType.String:
                    DrawBox(cell, property.stringValue, styles.CellText);
                    break;

                case SerializedPropertyType.Boolean:
                    Rect toggle = ToggleRect(cell);
                    EditorStyles.toggle.Draw(toggle, GUIContent.none, IsHovered(toggle), false, property.boolValue,
                        false);

                    break;

                case SerializedPropertyType.Enum:
                    DrawBox(cell, EnumText(property), styles.CellPopup);
                    DrawDropdownArrow(cell, styles);
                    break;

                case SerializedPropertyType.ObjectReference:
                    DrawObject(cell, property.objectReferenceValue, column.FieldType, isRowSelected, styles);
                    break;

                default:
                    DrawReadOnly(cell, property, styles);
                    break;
            }
        }

        /// <summary>Draws an editable text cell the way its text box looks before it is clicked.</summary>
        /// <param name="cell">The cell rectangle, one line high.</param>
        /// <param name="text">The text.</param>
        /// <param name="style">The style of the box.</param>
        internal static void DrawBox(Rect cell, string text, GUIStyle style)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            Content.text = text;
            style.Draw(cell, Content, IsHovered(cell), false, false, false);
        }

        /// <summary>True when the cell's value is typed into the text box: numbers and text.</summary>
        /// <param name="property">The property of the cell.</param>
        /// <returns>True for a number or a string.</returns>
        internal static bool IsTyped(SerializedProperty property) => property.propertyType
            is SerializedPropertyType.Integer
            or SerializedPropertyType.Float
            or SerializedPropertyType.String;

        /// <summary>
        /// The value as the text box shows it. Numbers keep every digit, so a value nobody changed is never rounded
        /// when the box closes.
        /// </summary>
        /// <param name="property">The property of the cell.</param>
        /// <param name="column">The column, for the field type.</param>
        /// <returns>The text.</returns>
        internal static string EditText(SerializedProperty property, DataColumn column) => property.propertyType switch
        {
            SerializedPropertyType.Integer => property.longValue.ToString(CultureInfo.InvariantCulture),
            SerializedPropertyType.Float when column.FieldType == typeof(float) => property.floatValue.ToString(
                RoundTripFormat, CultureInfo.InvariantCulture),
            SerializedPropertyType.Float => property.doubleValue.ToString(RoundTripFormat,
                CultureInfo.InvariantCulture),
            SerializedPropertyType.String => property.stringValue,
            _ => Text(property)
        };

        /// <summary>
        /// Writes typed text into the property. A number may be a sum like 2*3 and is held inside the field's
        /// <c>[Min]</c> or <c>[Range]</c>, like the inspector does.
        /// </summary>
        /// <param name="property">The property of the cell.</param>
        /// <param name="column">The column, for the field type and its limits.</param>
        /// <param name="text">The typed text.</param>
        /// <returns>False when the text is no number, so the value stays as it was.</returns>
        internal static bool TryWrite(SerializedProperty property, DataColumn column, string text)
        {
            switch (property.propertyType)
            {
                case SerializedPropertyType.String:
                    property.stringValue = text;
                    return true;

                case SerializedPropertyType.Integer:
                    if (!ExpressionEvaluator.Evaluate(text, out long whole))
                        return false;

                    property.longValue = ClampWhole(whole, column);
                    return true;

                case SerializedPropertyType.Float when column.FieldType == typeof(float):
                    if (!ExpressionEvaluator.Evaluate(text, out float single))
                        return false;

                    property.floatValue = (float)Clamp(single, column);
                    return true;

                case SerializedPropertyType.Float:
                    if (!ExpressionEvaluator.Evaluate(text, out double number))
                        return false;

                    property.doubleValue = Clamp(number, column);
                    return true;

                default:
                    return false;
            }
        }

        /// <summary>Where the check box of a yes or no cell sits, for drawing and for the click.</summary>
        /// <param name="cell">The cell rectangle, one line high.</param>
        /// <returns>The check box.</returns>
        internal static Rect ToggleRect(Rect cell) => new(cell.center.x - ToggleSize * 0.5f,
            cell.center.y - ToggleSize * 0.5f, ToggleSize, ToggleSize);

        /// <summary>Where the round picker button of an asset cell sits, for the drawing and the click.</summary>
        /// <param name="cell">The cell rectangle, one line high.</param>
        /// <returns>The button.</returns>
        internal static Rect PickerRect(Rect cell) => new(cell.xMax - PickerButtonWidth, cell.y,
            Mathf.Min(PickerButtonWidth, cell.width), cell.height);

        /// <summary>Takes an asset dropped on the cell, the way an object field does.</summary>
        /// <param name="cell">The cell rectangle.</param>
        /// <param name="fieldType">The type the field holds.</param>
        /// <param name="dropped">The asset to write, which can be a component of a dropped prefab.</param>
        /// <returns>True on the drop of a fitting asset.</returns>
        internal static bool TryTakeDrop(Rect cell, Type fieldType, out Object dropped)
        {
            dropped = null;
            Event current = Event.current;

            if (current.type != EventType.DragUpdated
                && current.type != EventType.DragPerform)
                return false;

            if (!cell.Contains(current.mousePosition)
                || DragAndDrop.objectReferences.Length != 1)
                return false;

            Object candidate = Fit(DragAndDrop.objectReferences[0], fieldType);

            if (candidate == null)
                return false;

            DragAndDrop.visualMode = DragAndDropVisualMode.Link;

            if (current.type == EventType.DragUpdated)
            {
                current.Use();
                return false;
            }

            DragAndDrop.AcceptDrag();
            current.Use();
            dropped = candidate;

            return true;
        }

        /// <summary>The asset as the field can hold it or null when it does not fit.</summary>
        /// <param name="candidate">A dropped or picked asset.</param>
        /// <param name="fieldType">The type the field holds.</param>
        /// <returns>The asset or its component of the field's type. Null when neither fits.</returns>
        internal static Object Fit(Object candidate, Type fieldType)
        {
            if (candidate == null)
                return null;

            if (fieldType.IsInstanceOfType(candidate))
                return candidate;

            // A prefab means the component on it, as in any object field.
            if (candidate is GameObject gameObject
                && typeof(Component).IsAssignableFrom(fieldType))
                return gameObject.GetComponent(fieldType);

            return null;
        }

        /// <summary>Writes the value of <paramref name="source"/> into <paramref name="target"/>.</summary>
        /// <param name="source">The property that was edited.</param>
        /// <param name="target">The property of another selected row.</param>
        internal static void Copy(SerializedProperty source, SerializedProperty target)
        {
            if (target == null
                || source.propertyType != target.propertyType)
                return;

            switch (source.propertyType)
            {
                case SerializedPropertyType.Integer:
                    target.longValue = source.longValue;
                    break;

                case SerializedPropertyType.Float:
                    target.doubleValue = source.doubleValue;
                    break;

                case SerializedPropertyType.Boolean:
                    target.boolValue = source.boolValue;
                    break;

                case SerializedPropertyType.String:
                    target.stringValue = source.stringValue;
                    break;

                case SerializedPropertyType.Enum:
                    target.enumValueIndex = source.enumValueIndex;
                    break;

                case SerializedPropertyType.ObjectReference:
                    target.objectReferenceValue = source.objectReferenceValue;
                    break;
            }
        }

        /// <summary>Orders two cell texts, as numbers when both are numbers.</summary>
        /// <param name="first">The first text.</param>
        /// <param name="second">The second text.</param>
        /// <returns>The comparison result.</returns>
        internal static int Compare(string first, string second)
        {
            if (double.TryParse(first, NumberStyles.Float, CultureInfo.InvariantCulture, out double firstNumber)
                && double.TryParse(second, NumberStyles.Float, CultureInfo.InvariantCulture, out double secondNumber))
                return firstNumber.CompareTo(secondNumber);

            return string.Compare(first, second, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Draws an asset as its icon and name, the way a row of the table shows its own asset.</summary>
        /// <param name="cell">The cell rectangle.</param>
        /// <param name="asset">The asset.</param>
        /// <param name="style">The style of the name.</param>
        /// <param name="tooltip">The tooltip of the name.</param>
        /// <returns>The rectangle of the icon, so a click on it can ping the asset.</returns>
        internal static Rect DrawAssetName(Rect cell, Object asset, GUIStyle style, string tooltip)
        {
            float size = EditorTableStyles.IconSize;
            Rect icon = new(cell.x, cell.y + (cell.height - size) * 0.5f, size, size);

            DataHubGui.Icon(icon, DataHubIcons.Of(asset));

            Rect label = new(icon.xMax + EditorTableStyles.IconGap, cell.y,
                Mathf.Max(0f, cell.xMax - icon.xMax - EditorTableStyles.IconGap), cell.height);

            GUI.Label(label, new GUIContent(asset.name, tooltip), style);

            return icon;
        }

        private static string ItemsText(int count) => count switch
        {
            0 => NoItemsText,
            1 => OneItemText,
            _ => string.Format(ItemsFormat, count)
        };

        // An index of -1 means the stored value has no named member, which happens after an enum
        // member was removed. The raw number is still worth showing.
        private static string EnumText(SerializedProperty property)
        {
            int index = property.enumValueIndex;

            return index >= 0 && index < property.enumDisplayNames.Length
                ? property.enumDisplayNames[index]
                : property.intValue.ToString(CultureInfo.InvariantCulture);
        }

        private static string ObjectText(Object value) => value == null
            ? NoneText
            : value.name;

        private static string ManagedReferenceText(SerializedProperty property)
        {
            object value = property.managedReferenceValue;

            return value == null
                ? NoneText
                : ObjectNames.NicifyVariableName(value.GetType().Name);
        }

        private static void DrawReadOnly(Rect cell, SerializedProperty property, DataHubStyles styles)
            => GUI.Label(cell, Text(property), styles.Detail);

        private static void DrawDropdownArrow(Rect cell, DataHubStyles styles)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            Rect arrow = new(cell.xMax - DropdownArrowWidth, cell.y, DropdownArrowWidth, cell.height);
            GUI.Label(arrow, DropdownArrow, styles.Detail);
        }

        private static bool IsHovered(Rect rect) => rect.Contains(Event.current.mousePosition);

        private static double Clamp(double value, DataColumn column)
        {
            if (column.MinValue.HasValue
                && value < column.MinValue.Value)
                return column.MinValue.Value;

            if (column.MaxValue.HasValue
                && value > column.MaxValue.Value)
                return column.MaxValue.Value;

            return value;
        }

        // An int field holds less than the long Unity hands out. A whole number limit rounds inwards.
        private static long ClampWhole(long value, DataColumn column)
        {
            bool isInt = column.FieldType == typeof(int);
            long min = isInt
                ? int.MinValue
                : long.MinValue;
            long max = isInt
                ? int.MaxValue
                : long.MaxValue;

            if (column.MinValue.HasValue)
                min = Math.Max(min, (long)Math.Ceiling(column.MinValue.Value));

            if (column.MaxValue.HasValue)
                max = Math.Min(max, (long)Math.Floor(column.MaxValue.Value));

            return Math.Min(Math.Max(value, min), max);
        }

        // On a selected row the cell looks like Unity's object field with its picker button. It stays a drawing,
        // so selecting a row never changes the control IDs of the cells after it.
        private static void DrawObject(Rect cell, Object value, Type fieldType, bool isRowSelected,
            DataHubStyles styles)
        {
            if (isRowSelected)
            {
                Vector2 iconSize = EditorGUIUtility.GetIconSize();
                EditorGUIUtility.SetIconSize(ObjectIconSize);

                EditorStyles.objectField.Draw(cell, EditorGUIUtility.ObjectContent(value, fieldType), IsHovered(cell),
                    false, false, false);

                EditorGUIUtility.SetIconSize(iconSize);

                Rect picker = PickerRect(cell);
                styles.ObjectFieldButton.Draw(picker, GUIContent.none, IsHovered(picker), false, false, false);

                return;
            }

            if (value == null)
                GUI.Label(cell, NoneText, styles.Detail);
            else
                DrawAssetName(cell, value, styles.Name, AssetDatabase.GetAssetPath(value));
        }
    }
}