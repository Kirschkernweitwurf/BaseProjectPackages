# Changelog

All notable changes to this package are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this package uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.12.0] - 2026-12-14

### Changed

- A field with a `[Label]` takes it as its column title and as its name in the Used In lists, like in the inspector,
  so a field named after code can read as the designer knows it.

## [1.11.0] - 2026-12-14

### Changed

- A dropdown in the table leaves out enum members marked `[HideInInspector]`, so a value only code may set, like a
  "none", can't be picked there.

## [1.10.1] - 2026-12-14

### Fixed

- A dropdown cell in the table shows the same clean rounded box on hover as a text cell. Its box took the border
  of Unity's popup, which leaves room for the arrow, and stretched into a blur.

## [1.10.0] - 2026-12-14

### Added

- `IDataPreview.SetRepaint` hands a preview a way to redraw only the hub, for a picture that renders between
  frames. Without it such a preview had to redraw every open window.

### Fixed

- The Used In tab draws only the lines in view. For a card that fits into 76 lists it repainted in about 20 ms and
  now in about 5.

## [1.9.1] - 2026-12-14

### Fixed

- A save, an import or another change to the project no longer stalls the window for most of a second. The usage
  check reads again only the assets that changed on disk and follows the scenes again only when one of them or an
  asset they reach changed.
- Moving the mouse over the table or scrolling it costs about half as much. Cells are only worked out when they
  are painted, each row reads its asset once per pass and the columns are placed in one sweep per row.
- The Used In tab reads each deck and list once per pass instead of on every event.

## [1.9.0] - 2026-12-09

### Added

- Tab and Shift+Tab write a cell and move to the next or previous cell of the row.

### Fixed

- A value typed into a cell no longer lands in another cell after a click on another row, a scroll or a table
  switch. The table now types into one text box that knows its cell. Dropdowns and the object picker write into
  the cell they were opened from.
- The side panel no longer writes text typed for one asset into the next one when the selection changes.
- A count typed into a Contents or Used In line stays with its line when another line is removed. Used In minus
  and typed counts work for assets whose lines hold different counts.
- With a Problems or Warnings filter on, the selected row stays in the table while it gets fixed in the side panel.
- Delete and Replace also find references that are not saved yet.
- Replace treats a reference inside a list of structs, like the card of a deck entry, as the field it is and names
  its list and line.
- Undo after New or Duplicate no longer takes the new asset out of its collection while the file stays.
- Escape in the object picker of a cell puts the old reference back.
- An edit no longer stalls the window for most of a second in a big project. The usage check reads only the
  assets changed since its last run instead of every data asset.
- A click in the tree no longer throws while the page changes.
- The Compare window drops an asset deleted while it is open instead of throwing on every redraw.
- Sheet imports keep the spaces and line breaks of a text, report a number like "1,000" that could be a thousand
  or a decimal instead of reading it as 1 and find sprites and other sub-assets by their own name.

## [1.8.0] - 2026-12-02

### Added

- Sheet imports write text columns too, through their `IDataEditableFieldText`. A text comes in before its
  translations, whatever the sheet's column order, and an empty cell leaves its text alone.

## [1.7.0] - 2026-12-02

### Added

- `IDataEditableFieldText` turns a field text column into text boxes, so a designer writes a text right in the
  table. The extension writes it with its own undo step, for example into a string table.
- `IDataFieldText.HeaderSuffix`: several field texts for one type now each get a column, like a second one for the
  German text.

## [1.6.0] - 2026-12-02

### Changed

- A table of a concrete type no longer lists a derived type that has a table of its own, so such assets show in
  their own table only. Tables of abstract types, like "All Cards", still list every derived type.

## [1.5.0] - 2026-12-01

### Added

- `IDataCatalog` marks a type that lists every asset of a kind, like a save catalog. Being listed there no
  longer counts as use, so the usage check warns again about assets nothing else uses.
- `IDataCreateRule.IsPool` marks a collection as a random pool. An asset another data asset or scene uses may
  stay out of it without a problem.

### Fixed

- The usage check no longer reaches through a collection or a catalog from a scene, so a scene that shows a
  catalog does not mark everything in it as used.
- With several collections of one type, an asset in any of them is no longer reported missing, and Duplicate
  adds the copy to each collection its original is in.

## [1.4.1] - 2026-12-01

### Fixed

- Duplicate adds the copy to the collection only when the original is in it. An asset kept out of the list on
  purpose no longer drags its copies in.

## [1.4.0] - 2026-10-31

### Added

- Overview page the hub opens on: one tile per table with its problems and warnings, and one list of every asset
  that needs a look.
- Preview tab in the side panel, with the new `IDataPreview` extension for project cards like a rendered card
  face. Types without one show Unity's asset preview. The row's checks are listed under it.
- Pinned assets (per person and project) and recent edits in the sidebar.
- Columns menu to show or hide columns per table, and Hide on the column title menu.
- Value filters: right click a cell to keep only rows with that value, shown as removable chips.
- Compare window that puts the selected rows side by side and lights the fields that differ.
- `IDataValidator.CollectWarnings` for project warnings.

### Changed

- New look: brand mark in the sidebar, page headers with an accent eyebrow, bold title and description, the
  table on a rounded card, and section labels in the sidebar. Colors still come from the Editor UI Theme.

## [1.3.2] - 2026-10-28

### Changed

- Docs pages use the new Used In section names and explain that create rules can keep assets out of a
  collection.

## [1.3.1] - 2026-10-17

### Changed

- Docs pages show the menu paths of the reorganized Base Packages menus.

## [1.3.0] - 2026-10-17

### Changed

- The Used In tab calls its sections "Already in" and "Could also go into". "Not in use" read as if the
  selected asset was unused, while it listed the decks it could still join.

## [1.2.0] - 2026-10-17

### Added

- `IDataCreateRule.NeedsCollection`: a project can exempt assets from the "Not in collection" problem, like a
  card that belongs to one deck and must stay out of a random pool. Every asset still needs its collection by
  default.

## [1.1.0] - 2026-10-17

### Added

- `IDataFieldText`: shows every field of a type as one read-only text column instead of one column per inner
  field. A localized string, for example, can show its text instead of a table GUID and a key id. The column is
  exported to sheets and skipped on import.
- `IDataTable.IsFieldHidden` and `IDataTable.IsColumnHidden`: a table can leave out base class fields and
  computed columns that mean nothing for its type. Both default to showing everything, so existing tables
  need no change.
- `IDataColumn.Tooltip` and `IDataColumn.IsNumeric`: a computed column can explain itself on its title, and a
  numeric one lines up on the right in a narrow column like number fields.
- `IDataTable.Description` and `IDataHubPage.Description`: what the data or page is, shown when hovering the
  tree entry and the title.

### Changed

- Rewrite the tooltips in a friendlier voice that also says what a thing is for, not only what it does. Number
  columns now mention the right click bulk change, read-only columns where to edit instead.
- The title subtitle shows only the asset count. The C# type moved into the title tooltip.
- List cells say "3 entries" instead of "3 items", which read wrong on a list of items.
- A tool or undo that changes the saved table selection now switches the table right away.

### Fixed

- Column dividers inside a group no longer cut through the group title, like the middle of "Mood Scores".

## [1.0.3] - 2026-10-16

### Changed

- Shorten every tooltip to one plain line. Column titles no longer repeat their own name or explain sorting,
  and only show an edit hint where clicking the cell is not enough.
- A field's own `[Tooltip]` now replaces the generic column text instead of being stacked on top of it.
- Reword messages and hints in plain language, for example "Not used anywhere yet" and "All good".
- Document the window in full: finding rows, the side panel, the check column, bulk changes and spreadsheet
  sync. Add `IDataUsageCheck` and `IDataSummary` to the start page.

## [1.0.2] - 2026-10-16

### Added

- Bulk edit: right click a number cell, or a column title for all shown rows, to add to, multiply or set the
  value of many rows at once. A preview shows the first rows before and after; whole numbers are rounded and
  `[Min]` and `[Range]` are respected, and both are said in the box. One undo step.
- `IDataSummary`: a live summary of an asset at the top of its Contents tab, drawn by the project, like the
  mood balance of a deck.
- Replace Everywhere on right click: swaps an asset for another in every list and field of the data assets,
  with a preview of every spot. A collection that already holds the new asset only loses the old one, and a
  list that cannot hold it keeps the old one. Left empty, the asset is removed everywhere instead.
- `IDataUsageCheck`: an amber warning on assets nothing uses yet, for the types the project names. Being in
  its own collection does not count, other data assets and saved scenes do. The filter next to the search
  has a Warnings segment, and the status line counts them.
- Sheet menu: copy the shown rows as tab separated text for any spreadsheet, paste edited rows back, or
  export and import a CSV file. Rows are matched by name and columns by title, every change and every line
  that could not be used is shown before anything is applied. Numbers keep their full precision, "0,5" and
  "0.5" both read, and semicolon files from a German Excel are recognized.
- Ctrl+C copies the selected rows, or every shown row, for a spreadsheet; Ctrl+V pastes edited rows back
  through the import preview.
- Show in Data Hub in the Project window's context menu: opens the table of the selected asset with its row
  selected.

### Changed

- A new or revealed asset hidden by the search or the filter clears them, so it is never selected unseen.
- Counts in the Check column sit on an opaque pill, so they stay readable on a selected row.

## [1.0.1] - 2026-10-15

### Added

- Contents tab: the asset lists of the selected asset as counts per entry, with minus, plus, a typed count,
  remove, an add row and drop from the table.
- Used In tab: every list in the project that can hold the selected rows, with their count and minus, plus
  and a typed count that apply to every selected row.
- Actions in the toolbar and on right click: run a `[Button]` method on every selected asset.
- Drag rows by their name to drop the selected assets on lists, fields or the Project window.
- Shortcuts in the table: Ctrl+D duplicates, Delete deletes, F2 or a double click on a name renames,
  Ctrl+A selects every row, Ctrl+F jumps to the search, Shift with the arrow keys, Home or End extends
  the selection.
- An empty table offers a button for the first asset, an empty search result one that clears the filters.
- A status line under the table with the shown, selected and problem counts.
- Tooltips on every column title say what the column holds and how to edit it, led by the field's own
  `[Tooltip]` when it has one. Every button, tab, filter and tree entry explains itself on hover too.

### Fixed

- The window stayed empty after a script reload. It now sets itself up again whenever its helpers are gone.
- Column titles are no longer cut off. Columns the user never resized grow to fit their title.

### Changed

- The asset counts in the type tree are plain dimmed numbers instead of badges.
- Reworked look: every pane has a header with its title, the table a breadcrumb title with labeled
  buttons, a wide search and an All or Problems switch, the side panel the selected asset and segmented
  tabs.
- The type tree has icons, foldable groups and a rounded selection.
- The name and check columns stay in place while the other columns scroll sideways.
- Cells show plain values and turn into fields under the mouse. Asset references become pickers on
  selected rows only, and still take a drop on any row.
- Numbers are right-aligned, toggles centered, and floats no longer show rounding noise like
  0.300000011920929.
- The check column shows a quiet check mark for a fine row and a red count for a broken one, which also
  gets a red edge.
- Struct titles no longer leave an empty band above the other column titles.
- Contents and Used In draw each list as a card with one stepper per entry, light up the list a drag is
  over, and split Used In into lists that hold the selection and lists that could.
- Rename opens on the row's name and only mentions the saved name when the naming conventions change it.

## [1.0.0] - 2026-10-15

### Added

- Data Hub window under `Tools > Base Packages > Assets > Data Hub`: a type tree, a table with one column per
  serialized field and inline editing through `SerializedObject`, and the inspector of the selected rows.
- Nested serializable structs flatten into one column per field, grouped under the struct name. Backing field
  names of `[field: SerializeField]` properties are shown cleanly.
- Sorting, resizable columns that remember their width, search over names and values, a problems-only filter.
- Multi-edit: changing a cell of a selected row writes the value to every selected row in one undo step.
- New, Duplicate, Rename and Delete. New assets follow the naming conventions and join their collection.
  Delete removes every reference from the project's data assets before moving the files to the trash.
- Check column with the problems of the validation attributes, the project's validators and missing
  collection membership.
- Extension interfaces `IDataTable`, `IDataColumn`, `IDataValidator`, `IDataCreateRule` and `IDataHubPage`,
  found through `TypeCache`.