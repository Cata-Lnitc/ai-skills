# Dashboard Interactions

[Skill instructions](liquid-dashboard-interactions/SKILL.md) · [Design prompts](liquid-dashboard-interactions/references/video-prompts.md) · [Implementation guide](liquid-dashboard-interactions/references/interaction-guide.md) · [Demo source](liquid-dashboard-interactions/assets/dashboard.html)

Use one interaction to explain where the user is, what changed, or how to return. For a larger dashboard, pair effects that support the same task.

| Task | Suggested combination | What to check |
| --- | --- | --- |
| Move between many pages | 01 Liquid highlight + 05 Command palette | The active item follows the final destination, even when a search opens a different page. |
| Compare time ranges in detail | 03 Expand in place + 04 Liquid time filter | Change the period in a detail view, then return. The grid and the detail view should show the same period. |
| Browse a compact overview | 02 Pointer light + 06 Glass dock | The card stays readable, touch users can identify each destination, and the dock leaves the last row visible. |

## Copy a prompt

Start with an offline prototype or choose one interaction for an existing project. The numbers match the [implementation guide](liquid-dashboard-interactions/references/interaction-guide.md). Give the assistant access only to the relevant project files.

[Prototype](#offline-prototype) · [01 Navigation](#liquid-highlight) · [02 Cards](#card-spotlight) · [03 Details](#expand-in-place)

[04 Filters](#time-range-filter) · [05 Search](#command-palette) · [06 Dock](#glass-dock)

### Offline prototype

Try this in a new chat. It needs no project files.

```text
Build a self-contained dashboard prototype in one HTML file. Use
liquid-dashboard-interactions if available. Label all fictional sales
figures as sample data. Keep it offline, with no server, external
fonts, libraries, or network requests.

Show four cards in a grid. Let me expand a card in place and switch
to a different card from a thumbnail strip. Add a period selector that
updates the figures and the chart together. Keep the selected period
when I press Escape to return to the grid.

Make every control usable with a keyboard. On narrow screens, keep
the chart readable and let the thumbnail strip scroll. Respect reduced
motion. Return the HTML file or its full contents. Include a short
walkthrough and say which checks you actually ran.
```

### Liquid highlight

Keep the current sidebar and change only its active indicator.

```text
Add a single sliding highlight to my existing sidebar. If you cannot
see the navigation component and its route state, ask me for them
before making changes.

Keep the current labels, colors, spacing, permissions, and routes.
Stretch the highlight toward the selected item, glide into place, and
settle without moving the text. If I change direction mid-animation,
continue from its current position. Track the route that actually
opens. Keep keyboard focus distinct from the active page.

Check a rapid first-to-last-to-middle sequence, a blocked route, and
a sidebar resize. With reduced motion enabled, snap to the active item.
Show the smallest patch that fits the project and list unverified cases.
```

### Card spotlight

Use on cards that respond to a click or tap.

```text
Add a subtle pointer-following glow to my interactive dashboard cards.
If the card component is missing, ask me to share it. Preserve the
existing layout, text contrast, click targets, and chart controls.

Light the nearest edge and tilt the card toward the pointer. Limit
the combined tilt to four degrees, including at the corners. Keep the
hit area fixed. Reset the effect when the pointer leaves, the window
loses focus, or a detail view opens.

Disable tilt on touch devices, during chart interactions, and when
reduced motion is enabled. Keep a visible keyboard focus indicator.
Return the component changes and explain how to check that moving
between two cards leaves no stray glow or blocked links.
```

### Expand in place

Keep the grid context while a user compares two modules.

```text
Update my dashboard so a card expands from its place in the grid.
Ask for the grid and card components if they are missing. Reuse the
current data and chart components. Preserve the controls inside each
card by giving expansion its own accessible button.

When card A opens, move the other cards into a thumbnail strip.
Selecting card B should bring B into the main view and return A to the
strip. Resize the live chart to fit. Preserve filters, scroll position,
and the original grid order.

When I press Escape, return B to its own position and restore focus
to its expand button. Provide an immediate layout change for reduced
motion. Return a focused patch and steps to verify the A-to-B sequence
on a narrow screen and with a keyboard.
```

### Time range filter

Use when a time range controls both numbers and charts.

```text
Update my dashboard's time filter. Ask for the existing filter, data
request, and chart code if you need them. Keep all current time ranges,
time zones, units, currency precision, and permission checks.

Make the selected range a pill that opens into individual options
and closes around the new choice. Support keyboard selection and
Escape. Keep focus visible and provide a reduced-motion version.

Show which range is loading. Update the totals and the chart
from the same data. Only the latest selection can update the view. On failure,
keep the last valid values and their correct label, then offer a retry.

Return the changes and a focused check for two requests that finish
in reverse order. Explain how the result distinguishes zero, no data,
and a pending request.
```

### Command palette

Add keyboard navigation using the destinations the user may access.

```text
Build a command palette from the navigation already in my project.
If you cannot inspect the menu, router, and access rules, ask me for
them first. Limit results to destinations the current user can open.
Keep the existing authorization checks on navigation.

Open the palette from Search, Ctrl+K, or Command+K when the shortcut
is available. Focus the search field, filter as I type, and let me
move with the arrow keys. Enter opens the active result. Ignore Enter
during text composition or when the list is empty. Escape cancels and
returns focus to the trigger.

Return a scoped patch. Show how to check an empty query, no matches,
a restricted destination, and a failed navigation. Keep destructive
actions out of the palette.
```

### Glass dock

Offer a bottom navigation layout without duplicating the menu.

```text
Add an optional bottom dock to my existing dashboard navigation.
Ask me for the current navigation and layout files if needed. Reuse
the sidebar's menu, routes, permissions, and active-page state.
Keep only the visible layout in the keyboard tab order.

Use a translucent surface with a solid fallback. Magnify nearby icons
as the pointer moves, keeping hit areas fixed. Show names on hover
and focus, and provide visible labels on touch screens. Use one dot
to mark the current page. Disable magnification for reduced motion.

Reserve space for the dock and the device's bottom safe area. Return
the changes and checks for switching layouts, tabbing through the dock,
and reaching the last row without covering any content.
```

## Try a narrow change

> Apply interaction 01 to the current sidebar. Keep the routes, permissions, type size, and colors. If the user changes direction mid-animation, continue from the current position. With reduced motion enabled, show the final selection immediately.

## Explore the offline example

[Download the collection](https://github.com/Cata-Lnitc/ai-skills/archive/refs/heads/main.zip) and open `liquid-dashboard-interactions/assets/dashboard.html` from this category. The example is self-contained and uses fictional business data. The search palette responds to Ctrl+K or ⌘K. Esc closes the active layer.

The interaction guide also covers request conflicts, denied access, loading states, and failure recovery. Those checks need the target application's own data and permissions.

[Back to the collection](../README.md)
