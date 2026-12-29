# AI Skills Collection

Write a specification, design dashboard interactions, edit text in a screenshot, or take a film from reference study to final cut. Each skill works independently. The dashboard demo and image editor run locally in your browser. Pick a task below to copy an English prompt directly into your assistant.

| Skill | Use it when you need to | Start here |
| --- | --- | --- |
| [Requirements Engineering](requirements-engineering/README.md) | Turn notes into a product specification, a coding prompt, a task plan, or a one-page brief | [Copy a prompt](requirements-engineering/README.md#copy-a-prompt) · [Read the skill](requirements-engineering/ai-requirements-engineering/SKILL.md) · [Download the skill package](https://github.com/Cata-Lnitc/ai-skills/raw/refs/heads/main/requirements-engineering/智能需求工程.skill) |
| [Liquid Highlight and Dashboard Interactions](ui-interactions/README.md) | Add motion to navigation, charts, filters, and keyboard search without changing business rules | [Copy a prompt](ui-interactions/README.md#copy-a-prompt) · [Read the skill](ui-interactions/liquid-dashboard-interactions/SKILL.md) · [View the demo source](ui-interactions/liquid-dashboard-interactions/assets/dashboard.html) |
| [Seamless Text Edit](image-editing/README.md) | Replace one line in a screenshot or label and keep the surrounding layout | [Copy a prompt](image-editing/README.md#copy-a-prompt) · [Read the skill](image-editing/seamless-text-edit/SKILL.md) · [View the offline editor source](image-editing/seamless-text-edit/assets/editor.html) |
| [Universal Film Production Kit](video-creation/README.md) | Plan a scene, animate a story, turn a poem into a film, or review a cut | [Copy a prompt](video-creation/README.md#copy-a-prompt) · [Read the skill](video-creation/universal-film-production/SKILL.md) · [Download the skill package](https://github.com/Cata-Lnitc/ai-skills/raw/refs/heads/main/video-creation/通用影视制作技能包.skill) |

## Requirements Engineering

Start with a conversation, meeting notes, or a change request. The skill preserves exact names and numbers, separates decisions from assumptions, and flags unresolved questions. Choose the output that fits your next step.

| Mode | Output | Best for |
| --- | --- | --- |
| A | Full specification | Aligning scope, roles, data, workflows, and acceptance criteria |
| B | Coding prompt | Giving a coding assistant an implementation plan with clear boundaries |
| C | Task breakdown | Sequencing work by dependencies, inputs, outputs, and completion criteria |
| D | Quick brief | Reviewing the goal, constraints, and open questions before committing to a design |

> Turn these notes into a quick brief. Sales staff can see only their own quotes. Managers can see all quotes in their region. Flag any missing approval rules and include one access-denied example.

**Use it across platforms.** The instructions are plain Markdown. You can prepare prompts for Codex, Claude Code, Cursor, Trae, and other assistants. Use the package only if your tool accepts this format. Otherwise, load the skill folder or paste the instructions into a conversation. See the [cross-platform guide](requirements-engineering/README.md) for the three options.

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

[Design prompts](ui-interactions/liquid-dashboard-interactions/references/video-prompts.md) · [Implementation and acceptance checks](ui-interactions/liquid-dashboard-interactions/references/interaction-guide.md)

**Try the demo offline.** [Download the collection](https://github.com/Cata-Lnitc/ai-skills/archive/refs/heads/main.zip), extract it, and open `dashboard.html` in a browser. It uses simulated sales data and needs no server. Select a channel, expand a chart, switch cards using the thumbnail strip, and press Esc to return. Use the controls in the upper right to change the period, search, or switch navigation layouts.

## Seamless Text Edit

Update a label, product code, or measurement in an image. [Download the collection](https://github.com/Cata-Lnitc/ai-skills/archive/refs/heads/main.zip), extract it, and open `image-editing/seamless-text-edit/assets/editor.html` in your browser. Drag around one line, type the new text, check the preview, and download a PNG. The editor processes images locally.

[Editing guide](image-editing/README.md) · [Optional scripts and pixel checks](image-editing/seamless-text-edit/references/local-tools.md)

## Video Creation

The [Universal Film Production Kit](video-creation/README.md) covers live-action drama, documentaries, action scenes, animation, poetry films, and Chinese ink-wash motion comics. Start with a reference clip, a line of dialogue, or an existing edit. Trace a cut back to the action, sound, or change in perspective that makes it work.

[Choose from 10 prompts](video-creation/README.md#copy-a-prompt) or [try a 15-second storyboard](video-creation/README.md#try-a-15-second-scene). The kit includes three original SEKO examples and a guide to working with Jimeng.

**[Build a poetry film](video-creation/README.md#build-a-poetry-film)** · Follow a [22-second edit](video-creation/universal-film-production/references/poetry-dengshanwu.md) from the first spoken line to the final frame. Start with the [film prompt](video-creation/README.md#make-a-poetry-film) or use the [caption and cover templates](video-creation/README.md#caption-and-cover-templates) in your own edit.

## Use a skill folder

1. Download and extract the collection. Find `ai-requirements-engineering`, `liquid-dashboard-interactions`, `seamless-text-edit`, or `universal-film-production`.
2. Copy the selected folder, including its `SKILL.md` and any supporting files, into the skill location used by your assistant. Keep the folder name intact. Check for local changes before replacing an existing copy.
3. Start a new session and select the skill. In Codex, the explicit calls are `$ai-requirements-engineering`, `$liquid-dashboard-interactions`, `$seamless-text-edit`, and `$universal-film-production`. Other tools may use a different invocation method.

For a single request, open the relevant instructions and provide only the context the task needs. The [original requirements engineering repository](https://github.com/Cata-Lnitc/ai-requirements-engineering) remains available separately.

## Adding a skill

Include a **Copy a prompt** section in the category README and link to it from the table above. Write a standalone English prompt for each common task. Put each prompt in its own fenced text block so readers can copy it without editing placeholders. Specify the input, the expected result, and a practical way to check it. Ask for missing essentials and flag anything the assistant cannot verify. Check the links and rendered prompts before publishing.
