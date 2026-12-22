# Image Editing

## Seamless Text Edit

Change a button label, correct a dimension, or replace a short heading without rebuilding the layout. The editor works locally in a browser and saves a PNG at the original pixel dimensions.

[Jump to the prompts](#copy-a-prompt) · [Skill instructions](seamless-text-edit/SKILL.md) · [Editor source](seamless-text-edit/assets/editor.html) · [Local scripting guide](seamless-text-edit/references/local-tools.md)

### Edit an image without an assistant

1. [Download the collection](https://github.com/Cata-Lnitc/ai-skills/archive/refs/heads/main.zip) and extract it.
2. Open `image-editing/seamless-text-edit/assets/editor.html`. The GitHub file view displays the source code.
3. Choose or paste an image. Drag around one line and type the new text. Check the preview, choose **Apply**, then **Download**.

Use **Pan** or right-drag to move the picture. Scroll to zoom. The selection identifies the line, so a loose selection does not set the font size. Text is rendered using available system fonts. Matching is approximate, especially on photographs and patterned backgrounds.

### Use it with an assistant

Copy the entire `seamless-text-edit` folder into a compatible skill directory. Keep the assets, scripts, and references together. In Codex, place it under `$CODEX_HOME/skills` or `~/.codex/skills`, then start a new session. Other assistants can read the Markdown instructions and use the editor separately. Script support depends on the host.

> Use $seamless-text-edit to change “In transit” to “Delivered” in the first row only. Keep the date, icon, and border unchanged.

The editor requires no account or backend. Optional OCR, pixel comparisons, and Windows font fitting have separate dependencies. The editor processes the image in the browser. Sharing an image in an assistant chat is a separate action.

## Copy a prompt

Choose a task below. Start with the offline editor to keep an image on your device. For an assisted edit, share only material you are comfortable providing to that assistant.

[Offline editor](#use-the-offline-editor) · [Single line](#replace-one-line) · [Marked reference](#follow-a-marked-reference) · [Measurements](#correct-a-measurement)

[Longer text](#fit-a-longer-label) · [Typography](#review-typography) · [Pixel check](#verify-changed-pixels)

### Use the offline editor

Use this when the image should stay on your device.

```text
Walk me through changing a single line of text locally with Seamless
Text Edit. Keep the image on my computer. Do not ask me to upload it.

If you have the seamless-text-edit skill, give me a link to its bundled
assets/editor.html file. Otherwise, help me download the ZIP from
https://github.com/Cata-Lnitc/ai-skills, extract it, and open
image-editing/seamless-text-edit/assets/editor.html in my browser.

Give me a short sequence for selecting the entire line, checking the
highlighted text, previewing the replacement, and exporting a separate
PNG. Include how to pan, zoom, cancel a preview, and undo a change.
Explain how I can spot leftover letters or a shifted baseline before
I save.
```

### Replace one line

For a finished image when the target and replacement are known.

```text
Use seamless-text-edit if available. Replace the one line I identified
in the supplied image with the exact text I provided. If the image,
target, or replacement is missing, ask for only what you need and wait.
If the text appears more than once, confirm the location first.

Match the surrounding type size, weight, color, baseline, and alignment.
Keep punctuation, capitalization, units, and spacing as supplied.
Preserve the original dimensions, neighboring labels, and borders.
If the new text cannot fit, ask before shortening it or changing layout.

Use an authorized editing tool and keep the original intact. Return a
separate PNG if you can edit the image. Otherwise, give me precise
steps for the offline editor. Flag any approximate font match or
visible artifacts.
```

### Follow a marked reference

Supply a clean original and a second copy that shows the target.

```text
I have an original image and a marked copy. Use the mark to locate
the target on the clean original. Ask for any missing image or the
exact replacement text before editing. If the mark covers more than
one line, ask which line I mean.

Match the location using nearby labels and borders, especially if the
reference has been cropped or resized. Change just the selected line
on the clean original. Leave every other occurrence of the same text
alone. Keep the subtitle, icons, and border intact.

Return a clean PNG at the original dimensions, without annotations.
If you cannot map the mark reliably or cannot edit the image, explain
what is missing and leave both files untouched.
```

### Correct a measurement

A concrete example for a product mockup. Use it only when the label and value match your intended correction.

```text
In my product mockup, replace "Width 120.0 cm" with "Width 125.0 cm"
on the width label only. If I have not supplied the image, ask for it.
If the exact label is missing or appears in several places, pause and
ask me to identify the target. Do not change any other measurement.

Match the original alignment, digit height, weight, and background.
Preserve the space before cm, the single decimal place, and the
dimension line. Inspect the final digits at normal size and zoomed in.

Return a new PNG at the original size and state the exact old and new
strings. If editing is unavailable, give me the local editing steps
and tell me which details I need to verify.
```

### Fit a longer label

Check available space before changing the layout.

```text
Check whether my replacement label will fit on one line in the
supplied image. Ask for the image, the location, or the exact new
wording if any is missing. Keep the original file intact.

Compare the available width with the expected text width at the
surrounding font size. Account for padding, nearby icons, the subtitle,
and the right edge. Distinguish estimates from measured values.

If the text fits, explain how to select enough clear space and keep the
baseline aligned. If it does not fit, suggest two practical options
and explain the tradeoff for each. Preserve my wording in at least
one option. Wait for my choice before changing the image.
```

### Review typography

Use after an edit when the new text looks slightly out of place.

```text
Compare the original and edited images without modifying either one.
Ask for both images and the intended replacement if they are missing.
Identify the edited line and compare it with nearby text of the same
kind. If the location is ambiguous, ask me to point it out.

Check spelling, character height, baseline, alignment, weight, spacing,
color, edge softness, and any remnants of the original lettering.
Inspect adjacent borders and subtitles. Flag any texture or shadow
that makes a clean repair difficult.

Rank the visible differences by how noticeable they are at normal
size. Give one concrete correction per issue. State which details
you could not verify, including the exact typeface if it is unknown.
```

### Verify changed pixels

Use when you need evidence that the rest of the image stayed intact.

```text
Compare the original and edited images locally, without changing them.
Ask for both files, the intended text, and the allowed edit regions if
any are missing. Confirm the regions in upright image pixels using left, top,
right, and bottom coordinates. Exclude the right and bottom edges.

Check dimensions first. If they differ, report the mismatch and stop.
Otherwise, compare decoded RGBA pixels. Report changes inside each
region and outside their union. Check the replacement text separately.

Pass the pixel check only if every intended region changed and no
pixels changed outside the allowed area. If you cannot run a pixel
comparison, mark it as unverified and give me a local way to run it.
Keep visual observations separate from measured results.
```

[Back to the collection](../README.md)
