"""Hand-drawn 12x12 marks and 16x16 satchel tabs, used by icons.py: drawing, its colours by letter, and the outline colour."""
MARKS = {
"physical": ("""
.hhshhshh.
hhhshhshhs
hmmsmmsmms
hmmsmmsmms
ssssssssmm
hhhhhhsmmm
hmmmmssmms
.mmmmmmms.
..rrrrrr..
..rrrrdd..""", {"h": "skin5", "m": "skin4", "s": "skin2", "r": "roof3", "d": "roof2"}, "ink2"),
"mystic": ("""
....h.....
...vhv....
...vhv..h.
.vvhhhvv..
hhhhhhhhh.
.vvhhhvv..
...vhv....
.h.vhv..v.
....h..vhv
........v.""", {"v": "violet3", "h": "violet4"}, "violet1"),
"support": ("""
...ggg....
...glg....
...glg....
gggglgggg.
glllllllg.
gggglgggg.
...glg....
...glg....
...ggg....
..........""", {"g": "grass4", "l": "grass6"}, "grass1"),
"lock": ("""
...sss....
..s...s...
..s...s...
..s...s...
.yyyyyyy..
.yhhhhyy..
.yyykyyy..
.yyykyyg..
.yyyyygg..
..........""", {"s": "slate4", "y": "fire3", "h": "fire4", "g": "gold2", "k": "ink2"}, "earth1"),
"prismatic": ("""
..........
..rrooyy..
.rroohyyy.
rroohhyygg
.roohyygg.
..ooyygg..
..vvbbgg..
...vbbb...
....bb....
..........""", {"r": "rose3", "o": "roof4", "y": "fire4", "h": "light", "g": "mint3", "b": "water4", "v": "violet3"}, "violet1"),
"night": ("""
...yyy....
..yyh...w.
.yyh......
.yyh...w..
.yyh......
.yyyh...h.
..yyyhhh..
w..yyyy...
....w.....
..........""", {"y": "fire4", "h": "light", "w": "slate4"}, "slate1"),
"day": ("""
....y.....
.y.....y..
...ooo....
..ohhho...
y.ohhhoo.y
..ohhho...
bbbbbbbbbb
.bb.bbb.b.
...bb.bb..
..........""", {"y": "fire3", "o": "fire2", "h": "fire4", "b": "water4"}, "earth2"),
"friend": ("""
.rr...rr..
rppr.rrrr.
rprwrwrrr.
rrrwrwrrr.
rrwwwwwrr.
.rrwwwrr..
..rwwwr...
...rrr....
....r.....
..........""", {"r": "fire1", "p": "rose4", "w": "light"}, "roof1"),
"swap": ("""
......b...
......bb..
bbbbbbbbb.
bbbbbbbb..
......b...
...o......
..oo......
.ooooooooo
..oooooooo
...o......""", {"b": "water4", "o": "fire2"}, "ink2"),
"star": ("""
....y.....
...yhy....
...yhy....
yyyyhyyyy.
.yhhhhhy..
..yhhhg...
..yhhyg...
.yyg.gyg..
.yg...gg..
..........""", {"y": "fire3", "h": "fire4", "g": "gold2"}, "gold1"),
"done": ("""
..rrrrrr..
.rpprrrrr.
rprrrrrwrr
rprrrrwwrr
rrwrrwwrrd
rrwwwwrrrd
rrrwwrrrdd
drrrrrrrd.
.drrrrdd..
..dddd....""", {"r": "roof3", "p": "roof4", "d": "roof2", "w": "light"}, "roof1"),
"quest": ("""
....rr....
.wwwrrwww.
.wwwwwwww.
.wkkkkkkw.
.wwwwwwww.
.wkkkkwww.
.wwwwwwww.
.wkkkwsss.
.wwwwwss..
.wwwwws...""", {"w": "earth6", "k": "earth4", "s": "earth5", "r": "fire1"}, "earth2"),
"bin": ("""
...dddd...
hhhhhmmmmm
dddddddddd
.hmdmmdmd.
.hmdmmdmd.
.hmdmmdmd.
.hmdmmdmd.
.hmdmmdmd.
.hmdmmdmd.
..mmmmdd..""", {"h": "slate4", "m": "slate3", "d": "slate2"}, "slate1"),
"name": ("""
.......pp.
......pppp
.....ssppp
....yyssp.
...yhyyss.
..yhyyyg..
.whyyyg...
.wwyyg....
.kwwg.....
kk........""", {"p": "rose3", "s": "slate4", "y": "fire3", "h": "fire4", "g": "fire2", "w": "skin5", "k": "ink3"}, "earth1"),
}
TABS = {
"team": ("""
....mm..mm....
...mhm..mhm...
...mmm..mmm...
mm.mmm..mmm.mm
mhm.m....m.mhm
mmm..mmmm..mmm
.mm.mmhhmm.mm.
...mmhhhhmm...
..mmmhhhhmmm..
..mmmmhhmmmm..
..mmmmmmmmmd..
..dmmmddmmmd..
...ddd..ddd...
..............""", {"m": "earth4", "h": "earth6", "d": "earth3"}, "earth1"),
"book": ("""
..............
..wwww..wwww..
.wwwwwwwwwwww.
rwssswssgssgwr
rwwwwwsswgggwr
rwssswsswggwwr
rwwwwwsswwgwwr
rwssswsswssswr
rwwwwwsswwwwwr
rwwwwwsswwwwwr
rrwwwwsswwwwrr
drrrrwsswrrrrd
.ddddrrrrdddd.
..............""", {"w": "stone6", "s": "stone4", "r": "roof3", "d": "roof2", "g": "grass4"}, "roof1"),
"bag": ("""
....dddddd....
...dd....dd...
...d......d...
.mmmmmmmmmmmm.
mhhhhhhhhhhhhm
mhhhhhhhhhhhhm
mmhhhhhhhhhhmm
dmmmmhhhhmmmmd
mdddddyydddddm
mmmmmmyymmmmmm
mmmmmmmmmmmmmm
dmmmmmmmmmmmmd
.dddddddddddd.
..............""", {"m": "wood3", "h": "skin4", "d": "wood2", "y": "fire4"}, "earth1"),
"map": ("""
wwww.....wwwww
wgggsssssbbbbw
wgggsgggsbbbbw
wwggsggssbbbww
wwwwsssrswwwww
wrrwssrsswwggw
wwwrsrssswgggw
wwwwrssssrwggw
wwwwssssswrwww
wggwssssswrwrw
wgggssssswwrww
wgggsgggswrwrw
wwwwsgggswwwww
....sssss.....""", {"w": "stone6", "s": "stone5", "g": "grass4", "b": "water4", "r": "fire1"}, "earth2"),
"quests": ("""
......rr......
.....rprr.....
.wwwwrrrrwwww.
.wwwwwrrwwwww.
.wwwwwddwwwww.
.wkkkkkkkkkkw.
.wwwwwwwwwwww.
.wkkkkkkkkwww.
.wwwwwwwwwwww.
.wkkkkkkkkkkw.
.wwwwwwwwwwww.
.wkkkkkwwssss.
.wwwwwwwwsss..
.wwwwwwwwss...""", {"w": "earth6", "k": "earth4", "s": "earth5", "r": "fire1", "p": "rose4", "d": "roof1"}, "earth2"),
"settings": ("""
..yyy....yyy..
.yhhyy..yyhyg.
.yh..yyyy..yg.
.yy..yhyg..yg.
.yyyyyhyggyyg.
..yggyhygggg..
......hy......
......yg......
......yg......
......yg......
......yggg....
......ygyg....
......yg......
......gg......""", {"y": "fire3", "h": "fire4", "g": "gold2"}, "earth1"),
"saves": ("""
..rrrrrrrrrr..
..rprrrrrrrd..
..rprryyrrrd..
..rprryyrrrd..
..rpryhhyrrd..
..ryyhhhhyyd..
..rryhhhhyrd..
..rrryhhyrrd..
..rrryrryrrd..
..rrrrrrrrrd..
..rrrrrrrrrd..
..rrrrddrrrd..
..rrdd..ddrd..
..dd......dd..""", {"r": "roof3", "p": "roof4", "d": "roof2", "y": "fire3", "h": "fire4"}, "roof1"),
}
# 24x24, for the satchel. Rows may stop early; each drawing is centred.
KEEP = {
"cup": ("""
.....w......w
....w......w
....w......w
.....w......w
.....w......w
.............
.llllllllllll
lkkkkkkkkkkkkl
lkttttttttttkl
mllllllllllllmddd
mhhmmmmmmmmmmd..dd
mhhmmmmmmmmmmd...d
mhmmmmmmmmmmmd...d
.dhmmmmmmmmmmd...d
..dhmmmmmmmmmd..dd
.dhmmmmmmmmmmdddd
mhhmmmmmmmmmdd
mhhmmmmmmmmddd
mmmmmmmmmmdddd
.dddddddddddd""", {"w": "snow", "l": "slate4", "k": "earth1", "t": "earth3", "m": "slate3", "h": "snow", "d": "slate2"}, "slate1"),
"map": ("""
..wwwwwww....wwwwwww
.wwwwwwwwssswwwwwwwww
.wwbbbwwwsssswwpppwww
.wbbbbbwwssswwwwwwpww
.wwbbbbwssssswwbbwwpw
..wwbwwwsssswwbbbbwpw
.wwwwwpwsspswwwbbwwww
.wwwpwwwssswpwwwwwww
.wwpwwwssssswwpwwwwww
.wwwwwwwsswswwwwpwwww
.wwgggwwssswwwwwwpwww
..wwgggwssssswwwwwwww
.wwwwgwwsssswwwbbbwww
.wwwwwwwssswwwwwbbbbw
.wwwwwwwssssswwwwwww
..wwww.wwsswwwww.www
....b...........b
................b""", {"w": "stone6", "s": "stone5", "b": "slate4", "g": "mint3", "p": "skin5"}, "stone2"),
"glove": ("""
......gg
...gg.hgd.gg
...hgdhgdhgd
gg.hgdhgdhgd
hgdhgdhgdhgd
hgdhgdhgdhgd...gg
hgdhgdhgdhgd..hgd
hggggggggggd.hggd
hggggggggggdhggd
hggggggggggggggd
hgggyyggggggggd
hggyhyyggggggd
hgggyyygggggd
.hgggyggggggd
.hggggyggggd
.rrrrrrrrrrr
.rprprprprpr
.rrrrrrrrrrr
.rprprprprpr
.dddddddyddd
........y""", {"g": "grass3", "h": "grass5", "d": "grass2", "y": "fire3", "r": "roof3", "p": "roof4"}, "pine1"),
"wheel-pin": ("""
....yyyy
..yyhhyygg
..yhhyyygg
yyhhyyyyyggg
gggggggggggg
....yhyg
....yhyg
....yhyg
....yhyg
....yhyg
....yhyg
....ykkssss
....ykks..ss
....yhyg...s
....yhygs..s
....yhygssss
....yhyg
....yhyg
.....yg
.....yg""", {"y": "fire3", "h": "fire4", "g": "gold2", "k": "earth1", "s": "slate4"}, "earth1"),
}
