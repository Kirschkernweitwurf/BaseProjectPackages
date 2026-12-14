using Base.DataHubPackage.Editor.Table;
using Base.EditorUIPackage.Editor;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Base.DataHubPackage.Editor.Lists
{
    /// <summary>
    /// One line of the Contents and Used In tabs: the asset with its icon, an optional detail after it,
    /// the count stepper and, where it makes sense, a button that removes every copy.
    /// </summary>
    internal static class DataListRowGui
    {
        private const string EmptySlotLabel = "Empty slot";
        private const string MinusTooltip = "Take one copy of each selected asset out.";
        private const string NameTooltip = "Click to find it in the Project window.";
        private const string PlusTooltip = "Add one copy of each selected asset.";
        private const string RemoveTooltip = "Take every copy out of this list.";
        private const float RowGap = 2f;
        private const float RowInset = 8f;
        private const float StepperInset = 1f;

        /// <summary>Height of one line, the gap under it included.</summary>
        internal static float Height => EditorTableStyles.RowHeight + RowGap;

        /// <summary>Takes the space of one line from the layout and draws it.</summary>
        /// <param name="asset">The asset of the line, or null for empty slots.</param>
        /// <param name="detail">Dimmed text after the name, or null.</param>
        /// <param name="count">How often the asset is in the list.</param>
        /// <param name="isMixed">True when the selected assets are in the list a different number of times.</param>
        /// <param name="canRemove">True to offer the button that removes every copy.</param>
        /// <param name="lineKey">What tells the line apart from every other line of the tab, for the count box.</param>
        /// <param name="countBox">The count box of the tab.</param>
        /// <param name="styles">The built window styles.</param>
        /// <param name="wanted">
        /// The count asked for. Minus on a count of 0 asks for -1, so a step is worked out for each selected asset;
        /// a list never drops below 0.
        /// </param>
        /// <param name="isStep">
        /// True when minus or plus was pressed rather than a number typed. With mixed counts a step means one more
        /// or less of each, a typed number means exactly that many of each.
        /// </param>
        /// <returns>True when the line asked for a change, also a typed count equal to the shown one.</returns>
        internal static bool DrawLayout(Object asset, string detail, int count, bool isMixed, bool canRemove,
            object lineKey, DataCountBox countBox, DataHubStyles styles, out int wanted, out bool isStep)
        {
            Rect line = GUILayoutUtility.GetRect(0f, Height, GUILayout.ExpandWidth(true));

            return Draw(line, asset, detail, count, isMixed, canRemove, lineKey, countBox, styles, out wanted,
                out isStep);
        }

        /// <summary>
        /// Draws one line into <paramref name="line"/>, for a tab that places its lines itself so it can skip the
        /// ones scrolled out of view.
        /// </summary>
        /// <param name="line">The space of the line, <see cref="Height"/> tall.</param>
        /// <inheritdoc cref="DrawLayout"/>
        internal static bool Draw(Rect line, Object asset, string detail, int count, bool isMixed, bool canRemove,
            object lineKey, DataCountBox countBox, DataHubStyles styles, out int wanted, out bool isStep)
        {
            wanted = count;
            isStep = false;

            Rect row = new(line.x, line.y, line.width, EditorTableStyles.RowHeight);

            if (row.Contains(Event.current.mousePosition))
                DataHubGui.Highlight(row, EditorPalette.Hover, styles);

            Rect content = new(row.x + RowInset, row.y, Mathf.Max(0f, row.width - RowInset * 2f), row.height);
            float right = content.xMax;

            if (canRemove)
            {
                Rect remove = new(right - DataHubStyles.IconButtonWidth, content.y, DataHubStyles.IconButtonWidth,
                    content.height);

                if (DataHubGui.IconButton(remove, DataHubIcons.Delete, RemoveTooltip, styles))
                {
                    wanted = 0;
                    return true;
                }

                right = remove.x - EditorMetrics.TightGap;
            }

            Rect stepper = new(right - DataHubStyles.StepperWidth, content.y + StepperInset,
                DataHubStyles.StepperWidth, content.height - StepperInset * 2f);

            bool isChanged = Stepper(stepper, count, isMixed, lineKey, countBox, styles, out wanted, out isStep);

            Rect name = new(content.x, content.y, Mathf.Max(0f, stepper.x - EditorMetrics.ItemGap - content.x),
                content.height);

            DrawName(name, asset, detail, styles);

            return isChanged;
        }

        // Minus, the count and plus on one track.
        private static bool Stepper(Rect area, int count, bool isMixed, object lineKey, DataCountBox countBox,
            DataHubStyles styles, out int wanted, out bool isStep)
        {
            wanted = count;
            isStep = true;

            DataHubGui.Background(area, styles.SegmentTrack);

            float button = area.height;
            Rect minus = new(area.x, area.y, button, area.height);
            Rect plus = new(area.xMax - button, area.y, button, area.height);
            Rect field = new(minus.xMax, area.y, plus.x - minus.xMax, area.height);

            using (new EditorGUI.DisabledScope(count <= 0 && !isMixed))
            {
                if (DataHubGui.IconButton(minus, DataHubIcons.Minus, MinusTooltip, styles))
                {
                    wanted = count - 1;
                    return true;
                }
            }

            if (DataHubGui.IconButton(plus, DataHubIcons.New, PlusTooltip, styles))
            {
                wanted = count + 1;
                return true;
            }

            isStep = false;

            if (!countBox.TryDraw(field, lineKey, count, isMixed, styles.StepperNumber, out int typed))
                return false;

            wanted = Mathf.Max(0, typed);
            return true;
        }

        private static void DrawName(Rect area, Object asset, string detail, DataHubStyles styles)
        {
            if (asset == null)
            {
                GUI.Label(area, EmptySlotLabel, styles.Detail);
                return;
            }

            // Measured, so the detail sits right after the name instead of at a fixed column. Measured with
            // the plain label, because a style that clips with an ellipsis measures as nothing.
            float nameWidth = EditorTableStyles.IconSize + EditorTableStyles.IconGap
                + EditorStyles.label.CalcSize(new GUIContent(asset.name)).x;

            Rect name = new(area.x, area.y, Mathf.Min(area.width, nameWidth), area.height);
            DataCell.DrawAssetName(name, asset, styles.LinkName, null);

            // The whole name is the button, so it is easy to hit.
            if (GUI.Button(name, new GUIContent(string.Empty, NameTooltip), GUIStyle.none))
                EditorGUIUtility.PingObject(asset);

            EditorGUIUtility.AddCursorRect(name, MouseCursor.Link);

            if (string.IsNullOrEmpty(detail)
                || name.xMax >= area.xMax)
                return;

            Rect rest = new(name.xMax + EditorMetrics.ItemGap, area.y,
                Mathf.Max(0f, area.xMax - name.xMax - EditorMetrics.ItemGap), area.height);

            GUI.Label(rest, detail, styles.Detail);
        }
    }
}