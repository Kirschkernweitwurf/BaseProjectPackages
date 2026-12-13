---
type: Component
package: Core
audience: Everyone
tags:
  - designer
  - artist
  - ui
summary: Draws the tooltip panels beside the cursor or the hovered object and keeps them on screen.
---
# Tooltip View

🔖 **Component** · for everyone

**Tags:** #designer #artist #ui

Draws the tooltip beside the cursor or the hovered object, never letting it leave the screen. It prefers the right side with the tops lined up and flips to the left or upward when there is no room. A tooltip waits until its object has come to rest, like a card at the top of its hover pop, then picks its side and spot once and keeps them, so it never jumps to another side while the object is still moving. A tooltip beside its object stays at that spot, so it never wanders when the object moves on screen, for example under a camera that follows the pointer. A trigger set to Above Target gets its tooltip above the object instead: the card's bottom edge one gap above the object, its edge lined up with the object's edge on the side away from the screen's middle, and the tail pointing down. When that would cover an area kept visible, it grows toward the middle instead if that clears the area, and covers it otherwise. A tooltip that can't grow outward, like a wide one near the screen's edge, grows toward the middle instead. It only opens beside the object when it would leave the screen or move so far that the tail can't reach the object's middle either way, and then as high as it can go, so it covers as little as possible of what lies beside the object. Unlike a tooltip beside its target, it moves along with the object on the side it picked, so the tail stays on it when the object slides on or the camera sways. The tail always points into its target, as close to its middle as the rounded corners allow: a tooltip beside a target near the screen's bottom sits low enough for it, a narrow target gets the card moved over, and where the side can't reach, the tooltip opens above the target. While the Tooltip Service holds a dock, every tooltip opens in the dock area instead, its top right corner in the area's top right. A tooltip can have several panels, for example a description plus one panel per keyword it mentions. Each panel is a copy of the first one. Things the text names, like the card a rule deals, can come along as links: each shows as a card of its own with a picture and its own panels in a [Tooltip Link Group](Tooltip%20Link%20Group.md) beside the main card, on the side away from the object, or the side the tooltip grows to above it. A row of links too wide for either side of the object stacks each link's panels below its picture instead of covering the object. The tail always stays on the main card. One per UI is enough; every Tooltip Trigger uses it.

**Add it:** Inspector › **Add Component** › search `Tooltip View`. Only one per GameObject.

## How to use it

1. Build the content: an empty RectTransform with a layout group and a Content Size Fitter. A Vertical Layout Group stacks the panels, a Horizontal one lines them up side by side.
2. Build one panel inside it with a [Tooltip Panel](Tooltip%20Panel.md).
3. Add **Tooltip View** and drag in the content, the panel and the content's RectTransform.
4. Put it under the top-most canvas so it draws above everything.

## Fields

### Settings

| Field | Type | Default | What it does |
| --- | --- | --- | --- |
| **Screen Offset** | Vector2 | (15, 15) | Distance in pixels between the anchor and the tooltip. |
| **Edge Margin** | Number | 8 | Distance in pixels the tooltip keeps away from the screen edge. |
| **Target Gap** | Number | 30 | Space between the target and the card's edge while the tail points at it, beside or above, in canvas units. Leaves room for the tail. Beside a target, Screen Offset wins when it is larger. |

### Timing

| Field | Type | Default | What it does |
| --- | --- | --- | --- |
| **Show Delay** | Number | 0.3 | Seconds the pointer rests before a tooltip shows. Unscaled, so it also works while paused. |
| **Fade Duration** | Number | 0.1 | Seconds a tooltip takes to fade in. |
| **Warm Duration** | Number | 0.4 | Seconds after a tooltip hid in which the next one shows at once, without delay or fade. |
| **Slide Distance** | Number | 8 | How far a tooltip in the dock slides in from the right while it fades in, in canvas units. 0 only fades. |
| **Swap Duration** | Number | 0.12 | Seconds a tooltip that moves straight on to the next thing takes to bring its new content in. |
| **Settle Speed** | Number | 150 | Speed below which the target counts as resting, in canvas units per second. A tooltip waits for its target to rest before it picks its spot, so it never switches sides while the target still moves, like a card rising on hover. |
| **Max Settle Wait** | Number | 0.5 | Longest a tooltip waits for its target to rest, in seconds, after the show delay. A target that never stops, like one under a swaying camera, still gets its tooltip. |

### References

| Field | Type | Default | What it does |
| --- | --- | --- | --- |
| **Content** | GameObject |  | **Required.** Content GameObject that holds the tooltip visuals. |
| **Panel Template** | Tooltip Panel |  | **Required.** First panel inside the content. Further entries get copies of it, next to it. |
| **Source Panel** | Tooltip Panel |  | Header of the card, filled from the tooltip's source: what the panels explain. A tooltip with one titled entry and no source shows that title here and only its text below, when the entry has an icon or no text. Optional: without it every entry is a panel of its own. |
| **Aside Card** | Transform |  | Second card beside the main one for entries marked Is Aside, like the terms a pinned tooltip mentions; shown only while it holds some. Its panels are copies of the panel template. Optional: without it those entries join the main card. |
| **Link Template** | Tooltip Link Group |  | First link group inside the content, next to the main card: the picture of something the text names, like the card a rule deals, and a card with its panels. Further links get copies of it. Optional: without it links are left out. |
| **Row** | Horizontal Or Vertical Layout Group |  | Layout group that lines up the main card, the aside card and the links. Optional: with it, a tooltip above its target lines up their bottoms, so a taller link never hangs down onto the target, and every other tooltip their tops. |
| **Tooltip Rect** | Rect Transform |  | **Required.** RectTransform used for positioning, the rect of the content object. |
| **Tail** | Rect Transform |  | Small pointer on the tooltip's edge toward its target while it opens beside or above it, like on a popover. Authored on the left edge pointing left, pivot on its base; flipped when the tooltip opens left of the target, turned to point down from the card's bottom edge when it opens above, hidden in the dock and at the cursor. Optional. |
| **Tail Margin** | Number | 22 | Distance the tail keeps from the tooltip's edges, in canvas units, so it never sits on a rounded corner: at least the card's corner radius. A short target gets the tooltip raised until the tail meets its middle. |
| **Canvas** | Canvas |  | Filled in automatically. Canvas the tooltip lives under. Auto-assigned from the parents when empty. |

## Good to know

- **Motion:** a tooltip in the dock slides in while it fades; moving straight on to the next thing only fades the new content in, and the same tooltip again (rebuilt, pinned, or hovered again right away) just changes in place. Set `IsMotionReduced` from a Reduce Motion setting to drop the slide.

- **One card:** put the panel template and a **Source Panel** inside one shared background, and the tooltip reads as a card: the header names what it explains (from an `ITooltipSourceProvider` next to the trigger's providers), every titled panel after it gets its **Separator**. A lone titled entry with an icon names the tooltip too: its title and icon go into the header and its text below. A lone title without a text is just the header. A lone titled entry with a text and no icon stays one panel, so the text sits right under its title. Hint entries (`isHint`) don't count here: a lone titled entry with a hint after it still names the tooltip and the hint follows as a quiet line without a hairline.

- **Links:** an `ITooltipLinkProvider` next to the trigger adds `TooltipLink`s, each a subject for the picture and its own panels. Put the **Link Template** in the content next to the main card and set **Row** to the content's layout group. The links go on the main card's far side from the object, the first one closest. A tooltip with only links and a header still shows, so the main card can just name the object.

- The content starts hidden and only shows while a trigger is hovered.
- Copied panels are kept and reused, so a big tooltip only creates them once.
- Sweeping the pointer across the screen stays calm thanks to the show delay, while moving from one tooltip straight to the next shows it as soon as the next object rests, without the delay.
- **Moving objects:** an object that is still moving when its tooltip is due, like a card that pops up on hover, gets its tooltip once it rests, so the tooltip picks its side for where the object ends up. Raise **Settle Speed** to show tooltips earlier, lower it to wait for a calmer object.
- Code can change the show delay at runtime through `ShowDelay`, for example for a tooltip speed setting.
- The content gets a Canvas Group that never takes the pointer, so a tooltip covering its own object cannot make it flicker.

## Related

- [🔖 Tooltip Panel](Tooltip%20Panel.md)
- [🔖 Tooltip Link Group](Tooltip%20Link%20Group.md)
- [🔖 Tooltip Trigger](Tooltip%20Trigger.md)
- [🗞️ Tooltip Service](Tooltip%20Service.md)