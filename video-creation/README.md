# Video Creation

## Chinese Ink-Wash Motion Comics

Turn a poem, a scene, or a few lines of dialogue into a timed storyboard. Follow a single visual motif from shot to shot, keep characters recognizable, and write prompts that connect the last frame of one shot to the first frame of the next.

[Copy a prompt](#copy-a-prompt) · [Download the skill](https://github.com/Cata-Lnitc/ai-skills/raw/refs/heads/main/video-creation/国风水墨漫剧工作流.skill) · [Read the instructions](guofeng-ink-manju-workflow/SKILL.md) · [Browse the collection](../README.md)

### Set up the skill

1. Review the [skill folder](guofeng-ink-manju-workflow) and its references before installing. The instructions and display name are in Chinese. You can request output in either Chinese or English.
2. Download the package and open it as a ZIP archive, or extract the folder from the [collection](https://github.com/Cata-Lnitc/ai-skills/archive/refs/heads/main.zip). Put the complete `guofeng-ink-manju-workflow` folder under `~/.agents/skills/` for Codex. Keep `SKILL.md`, `agents/`, and `references/` together. Check for an existing copy first.
3. Select `$guofeng-ink-manju-workflow` in Codex. If it does not appear, start a new session or restart Codex. Other assistants can use the Markdown files as a production guide.

### Choose where to stop

| Goal | What you get |
| --- | --- |
| Planning | A script, shot list, character guide, or prompt set. No media generation. |
| Standard production | Review character sheets, a contact sheet, shot count, and estimated costs before video generation. |
| End-to-end production | Continue through editing and quality checks within the permissions and tools available. |
| Revision or review | Trace a change through the affected shots, or inspect a cut without modifying it. |

The package contains instructions and references. It does not include a renderer, an audio service, or a video editor. If a tool is unavailable, the assistant should identify unfinished work and deliver the materials needed to continue. External transfers and paid work require authorization.

[Storyboards](guofeng-ink-manju-workflow/references/storyboard-templates.md) · [Art direction](guofeng-ink-manju-workflow/references/style-bible.md) · [Prompt guide](guofeng-ink-manju-workflow/references/prompt-enhancement.md) · [Quality checks](guofeng-ink-manju-workflow/references/qa-checklist.md)

## Copy a prompt

The first five examples include original material so you can try them immediately. The last two work with your own footage or reference frames.

[Poem](#storyboard-a-poem) · [Duel](#stage-a-duel) · [Character](#design-a-character) · [Shot prompts](#connect-two-shots) · [Production](#prepare-a-first-cut) · [Revision](#repair-a-continuity-break) · [Review](#review-a-finished-cut)

### Storyboard a poem

```text
Use $guofeng-ink-manju-workflow to storyboard this original verse.

The last ferry slips out of sight.
A lantern stays behind on the water.
One drop falls from the eaves.
The harbor breaks into stars.

Keep every line and punctuation mark intact. Plan a 20-second vertical
film at 24 fps. Give each line a visual action, a camera position, and
a lighting cue. Use the lantern reflection to connect the shots.

Return a timed storyboard in English. Account for all 480 frames,
including the opening and final hold. Do not generate media.
```

### Stage a duel

```text
Use $guofeng-ink-manju-workflow to write a 30-second ink-wash duel
between two fictional calligraphers on opposite banks of a river.

Reed says, “I draw a bridge across the mist.”
Stone replies, “I leave a gap for the river.”
Reed says, “Then I will write the sky.”
Stone replies, “Leave one cloud unwritten.”

Keep the dialogue exact. Let the brushstrokes change the landscape
without forming readable letters. Give each speaker a distinct
silhouette and screen direction. Build two rounds and a quiet ending.

Return the script and a 16-column shot list. Check the running time,
speaker order, and direction of movement. Stop before generating images.
```

### Design a character

```text
Use $guofeng-ink-manju-workflow to create a written character guide
for an original ferryman who navigates by listening to the rain.
He wears a faded indigo coat and carries a chipped brass bell on his
left hip. He never takes the bell off.

Write one fixed Chinese character description of 50 to 80 characters.
Repeat it verbatim in prompts for front, side, and back views, plus
three expressions. Give the art direction in English with hex colors.

Check that the bell stays on his anatomical left in every view.
List the details that must stay fixed. Return text only.
```

### Connect two shots

```text
Use $guofeng-ink-manju-workflow to connect two overhead shots.
A drop hits a still pond. The expanding ripple becomes a moon reflected
in rainwater inside an empty boat.

Write two standalone still prompts, two four-second motion prompts,
and one optional transition prompt in English. Label them P-01, P-02,
V-01, V-02, and T-01-02. Specify the circle's position and diameter
at the cut, the direction of light, and the final state of each shot.

Keep the lower 15 percent clear for captions. Show how the edit stays
eight seconds long with or without the transition. Generate no media.
```

### Prepare a first cut

```text
Use $guofeng-ink-manju-workflow for a 15-second widescreen motion
comic at 24 fps. A paper boat drifts out of a shaded alley, catches
the first light of dawn, and unfolds into a blank sheet on the river.
Use this exact narration, “By sunrise, the letter had found its way.”

Start with a timed script, an art guide, and keyframes for review.
Use available tools only within my existing permissions. Ask before
any charge or external transfer. If images are unavailable, supply
the finished keyframe prompts and mark the images as pending.

Show the shot count, preview, and estimated cost before rendering video.
After approval, assemble the cut if possible and verify its 360 frames.
Report only files actually produced and checks actually performed.
```

### Repair a continuity break

```text
Use $guofeng-ink-manju-workflow to compare my approved character sheet
with the two shots on either side of a cut. If any of those references
are missing, ask for just the missing items before diagnosing the cut.

Check face shape, sleeve trim, prop placement, eyeline, motion direction,
and light. Separate observed differences from uncertain ones. Identify
the smallest change that will fix the cut.

Return revised prompts for the affected shots and a short checklist
for both adjoining frames. Preserve the original timing and approved
shots. Do not regenerate or overwrite anything.
```

### Review a finished cut

```text
Use $guofeng-ink-manju-workflow to review my exported short against
the original script. Ask for the video and script if they are missing.
Keep both files unchanged.

Check shot continuity, subtitle wording, audio sync, the final five
seconds, and any unintended black or frozen frames. Measure frame rate,
duration, resolution, loudness, and true peak where tools allow.

Give me a timestamped report in English. Label each item passed, failed,
unchecked, or not applicable. Cite the observation or measurement behind
each result. Rank fixes by impact and flag anything you could not verify.
```
