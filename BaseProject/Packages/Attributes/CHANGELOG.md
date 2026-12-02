# Changelog

All notable changes to this package are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this package uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

Changes made before 1.7.5 were not recorded.

## [Unreleased]

## [1.10.0] - 2026-12-02

### Added

- `IReferencePickerNames` lets a project name the implementations a `[ReferencePicker]` offers in plain words: a
  menu path and one sentence on what each does, shown in the picker and as the tooltip of the picked one.

## [1.9.1] - 2026-10-28

### Changed

- The runtime reference validator works out once per field which validation rules apply, so fields without a
  validation attribute cost nothing on later scene loads. On a date scene with 1,600 behaviours a scan dropped from
  about 35 ms to 3 ms. Each `IValidationRule` now names its attribute through `AttributeType`.

## [1.9.0] - 2026-10-17

### Changed

- The inspector switch is called `Attribute Inspector` under `Tools > Base Packages > Editor` and is checked
  while the inspector is on. It was `Disable Attribute Inspector`, checked while off. Docs pages show the new
  menu paths.

## [1.8.12] - 2026-10-15

### Added

- `ReferenceValidation.Collect` runs the validation attributes of an object from code and returns one line per
  problem, so editor tools like the Data Hub show the same problems as the inspector.

## [1.8.11] - 2026-10-15

### Changed

- Docs pages have descriptive file names that are unique across a vault with every package. The start page is
  `Attributes Package.md`, the other root pages are `Attributes Pages.base`, `Attributes Tags.md` and `Attributes
  Tools.md`, so Ctrl+O in Obsidian shows what a page is about. Every renamed page has a matching title, and
  links, the README and the documentation URL point to the new names.

## [1.8.10] - 2026-10-14

### Changed

- Every docs page has properties (type, package, audience, tags, summary) for Obsidian, and `Pages.base` shows
  them as a sortable table. `Tags.md` is regenerated from them.

## [1.8.9] - 2026-10-05

### Added

- Tags in the docs. Every page has a **Tags** line saying who needs it and what it is about, and
  `Tags.md` lists every page of the package by tag.

## [1.8.8] - 2026-10-05

### Fixed

- Docs links work on GitHub. Links write spaces as `%20`, and every docs folder and page is stored with the
  same case as its name, so nothing breaks on case-sensitive systems.

## [1.8.7] - 2026-10-05

### Changed

- Team docs follow the new layout. Page files are named after their title, each section has an overview
  page (`Components.md`, `Tools.md`, ...) next to its folder, and every page starts with a badge line
  saying what it is and who it is for.

## [1.8.6] - 2026-10-05

### Added

- Team documentation in `Documentation~`, moved over from the old wiki and checked against the code.
  `documentationUrl` now points at it.

## [1.8.5] - 2026-09-07

### Changed

- `StateKey` and `FirstDraw` sit in the namespace above the editor core. They were the only two things
  the collections reached into it for, while the core reaches into the collections to draw a list, so
  the two used each other in a circle. Every namespace under the editor already sees the one they are
  in now, so nothing needed a using for it.

### Fixed

- Two drawers named their cast attribute `attribute`, which hides the one every drawer inherits and
  forced them to write `this.attribute` to reach it. They call it `settings` like the rest.
- `InfoBoxHandler.Order` names which of its two interfaces it inherits its documentation from.
- Six handlers no longer name the drawers namespace they stopped using when the compact help box moved
  out of it, and eight using blocks are back in order. Both were left behind by that move.

## [1.8.3] - 2026-09-06

### Added

- `HeaderItemCollectorTests`, covering which header controls a type declares and which are passed
  over. Every rule there fails silently: a method carrying the attribute but the wrong signature is
  skipped rather than reported, so a button that never appears looks like one nobody wrote.

### Changed

- Four members that only their own type used are private: the two collection confirm labels, the
  inspector switch preference key and the gutter width.
- The drawers and the editor core no longer use each other in a circle. `CompactHelpBox`,
  `MemberRenderer`, `HeaderItemRenderer` and `HeaderItemCollector` moved into the core. None of
  the four draws a property, none of them used anything that stayed behind, and the header
  feature now sits in one place instead of two.
- Assembly references are GUIDs rather than names, matching the ones already written that way.
  A GUID reference survives an assembly being renamed; a name reference silently stops
  resolving. Unity's own assemblies stay named, since they have no GUID to point at.
- Reading which header controls a type declares moved out of `HeaderItemRenderer` into
  `HeaderItemCollector`, together with the tooltip text and the play mode check. None of the three
  draws anything, and behind the renderer none of them could be reached without a live header.
- The live sample behind an attribute page moved out of `AttributeReferencePane` into
  `AttributeSamplePreview`. The object carrying the attribute, the inspector drawing it, the script
  it came from and the snippet read out of that script are one lifetime: built together, reused
  together when the same page is opened twice, and destroyed together or a temporary object and an
  editor are left behind on every page turn. Clearing the keyboard focus now happens before that
  teardown rather than after it, which is the safer order of the two.

### Fixed

- Missing `param` tags on `MemberContext` and `TitleRenderer`, and a doc comment left behind on
  nothing after whatever it described was removed.
- The reflected header item field follows the naming the rest of the ecosystem uses for a
  private static readonly.
- A field on the nested sort block no longer hides a method of the same name on the type around it.
  It is `SortOrder` now.
- `AttributeSamplePreview` no longer carries a using nothing in it needs.
- Edit mode tests build their objects outside any scene. They used to be created in whatever scene
  happened to be open, so every run put them in it and a run that never reached its teardown left
  them there to be saved with it. They go through `EditorUtility.CreateGameObjectWithHideFlags` now,
  which never puts them in a scene at all, so they cannot show up in the hierarchy or be saved
  however the run ends.
- Three stray blank line runs and a comment that had come loose from the string it describes.
  `RequireComponentAuditWindow` carried an explanation of why `Description` is declared after the
  two labels it reads, sitting below that field with seven blank lines under it.

## [1.8.0] - 2026-09-05

### Added

- `documentationUrl` and `changelogUrl` in `package.json`, so the Package Manager window
  links straight to the README and to this file.
- An `AssemblyInfo` opening the editor assembly's internals to the test assembly, which reference
  the editor assembly now too. The editor half was unreachable from any test until now.
- Tests for `ElementLabel`, the text a list row is titled and filtered by.
- Tests for `ListDrawerState`, covering the per-instance, per-field key its filter is stored under.
- Tests for `FirstDraw`, the single first draw tracker the merge below leaves behind.
- Tests for `AttributeNames`, `StateKey` and `PathUtility`: the display names shown in messages,
  the keys per field editor state is filed under, and the paths the path drawers hand back.
- Tests for `ConditionEvaluator`, the editor half of every conditional attribute, including that
  an edit reaches a condition before it is applied to the object.
- Tests for `PropertySorter`, covering pinning, stability, a run moving as one and a field being
  unable to leave its section.
- Tests for `ArraySizeLimits`, covering the bounds read off a field and whether the add and
  remove controls draw, including that a string is not treated as an array.
- Tests for `ValueResolver`, covering literals, field, property and method references, a member
  holding nothing, and the fallback when a reference cannot be resolved.
- Tests for `NumericPropertyClamp` and `ColorAttributeUtility`: component wise clamping across
  every numeric type, and resolving a color from a hex or a preset.
- Tests for `EnumButtonLayout`, covering the plain and flags paths, the zero member getting no
  button, and every label lining up with the bit it writes.

### Changed

- `EnumButtonLayout` measures its button width the first time it is asked for instead of while
  building. Measuring reads the editor styles, which only exist while something is drawn, so
  building a layout no longer has to happen inside a repaint.

### Removed

- `ListDrawerState.IsFirstDraw` and `ListDrawerState.Forget`, which duplicated `FirstDraw` down to
  the same key and the same body. `TableRenderer` uses `FirstDraw` like `StartExpandedHandler`
  already did, `SamplePreviewDefaults` forgets one tracker instead of two, and `ListDrawerState` is
  left owning only the filter. The two copies had drifted: only `FirstDraw` cleared on entering
  play mode, so a table kept a fold the same field on a plain list did not.