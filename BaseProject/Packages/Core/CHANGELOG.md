# Changelog

All notable changes to this package are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this package uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

Changes made before 2.1.4 were not recorded.

## [Unreleased]

### Added

- Tooltip hints: `TooltipEntry` takes `isHint` for one quiet line of icon and text at the end of a tooltip, like a
  shortcut's button and what it does. `TooltipPanel.hint` shows it next to the icon; a hint never names the tooltip
  and gets no hairline.
- `ScreenshotManager.ScreenshotDirectory`: the folder screenshots are saved to, so tools can open it.
- Game actions (`Base.CorePackage.GameActions`): `GameAction`, `IGameActionSystem`, the plain C# `GameActionResolver`
  and its scene host `GameActionSystem`, `GameActionReactor` and `CheatActionRunner`. Every game event becomes an
  action that rules and feedback can change, cancel or follow up, resolved depth first.
- `GameActionReactor` fields explain themselves in the Inspector and on their own docs page.
- `Menu.OnClosing` runs when the close animation starts, and `PauseMenu.Unpausing` fires then, so a HUD can
  start returning while the pause menu animates out instead of waiting for `OnPauseStateChanged`.
- `MenuManager.TopMenu`, `TopMenuChanged`, `IsOnTop(component)` and `IsScreenOnTop(menu)`: one answer to what is on
  top, for Back, the focus and every input shortcut. A component belongs to the nearest menu above it, or to the
  scene while no menu is open.
- `MenuManager.CanShowOnTop(menu)` tells whether a menu would come on top if it opened now.
- `Menu.Closing` event and `MenuModule.OnMenuClosing`, raised when the close animation starts.
- `Menu.Open(parent, isEmbedded)`, `Menu.IsEmbedded` and `Menu.ParentMenu`: an embedded menu, like a tab, forms one
  screen with its parent. `MenuGroupModule` opens its tabs embedded, also a tab opened from outside.
- `TooltipService.KeepClear(owner, area)` and `ReleaseClear(owner)`: a tooltip that opens beside its target
  opens past an area running alongside the target, like a marker pointing at it from the side, instead of
  covering it.
- `TooltipService.Dock(owner, area)` and `ReleaseDock(owner)`: every tooltip opens in one fixed area, top right
  corner first, instead of beside its target, so it stops covering what sits around the target.
- Tooltips as one card: `TooltipView.sourcePanel` shows a header from `TooltipData.Source`, which an
  `ITooltipSourceProvider` next to the trigger supplies, or from a lone titled entry. `TooltipPanel` gets an optional
  eyebrow, icon frame and separator (`SetSeparated`), and `TooltipEntry` an optional `Eyebrow`.
- `TooltipService.Pin()`, `Unpin()`, `IsPinned`, `IsPinnedBy(caller)` and `PinnedChanged`: the shown tooltip stays
  while other requests come and go; its own trigger may still rebuild it.
- `TooltipView` motion and tail: a docked tooltip slides in (`slideDistance`), moving on to the next thing fades the
  new content in (`swapDuration`), `IsMotionReduced` drops the slide, and an optional `tail` points at the target
  while the tooltip opens beside it. The same tooltip again (same header or first title) skips the fade.
- `TooltipEntry.IsAside` and `TooltipView.asideCard`: entries can go into a second card beside the main one, like the
  terms a pinned tooltip mentions.
- `ETooltipPlacement.AboveTarget`: the tooltip opens above its target with the tail pointing down, growing away
  from the screen's middle, and beside it when there is no room. It follows its target, so the tail stays on it while
  the target pops up. `TooltipData.Placement` carries it from the trigger to the view, `TooltipView` **Target Gap** sets
  the space, beside a target too, so the tail has room at every resolution.
- `TooltipService.KeepVisible(owner, area)`, `ReleaseVisible(owner)` and the `TooltipKeepVisible` component: areas
  like HUD panels that a tooltip above its target must not cover.
- `TooltipKeepClear` component: a tooltip beside a thing inside or alongside a panel, like a row of a list, opens past
  the panel, through `TooltipService.KeepClear`.
- Tooltip links: `TooltipLink`, `ITooltipLinkProvider`, `TooltipData.Links`, the `TooltipLinkGroup` component and the
  `TooltipSubjectView` base class. Things a tooltip's text names, like the card a rule deals, show beside the tooltip
  as a card of their own with a picture and their own panels, on the main card's far side from the target. A row of
  links too wide for either side of the target stacks each link's panels below its picture. `TooltipView` gets
  **Link Template** and **Row**; with a row, a tooltip above its target lines up the bottoms of its cards, so nothing
  taller than the main card hangs down onto the target.
- `MenuManager.GetOpenMenus(list)` fills a list with every open menu, so code that looks at all of them needs no
  scene search.

### Changed

- **Breaking:** `MenuManager.ClaimBack(owner, onBack)` takes a component and a callback, and `ReleaseBack` a
  component. The menu manager now calls the claim instead of only staying quiet, and a claim acts only while its
  owner's screen is on top, newest first. Claimants stop listening to the cancel action themselves.
- Back goes to exactly one receiver: the newest claim on the top screen, else the innermost menu of the top screen
  that listens to Back, else the default back menu. A top menu that does not listen keeps Back from the menus behind
  it; before, Back skipped it and closed a menu the player could not see.
- A menu stops counting as open for input when its close starts, not when it ends.
- The default back menu no longer opens below a menu of higher priority, where it was hidden and only paused the
  game.
- `MenuGroupModule`'s next and previous tab actions only act while the group's screen is on top.
- `TooltipPanel`'s icon frame only shows for entries made with `isIconFramed: true`
  (`TooltipEntry.IsIconFramed`), so a full color icon like an emoji no longer sits on a tile meant for tinted
  glyphs. A framed icon now shows in the new **Framed Icon** image on the frame, a plain one in **Icon**, so the
  icon no longer has to be a child of the frame. Panels that keep a frame need a Framed Icon, and their entries
  need `isIconFramed: true`.
- `TooltipKeepVisible` and `TooltipService.KeepVisible` no longer send a tooltip above its target to beside it, where
  it covered the target's neighbors, like the other cards of a hand. The tooltip grows the other way along its target
  when that clears the area, and covers the area otherwise. An above tooltip with no room above opens beside its
  target as high as it can go.
- `TooltipView` places the tail beside a target on the main card, also when a link or the aside card is taller, and
  a lone tooltip title without a text shows only as the header, without an empty panel below it. A tooltip above its
  target that can't grow outward, like a wide one near the screen's edge, grows toward the middle before it gives up
  and opens beside the target.

### Fixed

- A tooltip with one titled entry and no icon stays one panel instead of moving its title into the **Source Panel**
  header. As a header the title sat a header's and a panel's padding above its text, far more than in any other
  panel. A lone entry with an icon or without a text still names the tooltip in the header.

- `TooltipView` waits until its target rests before it picks a side and a spot, then keeps both: a tooltip above a
  card that was still rising switched to beside it, or to its other side, halfway through. New **Settle Speed** and
  **Max Settle Wait** fields set when a target counts as resting and how long a tooltip waits at most. A tooltip above
  its target moves along with it on the side it picked.

- `TooltipKeepClear` and `TooltipService.KeepClear` only push away the tooltips of targets in the area or right beside
  it. A card in the middle of the screen sent its tooltip past every kept-clear panel at its height, like a list on
  the left and counters on the right, so it stuck to the screen's left edge.
- `TooltipView` tail always points into its target: above a narrow target the card moves over until the tail reaches,
  near the screen's bottom a tooltip beside its target sits low enough, and where the side can't make it, like a chip
  in a screen corner, the tooltip opens above the target instead.
- A tooltip anchor that is a rect outside every canvas, like a marker riding along with a 3D card, is measured with
  the main camera instead of as screen pixels.
- `TooltipView` beside a short target, like a row of a list, rises until its tail meets the target's middle, so the
  tail keeps clear of the rounded corner instead of sitting on it.
- `TooltipView` measures its real screen scale, so the tail points at the target's middle and every gap in canvas
  units lands right, also when a parent is scaled, like a text size zoom.
- `MenuManager` picks the menu that receives Back on every open and close, not only when the top menu changes.
  A menu that closed below the top, like one closing while another opens at the same priority, stayed the back
  target, so Back did nothing until the top changed.

## [5.4.0] - 2026-10-28

### Changed

- `SceneLoadingManager.LoadSceneAsync` raises `SceneLoadEvents.OnSceneLoadStarted` before it unloads the old
  scenes instead of after, so a loading screen also hides the old scenes disappearing one by one.

## [5.3.1] - 2026-10-24

### Fixed

- A `PauseMenu` destroyed while open, like when its scene unloads behind it, now ends the pause. Before,
  `PauseMenu.IsPaused` stayed `true` for the rest of the session.

## [5.3.0] - 2026-10-24

### Added

- `TooltipTrigger.ScreenRect` tells where the object sits on screen, measured like Beside Target placement, so
  tools like a gamepad cursor can point at it.

## [5.2.0] - 2026-10-23

### Added

- `MenuManager.ClaimBack` and `ReleaseBack` let something use the Back press for a step of its own, like putting down
  a card held with a gamepad, without also closing a menu or opening the default back menu.

## [5.1.1] - 2026-10-23

### Fixed

- `MenuResetModule` no longer resets the content roots of nested menus. A tab closing together with its parent
  menu stayed open and transitioning, and took every back press.

## [5.1.0] - 2026-10-23

### Added

- `TooltipView.ShowDelay` reads and sets the show delay at runtime, for example from a settings menu.

## [5.0.0] - 2026-10-18

### Added

- `MenuGroupModule` shows several menus inside its menu as tabs, one at a time. Opening a tab closes the
  others, the old tab finishes closing before the new one opens, and Back can return to a default tab first.
  Groups can be nested, and only the innermost open group reacts to the optional next and previous tab actions.
- `Menu.IsTransitioning` is public, and the new `Menu.IsClosing` tells a closing menu from an opening one.
- Tooltips show several panels at once, each with an optional icon, title and text, through `TooltipEntry`
  and the new `TooltipPanel`. Texts grow up to a maximum width and wrap after that.
- `ITooltipProvider` lets components add tooltip panels built at hover time, and `TooltipTrigger.Refresh`
  rebuilds a visible tooltip. `TooltipTrigger` has an optional title.
- `TooltipTrigger.Placement` puts the tooltip beside the hovered object instead of the cursor, for UI elements
  and 3D objects. At Cursor falls back to it without a mouse. `TooltipTrigger.Anchor` picks another object to
  place it beside, and `Show On Hover` off with `Show` and `Hide` lets scripts with their own hover rules drive it.
- `TooltipTrigger` also shows its tooltip while its object is selected with a gamepad or the keyboard.
- `TooltipView` waits a short delay and fades in, but shows the next tooltip at once when one just hid. It
  picks its spot while appearing and keeps it, so it no longer wanders when its anchor moves on screen.

### Changed

- BREAKING: `TooltipView` draws `TooltipPanel`s instead of one text. Replace its Text Element with a Panel
  Template, and read `TooltipData.Entries` instead of the removed `TooltipData.Message`.
- BREAKING: `TooltipData.GetScreenPosition` is now `TooltipData.GetScreenAnchor`, a screen rect. The
  constructors that take a position still work.

### Fixed

- A tooltip never takes the pointer, so it can no longer flicker by covering the object it explains.
- Dragging something across a `TooltipTrigger` no longer shows its tooltip.

## [4.0.12] - 2026-10-17

### Changed

- Docs pages show the menu paths of the reorganized Base Packages menus.

## [4.0.11] - 2026-10-15

### Changed

- Regenerate Menu Identifiers always logs its result, also when nothing had to change, so a manual run
  gives visible feedback.

## [4.0.10] - 2026-10-15

### Changed

- Docs pages have descriptive file names that are unique across a vault with every package. The start page is
  `Core Package.md`, the other root pages are `Core Components.md`, `Core Pages.base`, `Core Scriptable Objects.md`,
  `Core Tags.md` and `Core Tools.md`, so Ctrl+O in Obsidian shows what a page is about. Every renamed page has a
  matching title, and links, the README and the documentation URL point to the new names.

## [4.0.9] - 2026-10-14

### Changed

- Every component has its own docs page: what it does, how to set it up, every Inspector field with type and
  default, and related pages. The grouped pages were split up; what is left of them is a short guide.
- `Components.md` and the start page list every component, grouped by what it is for.
- Every docs page has properties (type, package, audience, tags, summary) for Obsidian, and `Pages.base` shows
  them as a sortable table. `Tags.md` is regenerated from them.

## [4.0.8] - 2026-10-05

### Added

- Tags in the docs. Every page has a **Tags** line saying who needs it and what it is about, and
  `Tags.md` lists every page of the package by tag.

## [4.0.7] - 2026-10-05

### Fixed

- Docs links work on GitHub. Links write spaces as `%20`, and every docs folder and page is stored with the
  same case as its name, so nothing breaks on case-sensitive systems.

## [4.0.6] - 2026-10-05

### Changed

- Team docs follow the new layout. Page files are named after their title, each section has an overview
  page (`Components.md`, `Tools.md`, ...) next to its folder, and every page starts with a badge line
  saying what it is and who it is for.

## [4.0.5] - 2026-10-05

### Added

- Team documentation in `Documentation~`, moved over from the old wiki and checked against the code.
  `documentationUrl` now points at it.

## [4.0.4] - 2026-09-07

### Fixed

- Two locals and a parameter in the event bus window no longer hide members of the window itself.

## [4.0.2] - 2026-09-06

### Changed

- The three state machine style classes that only their own type used are private.
- Assembly references are GUIDs rather than names, matching the ones already written that way.
  A GUID reference survives an assembly being renamed; a name reference silently stops
  resolving. Unity's own assemblies stay named, since they have no GUID to point at.
- The event bus inspector and the menu manager editor no longer declare a reference to the service
  locator. Neither has used a single type from it since they were split out.
- Every inherited style value in the event bus window now names `EditorTableStyles`, the type that
  declares it, rather than reaching it through `EventBusStyles`. Reading a base member through a
  derived name hides which type owns it and breaks silently the day the base changes.
- Disposing the styles reads as one line. `EditorStyleSet` is an ordinary C# object.
- `EventBusWindow` is 919 lines instead of 1010. What it lists moved into `EventBusModel`: the buses
  in the loaded scenes, the events the chosen one holds, the filtered set and the rows. The window
  keeps what was asked for, which is the search text, the leak filter, the expansion set and the
  sort, and hands those in. The model is rebuilt four times a second while play mode runs and the
  drawing is not, which is the line the two were split along.
- The tooltip system, the raycast helpers and the object pools each moved into their own assembly.
  They shared one with the activation helpers and the noise generator while having nothing to do with
  any of them, so `Base.CorePackage` needed TextMeshPro, the Input System, the tweening package and
  the service locator to compile two components that need none of it. It needs the attributes and the
  utility helpers now, and nothing else. No file moved, so nothing that already points at these
  scripts has to be repointed.
- `EventBusWindow` is 1010 lines instead of 1157. The state badges and their tooltips moved into
  `EventBusBadges`, the tab separated export into `EventBusReport`, and the sort column, its
  direction and both comparisons into `EventBusSorting`. A comment that had come loose from the
  array it describes is back on it, along with three runs of stray blank lines.
- `CameraProvider` moved into its own assembly, `Base.CorePackage.CameraUtility`. It was the only
  thing outside this package that ever reached into `Base.CorePackage`, and reaching it meant taking
  the activation helpers, the noise generator, the object pools, the raycast helpers and the whole
  tooltip system along with it. `Base.CorePackage` is now a leaf that nothing outside Core references.

### Fixed

- The event bus column layout no longer computes a remainder nothing reads, and the neutral badge
  color is read from the type that declares it rather than through the one that inherits it.
- `StateMachinePane` builds its title as a local. Only the constructor ever touched it.
- Edit mode tests build their objects outside any scene. They used to be created in whatever scene
  happened to be open, so every run put them in it and a run that never reached its teardown left
  them there to be saved with it. They go through `EditorUtility.CreateGameObjectWithHideFlags` now,
  which never puts them in a scene at all, so they cannot show up in the hierarchy or be saved
  however the run ends.
- Releasing a service on the way out no longer reports it as missing. `MenuManager.Shutdown`,
  `MenuCursorModule`, `MenuTimeScaleModule` and `MenuInputMapModule` all used the reporting lookup, so
  a scene unload that took the service down first turned a clean teardown into one error per object.
  They use the optional lookup now, which is what it is for. Acquiring is unchanged and still reports.

## [3.0.0] - 2026-09-06

### Changed

- Two systems left this package and the one assembly everything referenced became fifteen, so
  upgrading needs work in every project using it. Install `Base Audio` if the project
  plays sound and `Base Core Debug` if it uses the debug menu, then add
  `Base.CorePackage.MenuManaging` and `Base.CorePackage.SceneManagement` to any assembly
  definition that referenced `Base.CorePackage` for either of them. Nothing was renamed, so
  the code itself does not change.
- One assembly per system instead of one for all sixteen. A project that only wants the event
  bus no longer compiles the menu framework, the pooling helpers and the scene loader with it.
  The six small leaves nothing depends on stay together in `Base.CorePackage`, which keeps its
  name and its GUID so existing references still resolve.
- `Screenshot` is its own assembly despite being a single file. It is the only thing in that
  group reaching into `Input`, and the assembly every consumer references should not drag
  `Input` along behind it.
- The editor half splits the same way, with the event bus inspector, the state machine monitor
  and the menu manager windows each on their own and the input map drawer left in
  `Base.CorePackage.Editor`.
- The blanket `InternalsVisibleTo` that opened the whole runtime to the whole editor assembly
  is replaced by one on the event bus alone, aimed at the inspector window that reads its
  handler table. Nothing else crosses a boundary, so nothing else had to be widened.

### Removed

- The audio system, which moved to `Base Audio`. It reads nothing in this package, which is
  why its name carries no `Core` and why it installs without Core.
- The debug menu, the cheat console, the log console and debug drawing, which moved to
  `Base Core Debug` along with their tests. They are meant to be absent from a shipping build,
  which is easier to guarantee by not installing them than by stripping them.
- Both `AssemblyInfo` files. The assemblies they sat on no longer have internals anyone reads.

## [2.1.5] - 2026-09-05

### Added

- `documentationUrl` and `changelogUrl` in `package.json`, so the Package Manager window
  links straight to the README and to this file.
- An `AssemblyInfo` opening the editor assembly's internals to the test assembly, which references
  the editor assembly now too. Its 28 files could not be named by any test.
- Tests for `StateMachineLayout`, covering columns by distance from the entry state, unreachable
  states being parked behind, any state targets, and columns being centred.