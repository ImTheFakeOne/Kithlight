"""sheet.py out.png zoom cols face,anim,frame[;...] key...: cuts frames out of the atlas onto grass, to look at many at once."""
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
W=max(c.width for c,_ in cells); U=max(e["foot"][1] for _,e in cells); D=max(e["h"]-e["foot"][1] for _,e in cells); H=U+D+2; n=len(cells); rows=(n+cols-1)//cols
S=Image.new("RGBA",(W*cols,H*rows),"#6ea84e")
for i,(c,e) in enumerate(cells): S.alpha_composite(c,(i%cols*W+W//2-e["foot"][0],i//cols*H+U-e["foot"][1]))
S.resize((S.width*z,S.height*z),0).convert("RGB").save(out); print(S.size)
