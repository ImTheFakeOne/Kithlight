"""Writes art/palette.json and a picture of it. The one place colours are decided."""
import json, os
from PIL import Image, ImageDraw
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..")
# own colours, dark to light; shadows lean to plum and blue, lights to yellow
own = {
 "ink":     "1d1626 2e2238 47344d",
 "stone":   "4b4657 6c6673 928b8c b9b09f dcd3b8 f6f0dc",
 "earth":   "4a2f33 6e4739 966544 bd8b57 dcb578 f1d9a2",
 "grass":   "23413f 2f6145 46844a 6ea84e a2c95a d6e27e",
 "pine":    "1c3240 245450 33765a",
 "water":   "1f2f5c 29528a 3580b0 4fb3cc 8fdcdc d3f5ea",
 "wood":    "5b3032 874a38 b56f45",
 "roof":    "6b2738 9c3a3c cf5c42 ee8f58",
 "slate":   "343a63 4c5f8f 7391b8 a9c5da",
 "fire":    "d9482f f58432 ffbd4a ffe88c",
 "violet":  "3a2760 5f4396 8f6cc4 c5a5e3",
 "rose":    "8a2f63 c2528a ee8ba8 fbc6c4",
 "skin":    "5c3336 8a5040 b97a55 dda277 f4c99b fde6c4",
 "mint":    "2f6f72 5fb0a0 a6e0c4",
 "gold":    "8a5a2c c98f36",
 "snow":    "e6f3fb",
 "light":   "fff7d6",
}
c = {k: ["#" + h for h in v.split()] for k, v in own.items()}
colors = {f"{k}{i+1}" if len(v) > 1 else k: h for k, v in c.items() for i, h in enumerate(v)}
P = lambda s: [colors[x] for x in s.split()]
ramps = {**c,
 "foliage": P("pine1 pine2 pine3 grass3 grass4 grass5"),
 "path":    P("earth2 earth3 earth4 earth5 earth6"),
 "sand":    P("earth3 earth4 earth5 earth6 light"),
 "cliff":   P("ink3 earth1 earth2 earth3 earth4 earth5"),
 "timber":  P("ink2 wood1 wood2 wood3 earth4 earth5"),
 "plaster": P("stone3 stone4 stone5 stone6 light"),
 "rooftile":P("roof1 roof2 roof3 roof4"),
 "glow":    P("fire1 fire2 fire3 fire4 light"),
 "shadow":  P("ink1 ink2 ink3 violet1 slate1"),
 "night":   P("ink1 violet1 slate1 water1 water2"),
}
elements = {"fire":"roof1 fire1 fire2 fire3 fire4","water":"water1 water2 water3 water4 water5","plant":"pine2 grass2 grass3 grass4 grass5",
 "wind":"pine2 mint1 mint2 mint3 water6","earth":"earth1 earth2 earth3 earth4 earth5","ice":"slate1 slate2 slate3 slate4 snow","shadow":"ink2 violet1 violet2 violet3 violet4",
 "light":"gold1 gold2 fire3 fire4 light","storm":"ink3 gold1 gold2 fire4 light","metal":"stone1 stone2 slate3 slate4 snow","venom":"ink2 rose1 violet3 rose2 violet4","mind":"rose1 rose2 rose3 rose4 light","plain":"stone1 stone2 stone3 stone4 stone5"}
json.dump({"about":"Kithlight master palette. Use only these colours in art. Ramps run dark to light; shadows lean plum/blue, lights lean yellow. Outlines: the darkest step of the ramp, never black.",
 "count":len(colors),"colors":colors,"ramps":ramps,"elements":{k:P(v) for k,v in elements.items()}}, open(f"{ROOT}/art/palette.json","w"), indent=1)
names=list(ramps); im=Image.new("RGB",(330,len(names)*22+4),"#46844a"); d=ImageDraw.Draw(im)
for y,n in enumerate(names):
    d.text((4,y*22+6),n,fill="#f6f0dc")
    for x,h in enumerate(ramps[n]): d.rectangle((70+x*42,y*22+2,70+x*42+41,y*22+23),fill=h)
im.save(f"{ROOT}/tools/bake/palette.png"); print(len(colors), len(set(colors.values())))
