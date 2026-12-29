# Video Creation

## Universal Film Production Kit

Break down a reference film, plan an original scene, or review a finished cut. The kit covers live-action shorts, episodic drama, documentary, action choreography, animation, poetry films, and Chinese ink-wash motion comics.

[Copy a prompt](#copy-a-prompt) · [Poetry film](#build-a-poetry-film) · [Templates](#caption-and-cover-templates) · [Download the skill package](https://github.com/Cata-Lnitc/ai-skills/raw/refs/heads/main/video-creation/通用影视制作技能包.skill) · [Read the skill](universal-film-production/SKILL.md) · [Back to the collection](../README.md)

### Install or upgrade

1. Review the [complete folder](universal-film-production) outside your skill directory. The package contains Markdown guides, Codex display metadata, three original text storyboards, and editable ASS and SRT samples. It includes no executables, private recordings, fonts, or account connections.
2. Extract the package as a ZIP archive or take the folder from the [collection](https://github.com/Cata-Lnitc/ai-skills/archive/refs/heads/main.zip). Place the complete `universal-film-production` folder in your Codex skills directory, such as `~/.agents/skills/`. Keep `SKILL.md`, `agents/`, `references/`, and `assets/` together.
3. Select `$universal-film-production` in Codex. If it does not appear, start a new session or restart Codex. The display name and guides are in Chinese. You can request output in English or another language.

**Upgrading from the ink-wash workflow?** This package includes the [original workflow](universal-film-production/references/ink-workflow.md). Replace `$guofeng-ink-manju-workflow` in saved prompts with `$universal-film-production`. Confirm that the new skill appears before retiring your old copy. Preserve any local edits.

### Pick a starting point

| Task | What to look for |
| --- | --- |
| [Study a reference](universal-film-production/references/shot-analysis.md) | Distinguish visible cuts, sound cues, and camera moves from assumptions about production. |
| [Direct a drama](universal-film-production/references/drama.md) | Track what each character wants, knows, and carries into the next scene. |
| [Shoot a documentary](universal-film-production/references/documentary.md) | Build atmosphere with available light, tactile detail, and movement that has a physical cause. |
| [Stage action](universal-film-production/references/action.md) | Map screen direction, contact points, and reactions before cutting for speed. |
| [Animate a performance](universal-film-production/references/animation.md) | Control silhouettes, key poses, eyelines, timing, and secondary motion. |
| [Adapt a poem](universal-film-production/references/poetry-film.md) | Time the edit to a spoken performance and let one physical gesture carry the turn in the poem. |
| [Direct a reading](universal-film-production/references/poetry-voice.md) | Choose a tone, mark breaths, and correct mispronunciations while preserving the verse. |
| [Design titles and covers](universal-film-production/references/poetry-design.md) | Lay out running-script captions, a full-poem end card, and two covers. Revise a seal independently. |
| [Plan an ink-wash short](universal-film-production/references/ink-workflow.md) | Turn verse into a shot list with consistent characters, brushwork, and color. |
| [Prepare a platform handoff](universal-film-production/references/platforms.md) | Match the shot plan to SEKO, Jimeng, or other tools you have authorized. |
| [Review a cut](universal-film-production/references/production.md) | Check continuity, dialogue, sound, frame counts, and the final export. |

### Build a poetry film

In [*Dengshanwu*](universal-film-production/references/poetry-dengshanwu.md), a traveler grips a fold of cloth. When the narrator speaks of letting go, his fingers relax. The case study maps seven shots and eight lines of verse across 20 seconds, then holds the full poem for the final two seconds.

1. [Plan the film](#make-a-poetry-film). Pick a gesture that reveals a change of heart. Reserve the end card before timing the shots.
2. [Direct the reading](#direct-a-reading). Listen for the turn in the poem. Time the captions to the speaker, even when a line spans several shots.
3. [Set the poem in Chinese running script](universal-film-production/references/poetry-design.md). Give each cover its own composition. To [change the seal](#revise-a-seal), edit the inscription separately from the poem.

### Caption and cover templates

The [skill package](https://github.com/Cata-Lnitc/ai-skills/raw/refs/heads/main/video-creation/通用影视制作技能包.skill) includes four editable files. They use a separate sample poem. Replace it with your own text, retime each line to the recording, and check that your font covers every character.

| File | What to change |
| --- | --- |
| [Subtitle cues · SRT](universal-film-production/assets/poem-cues.srt) | Edit the eight lines and their timestamps. Keep the punctuation in this copy. |
| [Styled captions · ASS](universal-film-production/assets/poem-lines.ass) | Replace the title and match each line to its shadow layer. |
| [Wide end card and cover · ASS](universal-film-production/assets/poem-wide.ass) | Set the full poem over your own artwork on a 1920 × 804 grid. |
| [Portrait cover · ASS](universal-film-production/assets/poem-portrait.ass) | Recompose the artwork on a 1024 × 1536 grid. Leave room above the landscape for the verse. |

The ASS files specify Zhi Mang Xing. Use a licensed copy or adjust the spacing for a font you have. Seal layers are off by default. The package contains no saved voices, personal seals, or footage.

### Try a 15-second scene

Each example pairs a [frame plan and a Jimeng test prompt](universal-film-production/references/examples.md) with a plain-text storyboard for SEKO. Download one of the text files and check the parsed shots, subject references, settings, and price before rendering.

- [The Dawn Ferry](universal-film-production/assets/seko-documentary.txt) — three shots built around a wet rope and a swinging lamp.
- [Under the Eaves](universal-film-production/assets/seko-action.txt) — four shots that turn an umbrella and a folding fan into a quiet standoff.
- [The Last Ticket](universal-film-production/assets/seko-animation.txt) — three animated shots in which a tiny detail changes a ticket inspector's mind.

Planning works with text alone. Using a provider requires a compatible tool or browser session, account access, and permission for any file transfer or charge. Installing the kit does not connect your accounts, submit work, or grant credits.

## Copy a prompt

Each prompt works on its own. Choose a production task or try one of the five original scene ideas.

[Reference study](#study-a-reference) · [Documentary](#direct-a-documentary) · [Action](#stage-an-action-scene) · [Animation](#animate-a-decision)

[Short drama](#write-a-short-drama) · [Ink wash](#storyboard-a-poem) · [Cut review](#review-a-cut)

[Poetry film](#make-a-poetry-film) · [Voice direction](#direct-a-reading) · [Seal revision](#revise-a-seal)

### Study a reference

```text
Use $universal-film-production to study my reference video and any
prompt screenshots I supply. Ask for the video if it is missing.
Work locally and treat the screenshots as evidence.

Separate the film from player controls, loops, and end cards. Give me
a timecoded shot list with framing, movement, sound, and the reason
for each cut. Flag uncertain edits hidden by motion or occlusion.

Compare the visible result with the stated prompt. Identify three
techniques I can transfer to a new story and give one original example.
Do not upload the reference or generate media.
```

### Direct a documentary

```text
Use $universal-film-production to plan a 15-second documentary short
about a ferryman tying up a boat before sunrise. A single amber lamp
is the only warm light. Let the sound of wet rope lead into the scene.

Write a three-shot storyboard in English and a separate plain-text
version for SEKO. For each shot, give a still prompt and a motion
prompt that explains what moves first and what settles last.

Check that the lamp, reflections, and boat respond to the same motion.
The edited sequence must total 360 frames at 24 fps. Return text only.
```

### Stage an action scene

```text
Use $universal-film-production to stage a 15-second fictional duel on
an empty theater stage after rain. One adult performer carries a closed
umbrella. The other carries a folding fan. They make contact once.

Map the stage, screen direction, prop hands, and camera side. Write a
four-shot edit and a Jimeng prompt for the hardest shot. Specify how
the water droplets react after contact and where the actors end up.

Keep generation length separate from edit length. Verify all 360 frames
at 24 fps and explain how to repair a reversed angle. Do not submit jobs.
```

### Animate a decision

```text
Use $universal-film-production to design a hand-drawn animation of an
adult ticket inspector who recognizes a familiar mark on a ticket.
Her eyes move first. Her hand stops just before the punch closes.

Create a character sheet in words, a color guide, and a 72-frame
acting study at 24 fps. Specify key poses, holds, hand contact,
and the delayed movement of one loose sleeve.

Give still and motion prompts in English. Check that her hair clip
stays on her anatomical right and the ticket never changes shape.
Stop at the written plan.
```

### Write a short drama

```text
Use $universal-film-production to write a 45-second drama in which
two adult siblings clear out a family shop. One finds a spare key
to a door the other insists was sealed years ago.

Keep the location fixed and use no more than four lines of dialogue.
Give me a beat sheet, a blocking plan, a timed shot list, and a
continuity record for the key and each character's knowledge.

End on a visible choice. Check that nobody reacts to information they
have not yet received. Deliver the script and production plan in English.
```

### Storyboard a poem

```text
Use $universal-film-production and its ink-wash workflow to adapt
these original lines without changing a word.

A white sail crosses the last hill of mist.
The river keeps the shape of its passing.

Plan a 12-second vertical film at 24 fps. Connect the sail to a gap
in the mist through shape and movement. Give a timed storyboard,
standalone still prompts, motion prompts, and an optional transition.

Keep the lower 15 percent clear for captions. Verify the 288-frame
timeline, including the final hold. Do not render images or video.
```

### Review a cut

```text
Use $universal-film-production to review my exported film against
my script and delivery requirements. Ask only for missing essentials.
Leave the source files unchanged and do not upload them.

Check identity, screen direction, prop contact, dialogue, captions,
audio sync, unintended freezes, and the final five seconds. Measure
duration, frame rate, resolution, and audio levels where possible.

Return a timestamped report in English. Mark each item as passed,
failed, unchecked, or not applicable. Give the smallest repair for
each failure and identify the adjacent shots that need another look.
```

### Make a poetry film

```text
Use $universal-film-production to turn my Chinese poem and approved
footage into a 22-second film at 24 fps. Ask for the poem if missing.
Use any notes I supply to direct the performance. Read only the poem.

Find one physical action that changes meaning by the end. Choose a
voice and pace that suit the verse. Time each caption to the final
reading, even when the picture cuts in the middle of a line.

Reserve the last 48 of 528 frames for the full poem. Use Chinese
running script and include the full poem on both wide and portrait
covers. Omit the seal unless I supply an inscription. Keep
narration and ambience on separate tracks.

Use only authorized tools and assets. Get approval before uploads,
charges, or saving a new voice. Verify the exported frame count, all
spoken lines, titles, and both covers. Identify anything still missing.
```

### Direct a reading

```text
Use $universal-film-production to direct a Mandarin reading of the
poem I provide. Ask for the poem if needed. Leave the words intact.

Describe the speaker, the listener, and the moment the speaker changes
their mind. Mark emphasis, breath, tone changes, and tricky readings
in a separate cue sheet. Keep all directions out of the spoken text.

If I supply a recording, listen for omitted words and incorrect tones.
Give precise pickups and timecodes based on the audio you can verify.
If there is no take, mark timings as estimates. Return the clean text
and performance notes only. Do not create or save a voice.
```

### Revise a seal

```text
Use $universal-film-production to change only the seal in my supplied
poetry film and its matching covers. Ask for the exact inscription if
missing. Keep matching words in the poem and project title intact.

Check the end card, both cover layouts, embedded poster, editor cover,
and native export where available. Preserve the original narration,
shot timing, typography, and framing. Work on authorized local assets.

Compare the stills outside the seal and check every end-card frame.
Report which files changed, which tracks stayed identical, and which
outputs you could not inspect. Do not publish or upload anything.
```
