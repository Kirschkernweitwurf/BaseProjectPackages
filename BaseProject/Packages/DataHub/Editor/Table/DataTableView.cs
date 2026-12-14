using System;
using System.Collections.Generic;
using System.Reflection;
using Base.DataHubPackage.Editor.Extensions;
using Base.DataHubPackage.Editor.Validation;
using Base.EditorUIPackage.Editor;
using Base.UtilityPackage.Logging;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Base.DataHubPackage.Editor.Table
{
    /// <summary>
    /// The table in the middle of the Data Hub: one row per asset of a type, one column per serialized
    /// field. Cells edit in place, an edit on a selected row is copied to every other selected row, and
    /// only the rows in view are drawn, so a few hundred assets stay responsive. The name and the check
    /// stay put while the other columns scroll sideways.
    /// </summary>
    /// <remarks>
    /// The rows hold no Unity controls. Unity matches a typed text, a popup choice or a picked asset to its
    /// control by ID. Those IDs move whenever the selection or the scroll changes what the rows draw. So every
    /// cell is a drawing. Each edit remembers its own row and column: the one text box, the menu of an enum cell
    /// and the object picker.
    /// </remarks>
    internal sealed class DataTableView
    {
        private const string AlsoWarningsFormat = "\n\nAlso worth a second look:\n{0}";
        private const string ClearFilterLabel = "Clear filters";
        private const string CreateFirstFormat = "New {0}";
        private const string DragManyFormat = "{0} assets";
        private const string EditUndoFormat = "Edit {0}";
        private const float EmptyButtonGap = 12f;
        private const string EmptyHint = "Press New to create the first one and fill the table.";
        private const string EmptyMessage = "No assets of this type yet";
        private const float FrozenShadowAlpha = 0.18f;
        private const float FrozenShadowWidth = 4f;
        private const string NoMatchHint = "No row matches the search or filter.";
        private const string NoMatchMessage = "Nothing matches";
        private const int NoRow = -1;
        private const string ObjectSelectorCanceledCommand = "ObjectSelectorCanceled";
        private const string ObjectSelectorClosedCommand = "ObjectSelectorClosed";
        private const string ObjectSelectorUpdatedCommand = "ObjectSelectorUpdated";
        private const float OkIconAlpha = 0.55f;
        private const string OkTooltip = "All good, nothing to fix here.";
        private const string PingTooltip = "Click to find this asset in the Project window.";
        private const string TextFailedFormat = "Couldn't write the {0} text: {1}";
        private const string WarningsTooltipFormat = "Worth a second look:\n{0}";
        private const float WheelStep = 20f;

        private static readonly int PickerHint = typeof(DataTableView).FullName.GetHashCode();

        // Unity only offers the picker as a generic method. A column knows its field type only at run time.
        private static readonly MethodInfo ShowObjectPickerMethod = typeof(EditorGUIUtility).GetMethod(
            nameof(EditorGUIUtility.ShowObjectPicker),
            new[] { typeof(Object), typeof(bool), typeof(string), typeof(int) });

        private readonly DataTableColumns _columns;
        private readonly DataCellEditor _editor = new();
        private readonly List<DataRow> _filtered = new();
        private readonly DataHubRegistry _registry;
        private readonly List<DataRow> _rows = new();
        private readonly HashSet<DataRow> _selection = new();
        private readonly DataTableSorting _sorting = new();
        private readonly List<(DataColumn Column, string Text)> _valueFilters = new();

        private int _anchorIndex = NoRow;
        private Rect _body;
        private DataColumn _choiceColumn;
        private int _choiceIndex;
        private DataRow _choiceRow;
        private int _cursorIndex = NoRow;
        private DataRow _dragRow;
        private int _hoveredIndex = NoRow;
        private bool _isFitted;
        private bool _isSelectionKept;
        private bool _needsFilter;
        private EDataRowFilter _filter;
        private DataColumn _pickerColumn;
        private int _pickerControlId;
        private int _pickerId;
        private DataRow _pickerRow;
        private int _pickerUndoGroup;
        private Vector2 _scroll;
        private string _search = string.Empty;
        private Object[] _selectedAssets = Array.Empty<Object>();
        private float _viewHeight;
        private float _viewWidth;

        /// <summary>Creates the view for one table entry.</summary>
        /// <param name="table">The table entry.</param>
        /// <param name="registry">The extensions, for the computed columns.</param>
        internal DataTableView(IDataTable table, DataHubRegistry registry)
        {
            Table = table;
            _registry = registry;

            List<IDataColumn> computed = new();
            registry.CollectColumns(table.DataType, computed);
            computed.RemoveAll(column => table.IsColumnHidden(column.GetType()));

            _columns = new DataTableColumns(table.DataType.FullName,
                DataColumnBuilder.Build(table.DataType, computed, registry.FieldTextsFor, table.IsFieldHidden));
        }

        /// <summary>The table entry this view shows.</summary>
        internal IDataTable Table { get; }

        /// <summary>True while a cell is being typed into.</summary>
        internal bool IsEditing => _editor.IsEditing;

        /// <summary>Number of assets of the type.</summary>
        internal int RowCount => _rows.Count;

        /// <summary>Number of assets left after search and filter.</summary>
        internal int FilteredCount => _filtered.Count;

        /// <summary>Number of assets with at least one problem.</summary>
        internal int ProblemCount { get; private set; }

        /// <summary>Number of assets with at least one warning.</summary>
        internal int WarningCount { get; private set; }

        /// <summary>The selected assets in table order. The same array until the selection changes.</summary>
        internal Object[] SelectedAssets => _selectedAssets;

        /// <summary>The columns, in display order.</summary>
        internal IReadOnlyList<DataColumn> Columns => _columns.All;

        /// <summary>Every row of the table, shown or filtered out.</summary>
        internal IReadOnlyList<DataRow> Rows => _rows;

        /// <summary>The rows the search and the filter leave, in table order.</summary>
        internal IReadOnlyList<DataRow> ShownRows => _filtered;

        /// <summary>The selected rows, in table order.</summary>
        internal IReadOnlyList<DataRow> SelectedRows => _filtered.FindAll(row => _selection.Contains(row));

        /// <summary>The column of the cell the last right click hit, or null for none.</summary>
        internal DataColumn ContextColumn { get; private set; }

        /// <summary>The row the last right click hit, or null for none.</summary>
        internal DataRow ContextRow { get; private set; }

        /// <summary>The cell the last right click hit, in screen coordinates, for a box to open at.</summary>
        internal Rect ContextRect { get; private set; }

        /// <summary>The assets of every row the search and the filter leave, in table order.</summary>
        internal Object[] FilteredAssets => _filtered.ConvertAll(row => row.Asset).ToArray();

        /// <summary>Every column, shown or hidden, for the Columns menu.</summary>
        internal IReadOnlyList<DataColumn> EveryColumn => _columns.Every;

        /// <summary>True when the user hid at least one column.</summary>
        internal bool HasHiddenColumns => _columns.HasHidden;

        /// <summary>The "column is value" filters on top of the search, in the order they were added.</summary>
        internal IReadOnlyList<(DataColumn Column, string Text)> ValueFilters => _valueFilters;

        /// <summary>The asset of the first row, for a fallback folder, or null for an empty table.</summary>
        internal Object FirstAsset => _rows.Count > 0
            ? _rows[0].Asset
            : null;

        /// <summary>Loads every asset of the type again and checks it. The selection survives.</summary>
        /// <param name="index">The assets of the project.</param>
        /// <param name="validation">The checks to run on each row.</param>
        internal void Rebuild(DataAssetIndex index, DataValidation validation)
        {
            HashSet<Object> selected = new(_selectedAssets);
            Object editAsset = _editor.Row?.Asset;
            Object pickerAsset = _pickerRow?.Asset;
            Object choiceAsset = _choiceRow?.Asset;

            Dispose();

            List<string> paths = new();
            index.CollectRows(Table, _registry, paths);

            foreach (string path in paths)
            {
                Object asset = AssetDatabase.LoadMainAssetAtPath(path);

                if (asset == null)
                    continue;

                DataRow row = new(asset);
                validation.Validate(row);
                _rows.Add(row);

                if (selected.Contains(asset))
                    _selection.Add(row);
            }

            // An edit, a menu or a picker still open keeps its cell, which now sits in a new row of the same asset.
            if (_editor.IsEditing)
                MoveEdit(RowOf(editAsset));

            _pickerRow = RowOf(pickerAsset);
            _choiceRow = RowOf(choiceAsset);

            CountProblems();
            ApplyFilter();
        }

        /// <summary>
        /// Writes the cell being typed into and ends the edit. Call before anything that replaces the rows or the
        /// table and when the window loses the focus.
        /// </summary>
        /// <param name="validation">The checks to run after the edit.</param>
        internal void CommitEdit(DataValidation validation)
        {
            if (!_editor.IsEditing)
                return;

            DataRow row = _editor.Row;
            DataColumn column = _editor.Column;
            string text = _editor.Text;
            bool isChanged = _editor.IsChanged;

            _editor.End();

            if (!isChanged
                || !IsLive(row))
                return;

            row.Serialized.Update();
            SerializedProperty property = row.Serialized.FindProperty(column.PropertyPath);

            if (property == null)
                return;

            if (column.Kind == EDataColumnKind.FieldText)
            {
                WriteFieldText(row, column, property, text, validation);
                return;
            }

            // Text that is no number keeps the old value, like any number field.
            if (!DataCell.TryWrite(property, column, text))
                return;

            ApplyEdit(row, column, property, validation);
        }

        /// <summary>Writes the cell being typed into when a click lands outside of its text box.</summary>
        /// <param name="screenPoint">The click, in screen space.</param>
        /// <param name="validation">The checks to run after the edit.</param>
        internal void CommitEditOnClick(Vector2 screenPoint, DataValidation validation)
        {
            if (_editor.IsEditing
                && !_editor.ScreenRect.Contains(screenPoint))
                CommitEdit(validation);
        }

        /// <summary>Checks every row again, after an undo or an edit made outside the table.</summary>
        /// <param name="validation">The checks to run.</param>
        internal void Revalidate(DataValidation validation)
        {
            foreach (DataRow row in _rows)
                validation.Validate(row);

            CountProblems();

            // The problem and warning filters depend on the result. A selected row stays though, so a fix typed into
            // the side panel doesn't take away the row it is typed for. Only a change of the filter itself does.
            if (_filter == EDataRowFilter.All)
                return;

            _needsFilter = true;
            _isSelectionKept = true;
        }

        /// <summary>Sets the search text and the check filter. Applied on the next layout pass.</summary>
        /// <param name="search">Text a row has to contain in its name or any cell.</param>
        /// <param name="filter">Which rows to show by what their checks found.</param>
        internal void SetFilter(string search, EDataRowFilter filter)
        {
            _search = search ?? string.Empty;
            _filter = filter;
            _needsFilter = true;
            _isSelectionKept = false;
        }

        /// <summary>Keeps only the rows whose cell in <paramref name="column"/> is <paramref name="text"/>.</summary>
        /// <param name="column">The column to compare.</param>
        /// <param name="text">The exact cell text to keep.</param>
        internal void AddValueFilter(DataColumn column, string text)
        {
            if (_valueFilters.Contains((column, text)))
                return;

            _valueFilters.Add((column, text));
            _needsFilter = true;
            _isSelectionKept = false;
        }

        /// <summary>Drops one value filter.</summary>
        /// <param name="index">Its position in <see cref="ValueFilters"/>.</param>
        internal void RemoveValueFilter(int index)
        {
            if (index < 0
                || index >= _valueFilters.Count)
                return;

            _valueFilters.RemoveAt(index);
            _needsFilter = true;
            _isSelectionKept = false;
        }

        /// <summary>Drops every value filter.</summary>
        internal void ClearValueFilters()
        {
            _valueFilters.Clear();
            _needsFilter = true;
            _isSelectionKept = false;
        }

        /// <summary>True when the column can be hidden. The name and the check always stay.</summary>
        /// <param name="column">A column of the table.</param>
        /// <returns>False for the frozen columns.</returns>
        internal bool CanHide(DataColumn column) => _columns.CanHide(column);

        /// <summary>True when the user hid the column.</summary>
        /// <param name="column">A column of the table.</param>
        /// <returns>True for a hidden column.</returns>
        internal bool IsHidden(DataColumn column) => _columns.IsHidden(column);

        /// <summary>Hides or shows a column. Its value filters go with it, since nobody could see them.</summary>
        /// <param name="column">A column the user can hide.</param>
        /// <param name="isHidden">True to hide it.</param>
        internal void SetHidden(DataColumn column, bool isHidden)
        {
            _columns.SetHidden(column, isHidden);
            OnColumnsChanged();
        }

        /// <summary>Shows every column again.</summary>
        internal void ShowAllColumns()
        {
            _columns.ShowAll();
            OnColumnsChanged();
        }

        /// <summary>
        /// Applies a pending sort or filter. Call on the layout event only, because it changes which
        /// rows the next pass draws.
        /// </summary>
        internal void ApplyPending()
        {
            if (!_needsFilter)
                return;

            ApplyFilter();
        }

        /// <summary>Selects the row of <paramref name="asset"/> alone and scrolls it into view.</summary>
        /// <param name="asset">The asset to select.</param>
        /// <returns>False when no shown row has the asset, because it is filtered out or not in the table.</returns>
        internal bool Select(Object asset)
        {
            int index = _filtered.FindIndex(row => row.Asset == asset);

            if (index < 0)
                return false;

            SelectSingle(index);
            ScrollTo(index);

            return true;
        }

        /// <summary>The row of <paramref name="asset"/>, shown or filtered out, or null.</summary>
        /// <param name="asset">The asset to look for.</param>
        /// <returns>The row, or null when the table does not list the asset.</returns>
        internal DataRow RowOf(Object asset) => _rows.Find(row => row.Asset == asset);

        /// <summary>True when the table lists <paramref name="asset"/>, shown or filtered out.</summary>
        /// <param name="asset">The asset to look for.</param>
        /// <returns>True when a row has the asset.</returns>
        internal bool Contains(Object asset) => _rows.Exists(row => row.Asset == asset);

        /// <summary>Selects every row the filter shows.</summary>
        internal void SelectAll()
        {
            if (_filtered.Count == 0)
                return;

            _selection.Clear();
            _selection.UnionWith(_filtered);
            _anchorIndex = 0;
            _cursorIndex = _filtered.Count - 1;

            UpdateSelectedAssets();
        }

        /// <summary>
        /// Where the name of the one selected row is on screen, scrolled into view first, so a rename box
        /// can open right on it.
        /// </summary>
        /// <param name="rect">The name cell, in window coordinates.</param>
        /// <returns>False when not exactly one row is selected.</returns>
        internal bool TryGetNameRect(out Rect rect)
        {
            rect = default;

            if (_selectedAssets.Length != 1)
                return false;

            int index = _filtered.FindIndex(row => row.Asset == _selectedAssets[0]);

            if (index < 0)
                return false;

            ScrollTo(index);

            float rowHeight = EditorTableStyles.RowHeight;
            rect = new Rect(_body.x, _body.y + index * rowHeight - _scroll.y, _columns.All[0].Width, rowHeight);

            return true;
        }

        /// <summary>Drops a column resize in progress.</summary>
        internal void CancelDrag() => _columns.Cancel();

        /// <summary>Releases every row.</summary>
        internal void Dispose()
        {
            foreach (DataRow row in _rows)
                row.Dispose();

            _rows.Clear();
            _filtered.Clear();
            _selection.Clear();
        }

        /// <summary>
        /// Takes the control ID the object picker answers to. Call in every pass, before any control whose count
        /// can change, so the ID stays the same while the picker is open and no other control shares it.
        /// </summary>
        internal void ReserveControls() => _pickerControlId = GUIUtility.GetControlID(PickerHint, FocusType.Passive);

        /// <summary>
        /// Draws the header and the visible rows, and handles editing and selection. Call outside any
        /// clip or area, so the rename box opens at the right place.
        /// </summary>
        /// <param name="area">The area to fill, in window coordinates.</param>
        /// <param name="styles">The built window styles.</param>
        /// <param name="validation">The checks to run after an edit.</param>
        /// <param name="hooks">What the table asks the window to do.</param>
        /// <returns>True when the selection or a value changed, so the window draws again.</returns>
        internal bool Draw(Rect area, DataHubStyles styles, DataValidation validation, DataTableHooks hooks)
        {
            bool isPicked = HandlePickerCommand(validation);
            bool isChosen = ApplyChoice(validation);

            // A filter or a hidden column can take the edited cell away, so its text is written first.
            if (_editor.IsEditing
                && !IsEditShown())
                CommitEdit(validation);

            float headerHeight = DataTableHeader.Height(_columns);

            Rect header = new(area.x, area.y, area.width, headerHeight);
            _body = new Rect(area.x, header.yMax, area.width, Mathf.Max(0f, area.height - headerHeight));

            if (!_isFitted)
            {
                _isFitted = true;
                _columns.FitTitles(styles.Header, DataHubStyles.CellPadding);
            }

            HandleDragStart();

            if (DataTableHeader.Draw(header, _columns, _sorting, _scroll.x, styles, hooks.ShowColumnMenu))
                _needsFilter = true;

            if (_filtered.Count == 0)
            {
                DrawEmptyState(_body, styles, hooks);
                return isPicked || isChosen;
            }

            bool isChanged = DrawBody(_body, styles, validation, hooks);

            return HandleKeys(hooks) || isChanged || isPicked || isChosen;
        }

        private static Rect LineRect(Rect cell) => new(cell.x,
            cell.y + (cell.height - EditorGUIUtility.singleLineHeight) * 0.5f, cell.width,
            EditorGUIUtility.singleLineHeight);

        private static Rect Inset(Rect rect) => new(rect.x + DataHubStyles.CellPadding, rect.y,
            Mathf.Max(0f, rect.width - DataHubStyles.CellPadding * 2f), rect.height);

        // A quiet check when nothing is wrong, so the eye only stops at the red and amber ones.
        private static void DrawCheck(Rect cell, DataRow row, DataHubStyles styles)
        {
            if (!row.HasProblems
                && !row.HasWarnings)
            {
                float size = EditorTableStyles.IconSize;
                Rect icon = new(cell.center.x - size * 0.5f, cell.center.y - size * 0.5f, size, size);

                Color previous = GUI.color;
                GUI.color = EditorPalette.WithAlpha(previous, previous.a * OkIconAlpha);
                EditorIcons.Draw(icon, EditorIcons.Success);
                GUI.color = previous;

                GUI.Label(icon, new GUIContent(string.Empty, OkTooltip));

                return;
            }

            GUIContent content = CheckContent(row);

            Color fill = row.HasProblems
                ? EditorTableStyles.DangerBadgeColor
                : EditorTableStyles.WarningBadgeColor;

            float width = Mathf.Min(cell.width, DataHubGui.PillWidth(content.text, styles));

            Rect pill = new(cell.center.x - width * 0.5f, cell.center.y - EditorMetrics.BadgeHeight * 0.5f, width,
                EditorMetrics.BadgeHeight);

            DataHubGui.Pill(pill, content, fill, styles);
        }

        // The size the rows can use inside the scroll view, after the scrollbars that the content needs.
        // One bar can make the other necessary, so the check runs twice.
        private static Vector2 VisibleSize(Vector2 area, Vector2 content)
        {
            float barWidth = GUI.skin.verticalScrollbar.fixedWidth;
            float barHeight = GUI.skin.horizontalScrollbar.fixedHeight;
            Vector2 view = area;

            for (int pass = 0; pass < 2; pass++)
            {
                view.x = content.y > view.y
                    ? area.x - barWidth
                    : area.x;

                view.y = content.x > view.x
                    ? area.y - barHeight
                    : area.y;
            }

            return view;
        }

        // The count of the badge is what is broken; warnings are only counted when nothing is.
        private static GUIContent CheckContent(DataRow row)
        {
            if (!row.HasProblems)
                return new GUIContent(row.Warnings.Count.ToString(),
                    string.Format(WarningsTooltipFormat, row.WarningText));

            string tooltip = row.ProblemText;

            if (row.HasWarnings)
                tooltip += string.Format(AlsoWarningsFormat, row.WarningText);

            return new GUIContent(row.Problems.Count.ToString(), tooltip);
        }

        // A thin colored edge at the start of a row, so a broken or unused asset stands out while scrolling.
        private static void DrawCheckEdge(Rect rect, DataRow row)
        {
            if (!row.HasProblems
                && !row.HasWarnings)
                return;

            Color color = row.HasProblems
                ? EditorPalette.Danger
                : EditorPalette.Warning;

            DataHubGui.Fill(new Rect(rect.x, rect.y, DataHubStyles.ProblemEdgeWidth, rect.height), color);
        }

        private static bool PassesFilter(DataRow row, EDataRowFilter filter) => filter switch
        {
            EDataRowFilter.Problems => row.HasProblems,
            EDataRowFilter.Warnings => row.HasWarnings,
            _ => true
        };

        private void CountProblems()
        {
            ProblemCount = 0;
            WarningCount = 0;

            foreach (DataRow row in _rows)
            {
                if (row.HasProblems)
                    ProblemCount++;

                if (row.HasWarnings)
                    WarningCount++;
            }
        }

        private void ApplyFilter()
        {
            bool isSelectionKept = _isSelectionKept;

            _needsFilter = false;
            _isSelectionKept = false;
            _filtered.Clear();

            foreach (DataRow row in _rows)
            {
                if (!PassesFilter(row, _filter)
                    && !(isSelectionKept && _selection.Contains(row)))
                    continue;

                if (Matches(row))
                    _filtered.Add(row);
            }

            _filtered.Sort((first, second) => _sorting.Compare(first, second, _columns.All));

            // A row the filter hides cannot stay selected, or an edit would reach an asset nobody sees.
            _selection.IntersectWith(_filtered);
            _anchorIndex = Mathf.Min(_anchorIndex, _filtered.Count - 1);
            _cursorIndex = Mathf.Min(_cursorIndex, _filtered.Count - 1);

            UpdateSelectedAssets();
        }

        private bool Matches(DataRow row)
        {
            foreach ((DataColumn column, string text) in _valueFilters)
            {
                if (row.CellText(column) != text)
                    return false;
            }

            if (_search.Length == 0)
                return true;

            foreach (DataColumn column in _columns.All)
            {
                if (column.Kind == EDataColumnKind.Check)
                    continue;

                if (row.CellText(column).IndexOf(_search, StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }

            return false;
        }

        // The sort points at a column by position, which moves when one is hidden or shown.
        private void OnColumnsChanged()
        {
            _valueFilters.RemoveAll(filter => !IsShown(filter.Column));
            _sorting.Reset();
            _needsFilter = true;
        }

        private bool IsShown(DataColumn column) => IndexOfColumn(column) >= 0;

        // An empty table offers to create the first asset, an empty result offers to clear the filter,
        // so the way out is right where the user is looking.
        private void DrawEmptyState(Rect body, DataHubStyles styles, DataTableHooks hooks)
        {
            bool isEmpty = _rows.Count == 0;

            Rect icon = EditorTableStyles.EmptyIconRect(body);
            DataHubGui.Icon(icon, DataHubIcons.Of(Table.DataType));

            Rect title = new(body.x, icon.yMax + EditorTableStyles.EmptyLineGap, body.width, EditorMetrics.RowHeight);

            GUI.Label(title, isEmpty
                ? EmptyMessage
                : NoMatchMessage, styles.EmptyTitle);

            Rect hint = new(body.x, title.yMax, body.width, EditorMetrics.RowHeight);

            GUI.Label(hint, isEmpty
                ? EmptyHint
                : NoMatchHint, styles.EmptyHint);

            GUIContent label = isEmpty
                ? new GUIContent(string.Format(CreateFirstFormat, ObjectNames.NicifyVariableName(Table.DataType.Name)),
                    DataHubIcons.New)
                : new GUIContent(ClearFilterLabel);

            GUIStyle style = isEmpty
                ? styles.HeaderPrimaryButton
                : styles.HeaderButton;

            float width = style.CalcSize(label).x;
            Rect button = new(body.center.x - width * 0.5f, hint.yMax + EmptyButtonGap, width,
                DataHubStyles.ButtonHeight);

            if (!GUI.Button(button, label, style))
                return;

            Action action = isEmpty
                ? hooks.Create
                : hooks.ClearFilter;

            action?.Invoke();
        }

        private bool DrawBody(Rect body, DataHubStyles styles, DataValidation validation, DataTableHooks hooks)
        {
            float rowHeight = EditorTableStyles.RowHeight;
            float frozen = _columns.FrozenWidth;
            float contentHeight = _filtered.Count * rowHeight;
            float scrolledWidth = _columns.TotalWidth - frozen;

            Rect scrollArea = new(body.x + frozen, body.y, Mathf.Max(0f, body.width - frozen), body.height);
            Vector2 view = VisibleSize(scrollArea.size, new Vector2(scrolledWidth, contentHeight));

            _viewHeight = view.y;
            _viewWidth = view.x;
            _hoveredIndex = HoveredIndex(body, view.y);

            Rect frozenArea = new(body.x, body.y, frozen, view.y);
            HandleFrozenWheel(frozenArea, contentHeight);

            int first = Mathf.Max(0, Mathf.FloorToInt(_scroll.y / rowHeight));
            int last = Mathf.Min(_filtered.Count, Mathf.CeilToInt((_scroll.y + view.y) / rowHeight) + 1);
            bool isChanged = false;

            _scroll = GUI.BeginScrollView(scrollArea, _scroll, new Rect(0f, 0f, scrolledWidth, contentHeight));

            Rect scrolledVisible = new(_scroll.x, _scroll.y, view.x, view.y);

            for (int i = first; i < last; i++)
            {
                Rect row = new(0f, i * rowHeight, Mathf.Max(scrolledWidth, view.x), rowHeight);

                if (DrawRow(row, i, false, scrolledVisible, styles, validation, hooks))
                    isChanged = true;
            }

            float gridHeight = Mathf.Min(view.y, contentHeight - _scroll.y);
            DrawGrid(false, _scroll.y, gridHeight);

            // Over the rows and drawn in every pass, so the IDs of the controls after the table never move.
            if (DrawEditor(styles, validation))
                isChanged = true;

            GUI.EndScrollView();

            GUI.BeginClip(frozenArea);

            Rect frozenVisible = new(0f, 0f, frozen, view.y);

            for (int i = first; i < last; i++)
            {
                Rect row = new(0f, i * rowHeight - _scroll.y, frozen, rowHeight);

                if (DrawRow(row, i, true, frozenVisible, styles, validation, hooks))
                    isChanged = true;
            }

            DrawGrid(true, 0f, gridHeight);
            GUI.EndClip();

            // Like the grid, the edge stops under the last row instead of running down the empty table.
            DrawFrozenEdge(new Rect(frozenArea.x, frozenArea.y, frozenArea.width, gridHeight));

            return isChanged;
        }

        private int HoveredIndex(Rect body, float viewHeight)
        {
            Vector2 mouse = Event.current.mousePosition;

            if (!body.Contains(mouse)
                || mouse.y > body.y + viewHeight)
                return NoRow;

            int index = Mathf.FloorToInt((mouse.y - body.y + _scroll.y) / EditorTableStyles.RowHeight);

            return index < _filtered.Count
                ? index
                : NoRow;
        }

        // The frozen columns sit outside the scroll view, so a wheel turned over them is passed on by hand.
        private void HandleFrozenWheel(Rect frozenArea, float contentHeight)
        {
            Event current = Event.current;

            if (current.type != EventType.ScrollWheel
                || !frozenArea.Contains(current.mousePosition))
                return;

            float maxScroll = Mathf.Max(0f, contentHeight - _viewHeight);
            _scroll.y = Mathf.Clamp(_scroll.y + current.delta.y * WheelStep, 0f, maxScroll);

            current.Use();
        }

        private bool DrawRow(Rect rect, int index, bool isFrozenPart, Rect visible, DataHubStyles styles,
            DataValidation validation, DataTableHooks hooks)
        {
            DataRow row = _filtered[index];

            // Deleted from outside since the last rebuild, which the next project change takes care of.
            if (row.Asset == null)
                return false;

            // Once per row and pass, and the scrolled part is drawn first. Every event comes after a layout, which
            // reads the asset for all of them: a script asset is read in full on every call.
            if (!isFrozenPart
                && Event.current.type == EventType.Layout)
                row.Serialized.UpdateIfRequiredOrScript();

            bool isSelected = _selection.Contains(row);
            bool isRepaint = Event.current.type == EventType.Repaint;

            EditorRows.DrawRowBackground(rect, index, index == _hoveredIndex, isSelected);

            if (isFrozenPart)
                DrawCheckEdge(rect, row);

            // Before the cells, so a click into a cell control also selects its row.
            bool isChanged = HandleRowInput(rect, index, row, isFrozenPart, visible, hooks);

            float shift = isFrozenPart
                ? 0f
                : _columns.FrozenWidth;

            // Summed along the way: asking the columns for each start adds up every width before it, per cell and row.
            float start = 0f;

            for (int i = 0; i < _columns.All.Count; i++)
            {
                DataColumn column = _columns.All[i];
                float left = start - shift;
                start += column.Width;

                if (DataTableColumns.IsFrozen(i) != isFrozenPart)
                    continue;

                // Columns scrolled out of view sideways are skipped like rows below the fold.
                if (left + column.Width < visible.x
                    || left > visible.xMax)
                    continue;

                Rect cell = Inset(new Rect(left, rect.y, column.Width, rect.height));

                if (!isFrozenPart
                    && HandleCellInput(cell, column, row, isSelected, visible, validation, hooks))
                    isChanged = true;

                // A cell only paints and holds no control, so the other events skip its texts and lookups. The text
                // box draws the edited cell, over the rows.
                if (!isRepaint
                    || (_editor.Row == row
                        && _editor.Column == column))
                    continue;

                DrawCell(cell, column, row, isSelected, styles);
            }

            return isChanged;
        }

        private static void DrawCell(Rect cell, DataColumn column, DataRow row, bool isSelected,
            DataHubStyles styles)
        {
            switch (column.Kind)
            {
                case EDataColumnKind.Name:
                    GUIStyle style = isSelected
                        ? styles.NameBold
                        : styles.Name;

                    string tooltip = AssetDatabase.GetAssetPath(row.Asset);
                    Rect icon = DataCell.DrawAssetName(cell, row.Asset, style, tooltip);
                    GUI.Label(icon, new GUIContent(string.Empty, PingTooltip));

                    break;

                case EDataColumnKind.Check:
                    DrawCheck(cell, row, styles);
                    break;

                case EDataColumnKind.Field:
                    DrawField(cell, column, row, isSelected, styles);
                    break;

                case EDataColumnKind.FieldText when IsEditableText(column, row):
                    DataCell.DrawBox(LineRect(cell), row.CellText(column), styles.CellText);
                    break;

                case EDataColumnKind.Computed:
                case EDataColumnKind.FieldText:
                    DrawText(cell, column, row, styles);
                    break;
            }
        }

        private static void DrawText(Rect cell, DataColumn column, DataRow row, DataHubStyles styles)
        {
            string text = row.CellText(column);

            GUIStyle detail = column.Alignment == TextAnchor.MiddleRight
                ? styles.DetailNumber
                : styles.Detail;

            GUI.Label(cell, new GUIContent(text, text), detail);
        }

        private static void DrawField(Rect cell, DataColumn column, DataRow row, bool isSelected,
            DataHubStyles styles)
        {
            SerializedProperty property = row.Serialized.FindProperty(column.PropertyPath);

            // A row of a derived type always has the base type's fields, so this only happens for an
            // asset whose script changed since the columns were built.
            if (property == null)
                return;

            DataCell.DrawValue(LineRect(cell), property, column, isSelected, styles);
        }

        // A text column of the project that can write this row's text right now, like a localized string that
        // already has a key.
        private static bool IsEditableText(DataColumn column, DataRow row)
        {
            if (!column.IsEditable
                || column.FieldText is not IDataEditableFieldText editor)
                return false;

            SerializedProperty property = row.Serialized.FindProperty(column.PropertyPath);

            return property != null
                && editor.CanEdit(property);
        }

        // A cell the text box can edit: a number field, a text field or an editable text column.
        private static bool IsTyped(DataColumn column, DataRow row)
        {
            if (column.Kind == EDataColumnKind.FieldText)
                return IsEditableText(column, row);

            if (column.Kind != EDataColumnKind.Field
                || !column.IsEditable)
                return false;

            SerializedProperty property = row.Serialized.FindProperty(column.PropertyPath);

            return property != null
                && DataCell.IsTyped(property);
        }

        // The extension writes the text and its undo step itself, often outside the asset, so the edit reaches
        // this row only and the row reads its asset again afterwards.
        private void WriteFieldText(DataRow row, DataColumn column, SerializedProperty property, string text,
            DataValidation validation)
        {
            IDataEditableFieldText editor = (IDataEditableFieldText)column.FieldText;

            try
            {
                editor.SetText(property, text);
            }
            catch (Exception exception)
            {
                CustomLogger.LogError(string.Format(TextFailedFormat, column.Header, exception.Message), row.Asset);
            }

            row.Serialized.Update();
            validation.Validate(row);
            CountProblems();
        }

        // A click or a drop on a cell of the scrolled part. Clicks with Shift or Ctrl only change the selection.
        private bool HandleCellInput(Rect cell, DataColumn column, DataRow row, bool isSelected, Rect visible,
            DataValidation validation, DataTableHooks hooks)
        {
            Event current = Event.current;

            if (!column.IsEditable
                || !cell.Contains(current.mousePosition)
                || !visible.Contains(current.mousePosition))
                return false;

            if (column.Kind == EDataColumnKind.FieldText)
            {
                if (!IsClick(current)
                    || !IsEditableText(column, row))
                    return false;

                BeginEdit(row, column, validation);
                current.Use();

                return true;
            }

            if (column.Kind != EDataColumnKind.Field)
                return false;

            SerializedProperty property = row.Serialized.FindProperty(column.PropertyPath);

            if (property == null)
                return false;

            Rect line = LineRect(cell);

            if (property.propertyType == SerializedPropertyType.ObjectReference
                && DataCell.TryTakeDrop(line, column.FieldType, out Object dropped))
            {
                property.objectReferenceValue = dropped;
                ApplyEdit(row, column, property, validation);

                return true;
            }

            if (!IsClick(current))
                return false;

            switch (property.propertyType)
            {
                case SerializedPropertyType.Integer:
                case SerializedPropertyType.Float:
                case SerializedPropertyType.String:
                    BeginEdit(row, column, validation);
                    break;

                case SerializedPropertyType.Boolean:
                    if (!DataCell.ToggleRect(line).Contains(current.mousePosition))
                        return false;

                    property.boolValue = !property.boolValue;
                    ApplyEdit(row, column, property, validation);

                    break;

                case SerializedPropertyType.Enum:
                    ShowEnumMenu(line, row, column, property, hooks);
                    break;

                // Like Unity's object field: the round button picks, a click on the name finds the asset.
                case SerializedPropertyType.ObjectReference when isSelected:
                    if (DataCell.PickerRect(line).Contains(current.mousePosition))
                        ShowObjectPicker(row, column, property);
                    else if (property.objectReferenceValue != null)
                        EditorGUIUtility.PingObject(property.objectReferenceValue);

                    break;

                default:
                    return false;
            }

            current.Use();
            return true;
        }

        private static bool IsClick(Event current) => current.type == EventType.MouseDown
            && current.button == 0
            && !current.shift
            && !EditorGUI.actionKey;

        private static bool IsHiddenMember(Type enumType, string member)
        {
            FieldInfo field = enumType?.GetField(member, BindingFlags.Public | BindingFlags.Static);

            return field != null
                && field.IsDefined(typeof(HideInInspector), false);
        }

        private void BeginEdit(DataRow row, DataColumn column, DataValidation validation)
        {
            CommitEdit(validation);

            SerializedProperty property = row.Serialized.FindProperty(column.PropertyPath);

            if (property == null)
                return;

            string text = column.Kind == EDataColumnKind.FieldText
                ? row.CellText(column)
                : DataCell.EditText(property, column);

            _editor.Begin(row, column, text);
        }

        // The menu answers outside the GUI pass, so its choice is kept with its cell and written on the next draw.
        // A member marked [HideInInspector] stays out of it, like a "none" that only code may set.
        private void ShowEnumMenu(Rect cell, DataRow row, DataColumn column, SerializedProperty property,
            DataTableHooks hooks)
        {
            string[] names = property.enumDisplayNames;
            string[] members = property.enumNames;
            List<int> shown = new();

            for (int i = 0; i < names.Length; i++)
            {
                if (!IsHiddenMember(column.FieldType, members[i]))
                    shown.Add(i);
            }

            GUIContent[] options = new GUIContent[shown.Count];

            for (int i = 0; i < shown.Count; i++)
                options[i] = new GUIContent(names[shown[i]]);

            EditorUtility.DisplayCustomMenu(cell, options, shown.IndexOf(property.enumValueIndex), (_, _, selected) =>
            {
                _choiceRow = row;
                _choiceColumn = column;
                _choiceIndex = shown[selected];

                hooks.Repaint?.Invoke();
            }, null);
        }

        // Written even when the row has the value already, so a choice also brings every other selected row along.
        private bool ApplyChoice(DataValidation validation)
        {
            if (_choiceRow == null)
                return false;

            DataRow row = _choiceRow;
            DataColumn column = _choiceColumn;

            _choiceRow = null;
            _choiceColumn = null;

            if (!IsLive(row))
                return false;

            row.Serialized.Update();
            SerializedProperty property = row.Serialized.FindProperty(column.PropertyPath);

            if (property == null
                || property.propertyType != SerializedPropertyType.Enum)
                return false;

            property.enumValueIndex = _choiceIndex;
            ApplyEdit(row, column, property, validation);

            return true;
        }

        private void ShowObjectPicker(DataRow row, DataColumn column, SerializedProperty property)
        {
            _pickerRow = row;
            _pickerColumn = column;
            _pickerId = _pickerControlId;

            // Every pick lands in this group or a later one, so a cancel can take them all back.
            Undo.IncrementCurrentGroup();
            _pickerUndoGroup = Undo.GetCurrentGroup();

            ShowObjectPickerMethod.MakeGenericMethod(column.FieldType).Invoke(null,
                new object[] { property.objectReferenceValue, false, string.Empty, _pickerId });
        }

        // The picker reports by command, tagged with the ID it was opened with. It writes into the cell it was
        // opened on. Its own undo on cancel only covers Unity's object fields, so the table takes its picks back.
        private bool HandlePickerCommand(DataValidation validation)
        {
            Event current = Event.current;

            if (_pickerRow == null
                || current.type != EventType.ExecuteCommand
                || EditorGUIUtility.GetObjectPickerControlID() != _pickerId)
                return false;

            switch (current.commandName)
            {
                case ObjectSelectorUpdatedCommand:
                    ApplyPick(EditorGUIUtility.GetObjectPickerObject(), validation);
                    break;

                case ObjectSelectorClosedCommand:
                    ApplyPick(EditorGUIUtility.GetObjectPickerObject(), validation);
                    EndPick();
                    break;

                case ObjectSelectorCanceledCommand:
                    Undo.RevertAllDownToGroup(_pickerUndoGroup);
                    EndPick();
                    Revalidate(validation);
                    break;

                default:
                    return false;
            }

            current.Use();
            return true;
        }

        private void ApplyPick(Object picked, DataValidation validation)
        {
            DataRow row = _pickerRow;
            DataColumn column = _pickerColumn;

            if (!IsLive(row))
                return;

            Object value = DataCell.Fit(picked, column.FieldType);

            // An asset of another type is no answer. None clears the field.
            if (picked != null
                && value == null)
                return;

            row.Serialized.Update();
            SerializedProperty property = row.Serialized.FindProperty(column.PropertyPath);

            if (property == null
                || property.objectReferenceValue == value)
                return;

            property.objectReferenceValue = value;
            ApplyEdit(row, column, property, validation);
        }

        private void EndPick()
        {
            _pickerRow = null;
            _pickerColumn = null;
        }

        // The text box over the edited cell or its idle stand-in, so the table draws the same controls either way.
        private bool DrawEditor(DataHubStyles styles, DataValidation validation)
        {
            if (!_editor.IsEditing)
            {
                DataCellEditor.DrawIdle(styles.CellText);
                return false;
            }

            DataRow row = _editor.Row;
            DataColumn column = _editor.Column;
            int index = _filtered.IndexOf(row);
            int columnIndex = IndexOfColumn(column);

            if (index < 0
                || columnIndex < 0)
            {
                CommitEdit(validation);
                DataCellEditor.DrawIdle(styles.CellText);

                return true;
            }

            float rowHeight = EditorTableStyles.RowHeight;
            Rect cell = LineRect(Inset(new Rect(_columns.Left(columnIndex) - _columns.FrozenWidth, index * rowHeight,
                column.Width, rowHeight)));

            GUIStyle style = column.Alignment == TextAnchor.MiddleRight
                ? styles.CellNumber
                : styles.CellText;

            switch (_editor.Draw(cell, style))
            {
                case EDataTextBoxResult.Commit:
                    CommitEdit(validation);
                    return true;

                case EDataTextBoxResult.Cancel:
                    _editor.End();
                    return true;

                case EDataTextBoxResult.CommitNext:
                    CommitAndMove(row, columnIndex, 1, validation);
                    return true;

                case EDataTextBoxResult.CommitPrevious:
                    CommitAndMove(row, columnIndex, -1, validation);
                    return true;

                default:
                    return false;
            }
        }

        // Tab writes the text and opens the next text cell of the row, like in a spreadsheet.
        private void CommitAndMove(DataRow row, int columnIndex, int step, DataValidation validation)
        {
            CommitEdit(validation);

            if (!IsLive(row))
                return;

            for (int i = columnIndex + step; i >= 0 && i < _columns.All.Count; i += step)
            {
                DataColumn column = _columns.All[i];

                if (!IsTyped(column, row))
                    continue;

                BeginEdit(row, column, validation);
                ScrollToColumn(i);

                return;
            }
        }

        private void ScrollToColumn(int index)
        {
            float left = _columns.Left(index) - _columns.FrozenWidth;
            float right = left + _columns.All[index].Width;

            if (left < _scroll.x)
            {
                _scroll.x = left;
                return;
            }

            if (right > _scroll.x + _viewWidth)
                _scroll.x = right - _viewWidth;
        }

        private bool IsEditShown() => _filtered.Contains(_editor.Row)
            && IndexOfColumn(_editor.Column) >= 0;

        private int IndexOfColumn(DataColumn column)
        {
            for (int i = 0; i < _columns.All.Count; i++)
            {
                if (_columns.All[i] == column)
                    return i;
            }

            return NoRow;
        }

        // A row of the current rows whose asset still exists. A rebuild replaces every row object.
        private bool IsLive(DataRow row) => row != null
            && row.Asset != null
            && _rows.Contains(row);

        private void MoveEdit(DataRow row)
        {
            if (row == null)
                _editor.End();
            else
                _editor.MoveTo(row);
        }

        // One line per column edge over the rows, not per cell, and none below the last row.
        private void DrawGrid(bool isFrozenPart, float top, float height)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            float shift = isFrozenPart
                ? 0f
                : _columns.FrozenWidth;

            for (int i = 0; i < _columns.All.Count; i++)
            {
                // The edge after the last frozen column is drawn stronger, by the caller.
                if (DataTableColumns.IsFrozen(i) != isFrozenPart
                    || i == DataTableColumns.FrozenCount - 1)
                    continue;

                float x = _columns.Left(i) + _columns.All[i].Width - shift - EditorMetrics.SeparatorThickness;

                EditorGUI.DrawRect(new Rect(x, top, EditorMetrics.SeparatorThickness, height),
                    DataHubStyles.GridColor);
            }
        }

        // A hairline at the frozen edge, and a soft shadow once columns slide under it.
        private void DrawFrozenEdge(Rect frozenArea)
        {
            DataHubGui.Fill(new Rect(frozenArea.xMax - EditorMetrics.SeparatorThickness, frozenArea.y,
                EditorMetrics.SeparatorThickness, frozenArea.height), EditorPalette.Separator);

            if (_scroll.x <= 0f)
                return;

            DataHubGui.Fill(new Rect(frozenArea.xMax, frozenArea.y, FrozenShadowWidth, frozenArea.height),
                new Color(0f, 0f, 0f, FrozenShadowAlpha));
        }

        // One undo step for the whole edit, however many selected rows it reached.
        private void ApplyEdit(DataRow row, DataColumn column, SerializedProperty property, DataValidation validation)
        {
            int group = Undo.GetCurrentGroup();

            row.Serialized.ApplyModifiedProperties();
            validation.Validate(row);

            if (_selection.Contains(row))
            {
                foreach (DataRow other in _selection)
                {
                    if (other == row)
                        continue;

                    other.Serialized.Update();
                    DataCell.Copy(property, other.Serialized.FindProperty(column.PropertyPath));
                    other.Serialized.ApplyModifiedProperties();
                    validation.Validate(other);
                }
            }

            Undo.SetCurrentGroupName(string.Format(EditUndoFormat, column.Header));
            Undo.CollapseUndoOperations(group);

            CountProblems();
        }

        private bool HandleRowInput(Rect rect, int index, DataRow row, bool isFrozenPart, Rect visible,
            DataTableHooks hooks)
        {
            Event current = Event.current;

            if (!rect.Contains(current.mousePosition)
                || !visible.Contains(current.mousePosition))
                return false;

            if (current.type == EventType.ContextClick)
            {
                if (!_selection.Contains(row))
                    SelectSingle(index);

                ContextRow = row;
                ContextColumn = ColumnAt(current.mousePosition.x, isFrozenPart, rect, out Rect cell);
                ContextRect = GUIUtility.GUIToScreenRect(cell);

                current.Use();
                hooks.ShowContextMenu?.Invoke();

                return true;
            }

            if (current.type != EventType.MouseDown
                || current.button != 0)
                return false;

            // Only the frozen name and badge are not controls. A click anywhere else has to reach the cell.
            if (isFrozenPart)
                return HandleNameClick(index, row, hooks);

            if (current.shift)
                SelectRange(index);
            else if (EditorGUI.actionKey)
                Toggle(index, row);
            else if (!_selection.Contains(row)
                || _selection.Count == 1)
                SelectSingle(index);
            else
                return false;

            return true;
        }

        // The column under an x of one part of the table, which lays out its own columns from zero.
        private DataColumn ColumnAt(float x, bool isFrozenPart, Rect row, out Rect cell)
        {
            float shift = isFrozenPart
                ? 0f
                : _columns.FrozenWidth;

            for (int i = 0; i < _columns.All.Count; i++)
            {
                if (DataTableColumns.IsFrozen(i) != isFrozenPart)
                    continue;

                DataColumn column = _columns.All[i];
                cell = new Rect(_columns.Left(i) - shift, row.y, column.Width, row.height);

                if (x >= cell.x
                    && x < cell.xMax)
                    return column;
            }

            cell = row;
            return null;
        }

        private bool HandleNameClick(int index, DataRow row, DataTableHooks hooks)
        {
            Event current = Event.current;
            current.Use();

            // Remembered so a drag that starts here carries the rows out of the table.
            _dragRow = row;

            float iconRight = DataHubStyles.CellPadding + EditorTableStyles.IconSize;

            if (current.mousePosition.x <= iconRight)
                EditorGUIUtility.PingObject(row.Asset);

            if (current.shift)
            {
                SelectRange(index);
                return true;
            }

            if (EditorGUI.actionKey)
            {
                Toggle(index, row);
                return true;
            }

            SelectSingle(index);

            if (current.clickCount == 2)
                hooks.Rename?.Invoke();

            return true;
        }

        // Dragging a name drags the selected rows, so they can be dropped on a list in the Contents tab,
        // on a field in any inspector, or in the Project window.
        private void HandleDragStart()
        {
            Event current = Event.current;

            if (current.type == EventType.MouseUp)
                _dragRow = null;

            if (current.type != EventType.MouseDrag
                || _dragRow == null)
                return;

            Object[] dragged = _selection.Contains(_dragRow)
                ? _selectedAssets
                : new[] { _dragRow.Asset };

            _dragRow = null;

            DragAndDrop.PrepareStartDrag();
            DragAndDrop.objectReferences = dragged;
            DragAndDrop.StartDrag(dragged.Length == 1
                ? dragged[0].name
                : string.Format(DragManyFormat, dragged.Length));

            current.Use();
        }

        private bool HandleKeys(DataTableHooks hooks)
        {
            Event current = Event.current;

            if (current.type != EventType.KeyDown
                || GUIUtility.keyboardControl != 0
                || _filtered.Count == 0)
                return false;

            if (current.keyCode == KeyCode.F2)
            {
                current.Use();
                hooks.Rename?.Invoke();

                return false;
            }

            if (!TryGetKeyTarget(current.keyCode, out int target))
                return false;

            if (current.shift)
                SelectRange(target);
            else
                SelectSingle(target);

            ScrollTo(target);
            current.Use();

            return true;
        }

        private bool TryGetKeyTarget(KeyCode key, out int target)
        {
            switch (key)
            {
                case KeyCode.DownArrow:
                    target = _cursorIndex + 1;
                    break;

                case KeyCode.UpArrow:
                    target = _cursorIndex - 1;
                    break;

                case KeyCode.Home:
                    target = 0;
                    break;

                case KeyCode.End:
                    target = _filtered.Count - 1;
                    break;

                default:
                    target = NoRow;
                    return false;
            }

            target = Mathf.Clamp(target, 0, _filtered.Count - 1);

            return true;
        }

        private void SelectSingle(int index)
        {
            _selection.Clear();
            _selection.Add(_filtered[index]);
            _anchorIndex = index;
            _cursorIndex = index;

            UpdateSelectedAssets();
        }

        private void Toggle(int index, DataRow row)
        {
            if (!_selection.Remove(row))
                _selection.Add(row);

            _anchorIndex = index;
            _cursorIndex = index;

            UpdateSelectedAssets();
        }

        // From the anchor, which stays, to the given row, which becomes the cursor that the arrow keys move.
        private void SelectRange(int index)
        {
            if (_anchorIndex < 0)
            {
                SelectSingle(index);
                return;
            }

            _selection.Clear();

            int from = Mathf.Min(_anchorIndex, index);
            int to = Mathf.Max(_anchorIndex, index);

            for (int i = from; i <= to; i++)
                _selection.Add(_filtered[i]);

            _cursorIndex = index;

            UpdateSelectedAssets();
        }

        // Rebuilt only when the selection changes, so the inspector panel sees the same array every
        // frame and keeps its cached editor.
        private void UpdateSelectedAssets()
        {
            List<Object> assets = new();

            foreach (DataRow row in _filtered)
            {
                if (_selection.Contains(row))
                    assets.Add(row.Asset);
            }

            _selectedAssets = assets.ToArray();
        }

        private void ScrollTo(int index)
        {
            float rowHeight = EditorTableStyles.RowHeight;
            float top = index * rowHeight;

            if (top < _scroll.y)
            {
                _scroll.y = top;
                return;
            }

            float bottom = top + rowHeight;

            if (bottom > _scroll.y + _viewHeight)
                _scroll.y = bottom - _viewHeight;
        }
    }
}