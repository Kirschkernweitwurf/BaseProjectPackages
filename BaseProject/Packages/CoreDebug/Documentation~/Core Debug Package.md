---
type: Start Page
package: Core Debug
tags:
  - debugging
summary: "The in-game debug tools: a debug menu with a cheat console and a log console, and debug shapes that also show up in a build."
---
# Core Debug Package

📦 **Package** · reusable, works in any of our projects

**Tags:** #debugging

The in-game debug tools: a debug menu with a cheat console and a log console, and debug shapes that also show up in a build. Leave this package out of the release project and none of it ships.

## Debug menu

Press **F1** in play mode (the default binding) to open the debug menu. It remembers whether you last had the cheat console or the log console open.

| Part | What it does |
| --- | --- |
| **Cheat console** | Type a command and press Enter. `help` lists every command the game has. Programmers add commands with `[CheatCommand]`; anyone can bundle several into their own command with a [💌 Cheat Macro](Scriptable%20Objects/Cheat%20Macro.md). |
| **Log console** | Shows the same log as Unity's Console, in the running game. It starts recording before the first scene, so nothing is missed while the menu is closed. |

The prefabs for the menu and both consoles are in the Content package.

The debug menu only exists in the editor and in development builds. Programmers can keep it in a release build by defining `BASE_DEBUG_MENU`, for example in the build profile's scripting defines.

## Debug drawing

`DebugDraw` draws lines, arrows, boxes, spheres and text labels that are visible in the Game view and in development builds, not only in the Scene view. Programmers call it from code; everyone else sees the result.

From the cheat console, `debugdraw_enabled` switches it on and off and `debugdraw_clear` removes everything currently drawn.

## Good to know

All `DebugDraw` calls are removed from release builds automatically. Programmers can keep them by defining `BASE_DEBUG_DRAW`.

For the code side, see the package [README](../README.md).

## Components

Every component has its own page. [🗳️ Components](Core%20Debug%20Components.md) lists them all.

### Debug menu

| Component | What it does | For |
| --- | --- | --- |
| [🗞️ Debug Menu Controller](Components/Debug%20Menu%20Controller.md) | The debug menu that holds the cheat console and the log console. Toggle with F1. | Programmers |
| [🗞️ Cheat Console View](Components/Cheat%20Console%20View.md) | The cheat console window: input field, log and suggestions. | Programmers |
| [🗞️ Cheat Console Controller](Components/Cheat%20Console%20Controller.md) | Runs cheat commands: Enter runs, Tab completes, arrow keys walk the history. | Programmers |
| [🗞️ Log Console View](Components/Log%20Console%20View.md) | Shows the Unity console inside the game, also in builds. | Programmers |

## Scriptable Objects

| Page | What it is | Prefix |
| --- | --- | --- |
| [💌 Cheat Macro](Scriptable%20Objects/Cheat%20Macro.md) | Your own cheat command that runs several cheats in a row | `CM_` |

## Reading these docs

Every page shows its icon and who it is for right under the title. Links to it carry the same icon:

| Area | Everyone | Programmers only |
| --- | --- | --- |
| Components 🗳️ | 🔖 | 🗞️ |
| Scriptable Objects 📬 | 💌 | ✉️ |
| Tools 🧰 | 🪛 | 🔧 |

The **Tags** line under the badge says who needs a page (`#artist`, `#designer`, `#sound`, `#programmer`) and what it is about (`#ui`, `#animation`, `#audio`, ...). In Obsidian, click a tag to list every page with it. In any other app, search the folder for the tag, for example `#artist`. [All tags](Core%20Debug%20Tags.md) lists every page of this package by tag.

Menu paths are defaults. They can be moved with the Menu Item Manager in the Tools package, so your project may differ.

Something wrong or missing? [Open an issue](https://github.com/Kirschkernweitwurf/BaseProjectPackages/issues). Half a sentence is enough.