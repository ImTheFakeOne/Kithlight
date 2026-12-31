"""Writes game/art/keeper.json: the Keeper's colour zones, every choice of colour, and the words for the choices.   python3 game/tools/keeper/colours.py
base: eight exact colours for each zone, dark to light, kept for that zone in every sheet of the Keeper, and line: its outline. Both come from game/tools/draw/form.py.
options: the same eight steps in another colour; the outline of a choice is its darkest step, darker still. Change a colour here and run it again."""
import json, os, re
import numpy as np
def ramp(keys, n=8):
    """Hand-picked steps, dark to light, and even ones between them."""
    r = np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in keys.split()], float); t = np.linspace(0, len(r) - 1, n); i = np.minimum(t.astype(int), len(r) - 2); f = (t - i)[:, None]
    return ["#%02x%02x%02x" % tuple(int(v) for v in c) for c in np.round(np.sqrt(r[i] ** 2 * (1 - f) + r[i + 1] ** 2 * f))]
def drawn():
    """What the figures are drawn with: the zones of game/tools/draw/form.py, each its outline and then its eight colours."""
    t = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "../draw/form.py")).read(); return {z: ["#" + c for c in re.findall(r'"([0-9a-f]{6})"', r)] for z, r in re.findall(r'^zone\("(\w+)", (.*?)\)', t, re.M)}
ZONES = ["skin", "hair", "beard", "eyes", "main", "trim", "leather", "metal"]; DRAWN = drawn(); BASE = {z: DRAWN[z][1:] for z in ZONES}; LINE = {z: DRAWN[z][0] for z in ZONES}
SKIN = dict(porcelain="6e3f45 b07568 dda68c f6d0b4 fff0dd", fair="5a2c32 96564a c98a68 ebba92 fbe0bd", rosy="5c2733 9c5049 cf8068 eeac8d fcd6bb", sand="54302c 8c5a40 bd8a5e deb684 f5dcae", honey="4c2a24 85502f b57c43 d8a662 f2d08f", olive="3d2c24 6d5136 9a7a4e c1a26c e2cb98",
            tan="46232a 774034 a66a47 cd9565 eabf8c", bronze="3c1f22 6a3a2b 96603a bd8851 deb07a", brown="331a20 5a2f29 824c37 a86f4b cb9870", umber="2a171c 4a2824 6b3f30 8e5b42 b48264", deep="1f1219 3a2022 55322b 75493a 9c6d55", dusk="170f18 2c1b22 43292b 5f3e3a 855e54")
HAIR = dict(chestnut="24141a 4b2b29 724631 9d6b42 cf9f66", umber="170f15 2e1c1d 482e29 66463a 8f6a54", ink="0c0d16 171925 262a3a 414759 727b8c", straw="4a3022 7d5a30 b18a44 d9b667 f5e0a0", honey="3c2119 6e4122 a16a2f cb9548 efc87a", copper="33121a 64241f 9b4527 cb7239 f0ac69", auburn="250d17 4a1a1f 742f29 a04d38 cf835d",
            ash="221f29 413d47 666068 918a8d bfb8b3", silver="33363f 5c616a 8b9198 b9bfc1 e6eae6", snow="5b5a62 8d8b8e bdb9b4 dfdbd0 faf6e8", sea="0c2229 184248 2d696a 55998e 96ccb4", violet="1c1430 372659 5b4283 8867ad bb9cd2", rose="3b1428 6b2844 9d4663 c9738a eeadb6", moss="161f18 2c3b26 495a35 70834e a6b57c")
EYES = dict(sea="10202a 1f4552 3b7f8c 7fc4c4 d3f3ea", blue="121c3a 24427a 4273b2 86b4dc d8effa", ice="2a3a4c 4f6f86 86a9bb bcdbe2 f0fbfb", grey="1c1f2a 3f4653 6c7683 a2adb3 e2e8e6", slate="161a2e 2f3a5a 53648b 8b9dbe d5def0", green="0f2418 204b2c 3f7d43 83b86c dcf0b8", moss="1c2214 3d4a22 697a38 a3b364 e6eebc", hazel="26190f 4f3a1c 80662f b8a05a efe2b0",
            amber="331707 6e3a0e b46f1c e6ac45 ffe9a4", brown="1c0f10 40231c 6b4029 9f6c43 e0b98a", dark="0c090f 1c151b 33272c 56454a b0a0a0", violet="1b1230 3d2a66 6a4fa0 a68bd0 e8daf8", copper="2b0f0d 5e241a 9a472a d08150 f8d0a4")
CLOTH = dict(lake="141c3a 20305c 33507f 5a7ca4 8facc4", slate="1a1f30 303a50 4c5a72 74859a a7b6c2", pine="101f20 21443e 42725f 7da48c a4bfa9", moss="181f16 303c24 505f35 7a8a52 afb986", oat="33261f 5d4936 8d7453 b89f77 e0cda4", mustard="35200f 684419 9c6d25 c89942 ecca7c", oilskin="281b17 5e4626 997a3d c9b176 decb9b", rain="14212a 2d4a57 577b85 95aeb2 b7c7c8", rust="2a1218 622f27 99593e c4906a d8af8c", brick="240d18 5b1d2d 944046 c17c73 d6a194",
             wine="1e0c1c 401831 67284a 945070 c68ca0", plum="1a1230 33244f 523d74 7c659c b09cc4", rose="331a29 623649 915b6c bd8a94 e6bfbe", soot="0f0e17 1e1d28 33323d 525159 7e7c7f", ash="211c28 393240 5a505a 7f7473 a49989", bone="2a2326 64554c a18f7c d2c5b1 e6ddcd")
LEATHER = dict(saddle="2c1a22 4d2e2b 7a4a36 ab7449 dbab72", walnut="1c1218 33211f 503429 755039 a37a57", oak="2a1d17 4e3a26 7a5f3b a88a58 d6bd89", tan="3a231c 6a4530 9c704a c79c6c ecc998", russet="2b1116 57251f 88452c b86e40 e6a56c", oxblood="1f0b14 421520 6b272c 98463f c87c68", black="0b0a11 191820 2c2b34 494850 7a7879", grey="1c1b22 353339 56525a 807b7e b0aaa6", sand="463728 76603f a68c60 d0b888 f1e2ba", bark="1a1614 312a22 4e4433 73674e a49878", pine="0f1b1a 1f3530 36544a 5a7d6d 90ad99", blue="10162a 212d49 3a4a6b 60748f 98aabb")
METAL = dict(steel="1e2536 3a4559 66768a 9fb0bb e8f2ee", iron="12131b 25282f 42474e 6b7276 a7afae", silver="2c3044 5a6078 9098aa c6ced6 fbfdf8", brass="2f1a1a 63401f 9f7029 d5a845 fff0ae", copper="2c1014 602821 9d5031 d38555 ffd0a0", blued="0e1224 1c2745 334a74 6181a8 b4d3e2")
# What each outfit is made of when it is new. Whoever puts on another outfit gets its own colours, until they have chosen some themselves.
OUTFITS = {1: "lake ash saddle steel", 2: "moss oat walnut iron", 3: "soot rust black steel", 4: "mustard ash russet brass", 5: "bone slate saddle iron", 6: "oilskin bone saddle steel", 7: "rust bone walnut iron", 8: "pine bone saddle brass", 9: "brick soot saddle silver", 10: "rain bone walnut iron"}
NAMES = dict(zones=dict(skin="Skin", hair="Colour", beard="Colour", eyes="Eyes", main="Cloth", trim="Second cloth", leather="Leather", metal="Metal"),
             body=dict(m1="Lean", m2="Athletic", m3="Broad", f1="Lean", f2="Athletic", f3="Broad"),
             hair=["Bald", "Cropped", "Swept back", "Tousled", "Long and loose", "Long braid", "Tied back", "Curls", "Locs", "Crest", "Chin-length"],
             beard=["None", "Stubble", "Moustache", "Handlebar", "Goatee", "Short beard", "Full beard", "Long beard", "Braided beard", "Side whiskers", "Moustache and tuft"],
             outfit=["", "Road Warden", "Forester", "Border Guard", "Courier", "Quarry Hand", "River Guide", "Drover", "Scholar", "Duellist", "Pilgrim"])
make = lambda d: {k: ramp(v) for k, v in d.items()}
cloth = make(CLOTH); trim = {k: cloth[k] for k in ["ash", "bone", "oat", "soot", "slate", "lake", "pine", "moss", "mustard", "rust", "brick", "wine", "plum", "rose"]}
pal = dict(about="Zones: each has one base ramp of eight exact colours, dark to light, used by nothing else in any sheet of the Keeper. line is its outline. The game swaps them for the ramp of a choice in options, and the line for the darkest of that, at 56 in 100. Written by game/tools/keeper/colours.py; the files are described in docs/KEEPER.md.",
           sheets="art/keeper/atlas.json", base=BASE, line=LINE, options=dict(skin=make(SKIN), hair=make(HAIR), beard=make(HAIR), eyes=make(EYES), main=cloth, trim=trim, leather=make(LEATHER), metal=make(METAL)), outfits={str(n): dict(zip(ZONES[4:], c.split())) for n, c in OUTFITS.items()}, names=NAMES)
flat = [c for r in pal["base"].values() for c in r] + list(pal["line"].values()); assert len(set(flat)) == 72, "two zones share a colour"; assert all(c in pal["options"][z] for o in pal["outfits"].values() for z, c in o.items())
def dark(c): return "#" + "".join("%02x" % int(int(c[i:i + 2], 16) * .56) for i in (1, 3, 5))
lit = [f"{z} {k}" for z, o in pal["options"].items() for k, r in o.items() if set(r + [dark(r[0])]) & set(DRAWN["glow"])] + [c for c in flat if c in DRAWN["glow"]]; assert not lit, f"as bright as the lantern at night: {lit}"
if __name__ == "__main__":
    out = os.path.join(os.path.dirname(__file__), "../../art/keeper.json"); line = lambda d: "{\n" + ",\n".join(f'  "{k}": {json.dumps(v)}' for k, v in d.items()) + "\n }"
    s = "{\n" + ",\n".join(f' "{k}": ' + (line(v) if k in ("base", "line", "outfits", "names") else "{\n" + ",\n".join(f'  "{z}": ' + "{\n" + ",\n".join(f'   "{n}": {json.dumps(r)}' for n, r in o.items()) + "\n  }" for z, o in v.items()) + "\n }" if k == "options" else json.dumps(v)) for k, v in pal.items()) + "\n}\n"
    json.loads(s); open(out, "w").write(s); print({k: len(v) for k, v in pal["options"].items()})
