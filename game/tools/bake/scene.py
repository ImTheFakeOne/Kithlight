"""A made-up corner of town to judge sprites side by side, by day and at dusk, at 1x and 4x."""
import json,random; from PIL import Image; import os
G=os.path.join(os.path.dirname(os.path.abspath(__file__)),"..",".."); A=json.load(open(G+"/art/atlas.json")); C=json.load(open(G+"/art/palette.json"))["colors"]; h=lambda s:tuple(int(C[s][i:i+2],16) for i in(1,3,5))+(255,)
W,H=400,235; random.seed(4); S=Image.new("RGBA",(W,H),h("grass4")); q=S.load()
for _ in range(900):
    x,y=random.randrange(W-3),random.randrange(3,H); c=h(random.choice(["grass3","grass3","grass5"])); q[x,y]=c; q[x+1,y-1]=c; q[x+2,y]=c if random.random()<.5 else q[x+2,y]
for x in range(W):
    m=128+int(4*__import__("math").sin(x/17)); 
    for y in range(m-13+random.randrange(2),m+15-random.randrange(2)): q[x,y]=h("earth5") if random.random()>.06 else h("earth4")
def put(k,x,y,a="idle",i=0,f="s"):
    e=A[k]; w="sw w nw".split(); m=f in w; f={"sw":"se","w":"e","nw":"ne"}.get(f,f); im=Image.open(G+"/"+e["image"]).convert("RGBA"); r=e["anims"][a]["row"]+("s se e ne n".split().index(f) if e["faces"]==5 else 0); c=im.crop((i*e["w"],r*e["h"],(i+1)*e["w"],(r+1)*e["h"])); fx=e["foot"][0]
    if m: c=c.transpose(0); fx=e["w"]-fx
    sh=Image.new("RGBA",c.size,(0,0,0,0)); S.alpha_composite(Image.new("RGBA",(1,1)),(0,0))
    for yy in range(-2,3):
        for xx in range(-9,10):
            if (xx/9)**2+(yy/2.6)**2<1 and 0<=x+xx<W and 0<=y+yy<H: p=S.getpixel((x+xx,y+yy)); S.putpixel((x+xx,y+yy),(p[0]*62//100,p[1]*66//100,p[2]*78//100,255))
    S.alpha_composite(c,(max(0,x-fx),max(0,y-e["foot"][1])))
L=[("thing/road-lamp",30,112,"lit"),("folk/hodge",75,105),("folk/posy",115,104,"idle",0,"se"),("folk/keeper",195,140,"walk",1,"e"),("kith/7",165,142,"walk",1,"e"),("folk/tallow",228,132,"idle",0,"sw"),("folk/etta",285,132,"walk",1,"sw"),("folk/silas",330,108),("folk/dot",140,116,"run",1,"e"),("folk/cat",98,112),("folk/dog",250,106,"walk",1,"w"),("folk/olwen",165,70),("folk/tam",40,70),("folk/marsh",205,72),("folk/pip",375,128,"idle",0,"sw"),("folk/wenna",360,72),("folk/fitch",250,72),("folk/corin",300,75),("folk/maud",120,68),("folk/pace",80,70),("kith/1",40,190),("kith/4",95,200),("kith/10",145,185),("kith/12",180,195,"idle",0,"se"),("kith/16",215,190),("kith/25",250,200,"idle",0,"sw"),("kith/27",285,188),("kith/31",330,200,"idle",0,"sw"),("kith/33",370,192),("kith/14",60,222,"walk",1,"e"),("kith/18",120,225),("kith/35",165,222),("kith/42",225,230),("kith/9",300,232,"idle",0,"sw"),("kith/37",372,226)]
for l in sorted(L,key=lambda l:l[2]): put(*l)
for k,x,y in(("emote/surprise",195,96),("emote/heart",75,58)): put(k,x,y,"idle",2)
D=Image.blend(S,Image.new("RGBA",S.size,h("violet1")),.42); O=Image.new("RGB",(W*4,H*4+H+8),h("ink1")[:3]); O.paste(S.convert("RGB"),(0,0)); O.paste(D.convert("RGB"),(W+8,0)); O.paste(S.resize((W*4,H*4),0).convert("RGB"),(0,H+8)); O.save("/tmp/scene.png")
