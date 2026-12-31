"""python3 sheet.py preview <out.png> [scale] [names]   or   python3 sheet.py bake <folder>   (sheets as the atlas wants them)"""
import sys; from people import *
def picture(name, face, anim, k): f, t = CAST[name]; return Image.fromarray(t[f(face, Pose(anim, k))], "RGBA")
def preview(out, scale, names, box=(8, 8, 56, 72)):
    w, h = box[2] - box[0], box[3] - box[1]; im = Image.new("RGBA", (w * 11, h * 5 * len(names)), (112, 160, 76, 255))
    for n, name in enumerate(names):
        for r, f in enumerate(FACES):
            for i, (a, k) in enumerate([("idle", 0), ("idle", 2), *[("walk", k) for k in range(6)]]): im.alpha_composite(picture(name, f, a, k).crop(box), (i * w, (n * 5 + r) * h))
    im = im.crop((0, 0, w * 8, im.height)); im.resize((im.width * scale, im.height * scale), 0).save(out)
if __name__ == "__main__":
    if sys.argv[1] == "preview": preview(sys.argv[2], int(sys.argv[3]) if len(sys.argv) > 3 else 4, sys.argv[4].split(",") if len(sys.argv) > 4 else list(CAST))
