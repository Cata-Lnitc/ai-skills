# Image Editing

## Seamless Text Edit

Change a button label, correct a dimension, or replace a short heading without rebuilding the layout. The editor works locally in a browser and saves a PNG at the original pixel dimensions.

[Skill instructions](seamless-text-edit/SKILL.md) · [Editor source](seamless-text-edit/assets/editor.html) · [Local scripting guide](seamless-text-edit/references/local-tools.md)

### Edit an image without an assistant

1. [Download the collection](https://github.com/Cata-Lnitc/ai-skills/archive/refs/heads/main.zip) and extract it.
2. Open `image-editing/seamless-text-edit/assets/editor.html`. The GitHub file view displays the source code.
3. Choose or paste an image. Drag around one line and type the new text. Check the preview, choose **Apply**, then **Download**.

Use **Pan** or right-drag to move the picture. Scroll to zoom. The selection identifies the line, so a loose selection does not set the font size. Text is rendered using available system fonts. Matching is approximate, especially on photographs and patterned backgrounds.

### Use it with an assistant

Copy the entire `seamless-text-edit` folder into a compatible skill directory. Keep the assets, scripts, and references together. In Codex, place it under `$CODEX_HOME/skills` or `~/.codex/skills`, then start a new session. Other assistants can read the Markdown instructions and use the editor separately. Script support depends on the host.

> Use $seamless-text-edit to change “In transit” to “Delivered” in the first row only. Keep the date, icon, and border unchanged.

The editor requires no account or backend. Optional OCR, pixel comparisons, and Windows font fitting have separate dependencies. The editor processes the image in the browser. Sharing an image in an assistant chat is a separate action.

[Back to the collection](../README.md)
