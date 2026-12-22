# Optional local tools

The browser editor works independently. These commands are for users who want a scriptable workflow. Run them from the extracted `seamless-text-edit` directory. Keep the original file and choose a new output filename.

## Coordinates

Use pixels in the upright image. Coordinates are left, top, right, bottom. The right and bottom edges are exclusive. Example coordinates below are illustrative. Check them against the actual image.

## Locate text

The read-only inspection script needs Python 3, NumPy, and Pillow. OCR also needs `rapidocr-onnxruntime`. Comparison works without the OCR package.

```sh
python -X utf8 scripts/inspect_text.py original.png --find "Summer"
python -X utf8 scripts/inspect_text.py original.png --box 20 10 260 72
```

The JSON output includes image size, detected text, recognition scores, bounding boxes, and corner points. The find filter matches literal substrings. Check ambiguous digits and letters visually. OCR may omit spaces or punctuation. Restrict the search area when processing sensitive images.

## Fit a single line on Windows

Use PowerShell 7 on Windows with System.Drawing and installed fonts. The PowerShell command loads the accompanying C# source. Supply the complete old and new lines. Use a standard RGB or RGBA PNG without an orientation tag or embedded ICC profile. The selected area must be opaque and have at least two pixels of uniform background on every edge.

```powershell
$params = @{
  Source = 'original.png'
  Box = 20,10,260,72
  Before = 'Summer'
  After = 'Autumn'
  Align = 'center'
}
& ./scripts/flat.ps1 @params
```

Review the candidate font, weight, pixel size, bounds, similarity, and fit. A high score measures resemblance to the old line. It cannot prove the typeface or spelling. Use `-FontName 'Arial'` to try a particular installed family. The available alignments are `left`, `center`, and `right`.

When local output is requested and the proposal fits, save to a new file.

```powershell
& ./scripts/flat.ps1 @params -SaveAs 'candidate.png'
```

The writer rejects a similarity below 0.74, insufficient space, and existing output paths. If the source is textured or compressed, inspect the browser preview instead. For multiple changes, use distinct intermediate filenames and compare the last image with the original.

## Check all edits

```sh
python -X utf8 scripts/inspect_text.py original.png --compare candidate.png --box 20 10 260 72
```

Repeat `--box` for additional regions. A successful comparison requires the same dimensions, a change inside every specified box, and zero changed decoded RGBA pixels outside their union. Exit code 2 indicates a failed comparison or invalid arguments. The comparison cannot establish that the new words are correct. Review them separately.
