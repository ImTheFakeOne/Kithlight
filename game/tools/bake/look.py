"""look.py in.png out.png [zoom] [grass|dusk|night]: puts a see-through picture on a ground colour at 1x above and zoomed below."""
import sys; from PIL import Image
a=Image.open(sys.argv[1]).convert("RGBA"); z=int(sys.argv[3]) if len(sys.argv)>3 else 4; bg=sys.argv[4] if len(sys.argv)>4 else "grass"
g=Image.new("RGBA",a.size,"#6ea84e"); px=g.load()
import random; random.seed(1)
for _ in range(a.size[0]*a.size[1]//40):
    x,y=random.randrange(a.size[0]),random.randrange(a.size[1]); px[x,y]=(162,201,90,255) if random.random()<.4 else (70,132,74,255)
g.alpha_composite(a)
if bg!="grass": g=Image.blend(g,Image.new("RGBA",g.size,"#3a2760"),.38 if bg=="dusk" else .6)
big=g.resize((g.width*z,g.height*z),0)
if z>1:
    o=Image.new("RGBA",(big.width,big.height+g.height+8),"#1d1626"); o.paste(g,(0,0)); o.paste(big,(0,g.height+8)); g=o
g.convert("RGB").save(sys.argv[2])
