# Dashboard Interactions

[Skill instructions](liquid-dashboard-interactions/SKILL.md) · [Design prompts](liquid-dashboard-interactions/references/video-prompts.md) · [Implementation guide](liquid-dashboard-interactions/references/interaction-guide.md) · [Demo source](liquid-dashboard-interactions/assets/dashboard.html)

Use one interaction to explain where the user is, what changed, or how to return. For a larger dashboard, pair effects that support the same task.

| Task | Suggested combination | What to check |
| --- | --- | --- |
| Move between many pages | 01 Liquid highlight + 05 Command palette | The active item follows the final destination, even when a search opens a different page. |
| Compare time ranges in detail | 03 Expand in place + 04 Liquid time filter | Change the period in a detail view, then return. The grid and the detail view should show the same period. |
| Browse a compact overview | 02 Pointer light + 06 Glass dock | The card stays readable, touch users can identify each destination, and the dock leaves the last row visible. |

## Try a narrow change

> Apply interaction 01 to the current sidebar. Keep the routes, permissions, type size, and colors. If the user changes direction mid-animation, continue from the current position. With reduced motion enabled, show the final selection immediately.

## Explore the offline example

[Download the collection](https://github.com/Cata-Lnitc/codex-skills/archive/refs/heads/main.zip) and open `liquid-dashboard-interactions/assets/dashboard.html` from this category. The example is self-contained and uses fictional business data. The search palette responds to Ctrl+K or ⌘K. Esc closes the active layer.

The interaction guide also covers request conflicts, denied access, loading states, and failure recovery. Those checks need the target application's own data and permissions.

[Back to the collection](../README.md)
