# AI Skills Collection

Turn a rough request into a clear specification, then design the interactions that make it usable. Each skill works on its own. The collection includes Chinese instructions, English usage guides, and a local dashboard demo.

| Skill | Use it when you need to | Start here |
| --- | --- | --- |
| [Requirements Engineering](需求工程/README.md) | Turn notes into a product specification, a coding prompt, a task plan, or a one-page brief | [Read the skill](需求工程/ai-requirements-engineering/SKILL.md) · [Download the skill package](https://github.com/Cata-Lnitc/codex-skills/raw/refs/heads/main/需求工程/智能需求工程.skill) |
| [Liquid Highlight and Dashboard Interactions](页面交互/README.md) | Add motion to navigation, charts, filters, and keyboard search without changing business rules | [Read the skill](页面交互/liquid-dashboard-interactions/SKILL.md) · [View the demo source](页面交互/liquid-dashboard-interactions/assets/dashboard.html) |

## Requirements Engineering

Start with a conversation, meeting notes, or a change request. The skill preserves exact names and numbers, separates decisions from assumptions, and flags unresolved questions. Choose the output that fits your next step.

| Mode | Output | Best for |
| --- | --- | --- |
| A | Full specification | Aligning scope, roles, data, workflows, and acceptance criteria |
| B | Coding prompt | Giving a coding assistant an implementation plan with clear boundaries |
| C | Task breakdown | Sequencing work by dependencies, inputs, outputs, and completion criteria |
| D | Quick brief | Reviewing the goal, constraints, and open questions before committing to a design |

> Turn these notes into a quick brief. Sales staff can see only their own quotes. Managers can see all quotes in their region. Flag any missing approval rules and include one access-denied example.

**Use it across platforms.** The instructions are plain Markdown. You can prepare prompts for Codex, Claude Code, Cursor, Trae, and other assistants. Use the package only if your tool accepts this format. Otherwise, load the skill folder or paste the instructions into a conversation. See the [cross-platform guide](需求工程/README.md) for the three options.

## Liquid Highlight and Dashboard Interactions

Choose the interaction that explains a change of state. Keep the existing routes, permissions, and data definitions.

| ID | Interaction | What the user sees |
| --- | --- | --- |
| 01 | Liquid highlight | A glass pill stretches toward the selected menu item, glides into place, and settles. |
| 02 | Pointer light | A soft glow follows the pointer. The nearest edge lights up and the card tilts by up to 4°. |
| 03 | Expand in place | A card expands into a detail view. The remaining cards form a thumbnail strip for switching views. |
| 04 | Liquid time filter | One pill splits into time ranges. Selecting a range updates the figures and chart together. |
| 05 | Command palette | Search, Ctrl+K, or ⌘K opens a filtered list. Use the arrow keys and Enter to navigate. |
| 06 | Glass dock | Navigation moves to the bottom. Nearby icons grow while a dot marks the current page. |

[Design prompts](页面交互/liquid-dashboard-interactions/references/video-prompts.md) · [Implementation and acceptance checks](页面交互/liquid-dashboard-interactions/references/interaction-guide.md)

**Try the demo offline.** [Download the collection](https://github.com/Cata-Lnitc/codex-skills/archive/refs/heads/main.zip), extract it, and open `dashboard.html` in a browser. It uses simulated sales data and needs no server. Select a channel, expand a chart, switch cards using the thumbnail strip, and press Esc to return. Use the controls in the upper right to change the period, search, or switch navigation layouts.

## Use a skill folder

1. Download and extract the collection. Find `ai-requirements-engineering` or `liquid-dashboard-interactions`.
2. Copy the selected folder, including its `SKILL.md` and any supporting files, into the skill location used by your assistant. Keep the folder name intact. Check for local changes before replacing an existing copy.
3. Start a new session and select the skill. In Codex, the explicit calls are `$ai-requirements-engineering` and `$liquid-dashboard-interactions`. Other tools may use a different invocation method.

For a single request, open the relevant instructions and provide only the context the task needs. The [original requirements engineering repository](https://github.com/Cata-Lnitc/ai-requirements-engineering) remains available separately.
