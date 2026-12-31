"""sheet.py out.png zoom width face,anim,frame[;...] key...: cuts frames out of the atlas onto grass, to look at many at once."""
import sys,json,os; from PIL import Image
G=os.path.join(os.path.dirname(os.path.abspath(__file__)),"..","..")
A=json.load(open(G+"/art/atlas.json")); out,z,cols=sys.argv[1],int(sys.argv[2]),int(sys.argv[3]); shots=[s.split(",") for s in sys.argv[4].split(";")]; keys=[]
for k in sys.argv[5:]:
    if ".." in k: a,b=k.split("/")[1].split(".."); keys+=[f"{k.split('/')[0]}/{i}" for i in range(int(a),int(b)+1)]
    else: keys.append(k)
cells=[]
for k in keys:
    e=A[k]; im=Image.open(G+"/"+e["image"]).convert("RGBA")
    for f,a,i in shots:
        if a not in e["anims"]: continue
        r=e["anims"][a]["row"]+"s se e ne n".split().index(f); cells.append((im.crop((int(i)*e["w"],r*e["h"],(int(i)+1)*e["w"],(r+1)*e["h"])),e))
rows=[]; line=[]; x=0; WW=cols
for c,e in cells:
    b=c.getbbox() or (0,0,1,1); c2=c.crop((b[0],0,b[2],c.height)); w=c2.width+6
    if x+w>WW and line: rows.append(line); line=[]; x=0
    line.append((c2,e,x)); x+=w
rows.append(line); H=[(max(e["foot"][1] for _,e,_ in r),max(e["h"]-e["foot"][1] for _,e,_ in r)) for r in rows]
S=Image.new("RGBA",(WW,sum(a+b+2 for a,b in H)),"#6ea84e"); y=0
for r,(u,d) in zip(rows,H):
    for c,e,x in r: S.alpha_composite(c,(x+3,y+u-e["foot"][1]))
    y+=u+d+2
S.resize((S.width*z,S.height*z),0).convert("RGB").save(out); print(S.size)
