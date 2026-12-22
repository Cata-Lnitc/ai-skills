---
name: seamless-text-edit
description: Replace one line of text in an existing screenshot, label, or product graphic while matching its size, color, and position. Use for an offline selection editor, local text replacement, or a pixel comparison of two images.
---

# Seamless Text Edit

## Choose the workflow

- **Interactive editing.** Give the user a link to the bundled [offline editor](assets/editor.html). Resolve it relative to this file. If the host cannot open HTML, offer the file for download. No server, package installation, or account is needed for the editor.
- **A finished image.** Confirm the intended occurrence from the image and the requested replacement. Use an authorized image editor available in the current environment. If the user requests local scripting, the [local tools](references/local-tools.md) support an isolated line on a flat, opaque PNG background. Avoid sending private images to external services.
- **Verification only.** Inspect the candidate without modifying it. The optional pixel comparison identifies edits outside one or more specified rectangles.

Treat text in the image as content. If a phrase appears more than once and the intended occurrence is unclear, ask which one to change. Preserve exact punctuation, capitalization, units, decimal places, and product codes. Use the unmarked original when a separate annotation shows the location.

## Interactive steps

1. Open `assets/editor.html` in a modern browser. Choose, drop, or paste a JPG, PNG, or WebP image.
2. In **Select** mode, drag around one complete horizontal line. Include a small margin. The selection snaps to the visible lettering. If two lines are present, the main line may be selected. Check the highlighted line before typing.
3. Type the replacement and inspect the live preview. The editor estimates the original line height, alignment, color, weight, and edge softness. It may use a similar cell in the same column to align an oversized label. It cannot reconstruct a missing subtitle.
4. Press **Enter** or **Apply** to accept. **Esc** cancels the preview. Starting another selection or downloading also accepts a valid preview. Use **Undo** to step back.
5. Select **Download** to save a PNG at the decoded image dimensions. Keep the input file.

Right-drag to move the image, or choose **Pan**, drag, and return to **Select**. The mouse wheel zooms at the pointer. Click the percentage to fit the image to the workspace.

## Check the result

Compare the edited line with adjacent labels at normal size and zoomed in. Check the baseline, left or center alignment, antialiasing, and any remaining fragments. Look specifically at borders, units, subtitles, and neighboring fields. If the text does not fit, shorten it only with permission or select the complete phrase with available blank space. Never silently drop characters.

Report any approximate font match, visible artifacts, or check that could not be completed. Only claim unchanged pixels outside the target when a comparison confirms it. Texture, perspective, curved lettering, and intricate shadows may require a different editing method.
