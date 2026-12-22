"""Read-only OCR and pixel comparison. Coordinates are upright, right/bottom exclusive."""
import argparse
import json
import sys

import numpy as np
from PIL import Image, ImageOps


def read(path):
    with Image.open(path) as im:
        if getattr(im, "n_frames", 1) != 1:
            raise ValueError("Single frame images only")
        return np.asarray(ImageOps.exif_transpose(im).convert("RGBA"))


def check_boxes(boxes, w, h):
    for l, t, r, b in boxes:
        if not (0 <= l < r <= w and 0 <= t < b <= h):
            raise ValueError(f"Invalid box {(l,t,r,b)} in {w}x{h}")


def scan(pixels, boxes, find):
    from rapidocr_onnxruntime import RapidOCR
    engine = RapidOCR(intra_op_num_threads=2, inter_op_num_threads=1)
    h, w = pixels.shape[:2]
    for l, t, r, b in boxes or [(0, 0, w, h)]:
        roi = pixels[t:b, l:r]
        # Only for OCR input, flatten transparent pixels onto white.
        alpha = roi[:, :, 3:].astype(np.float32) / 255
        bgr = (roi[:, :, 2::-1] * alpha + 255 * (1 - alpha)).round().astype(np.uint8)
        lines, _ = engine(bgr)
        for quad, word, confidence in lines or []:
            if find and find not in word:
                continue
            corners = np.asarray(quad) + [l, t]
            box = [*np.floor(corners.min(0)), *np.ceil(corners.max(0))]
            yield dict(text=word, score=round(float(confidence), 3),
                       box=[int(x) for x in box], quad=corners.tolist())


def compare(a, b, boxes):
    if a.shape != b.shape:
        return dict(same_size=False, candidate_size=list(b.shape[1::-1]), ok=False)
    changed = np.any(a != b, axis=2)
    counts = [int(changed[t:y, l:r].sum()) for l, t, r, y in boxes]
    for l, t, r, y in boxes:
        changed[t:y, l:r] = False
    outside = int(changed.sum())
    return dict(same_size=True, changed_per_box=counts, outside_pixels=outside,
                ok=outside == 0 and all(counts))


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("image")
    p.add_argument("--box", type=int, nargs=4, action="append", default=[])
    p.add_argument("--find", help="Only print OCR lines containing this literal text")
    p.add_argument("--compare", help="Check decoded RGBA pixels of a candidate against the source")
    args = p.parse_args()
    a = read(args.image)
    h, w = a.shape[:2]
    check_boxes(args.box, w, h)
    result = dict(size=[w, h])
    if args.compare:
        if not args.box or args.find:
            p.error("Comparison needs at least one --box and no --find")
        result.update(compare(a, read(args.compare), args.box))
    else:
        result["lines"] = list(scan(a, args.box, args.find))
    print(json.dumps(result, ensure_ascii=False))
    return 0 if result.get("ok", True) else 2


if __name__ == "__main__":
    sys.exit(main())
