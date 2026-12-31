"""Ambrose Pace, fifty-two, surveyor of roads. Everything about him is measured: the parting, the collar, the spectacles, the space he leaves
before a word. High forehead, long level nose, hollow cheeks, tired kind eyes behind glass. Hard white light of a new lamp, from our left."""
from folk import *
OWN = dict(bg=ramp('0a0c14 131a28 20303f 34505c 5c7e84', 7), rim=['#3a3a52', '#5a5c78', '#8488a2', '#b4b8c8', '#e2e4e8'],
  skin=ramp('180e14 38201f 60392c 8e5c40 bc8a5e e6bd8c'), lip=ramp('1a0f15 422522 6c4034 986250 c08e74'), eyes=ramp('0a0708 20130f 3e2718 684628 9c7448'),
  hair=ramp('0a0a0e 1a1a20 32323a 5a5a60 8e8c8c c4c0ba'), brow=ramp('0a0a0f 1a1a21 32323b 5a5a61 8e8c8d'), coat=ramp('121824 2c3c50 50687e 7c98aa accad2 dceae8'), shirt=ramp('242832 585e6a 9298a0 cccfce f4f2e8'), cravat=ramp('1e0a12 4e1820 88302e bc5444 e8947a'), chain=ramp('140f10 4a3a22 8a6e3a c8a85c f4e2a4'), map=ramp('201a1a 524838 8c7e5c c0b184 e8dcb0'))
SOFTS = ['lip', 'hair', 'brow', 'coat', 'shirt', 'cravat', 'chain', 'map']
FACE = [(43, 40), (45, 28), (56, 20), (75, 20), (85, 27), (88, 36), (88, 43), (85.6, 49), (86.2, 53), (87, 57), (84.6, 63.4), (81.8, 70), (81.4, 76), (80.6, 83), (77, 89), (71.4, 91), (65.6, 89), (58, 82), (51, 73.6), (46.4, 64), (44, 52)]

def ground(f):
    f.shape('bg', 1.2, [(0, 0), (128, 0), (128, 128), (0, 128)], False); f.spot(4, 0, 24, 62, 60, 0, 'bg'); f.slope(-1, 70, 84, 70, 110, 'bg')
    # his road: straight as a rule, a peg every forty paces, to where it stops being anybody's
    f.shape('bg', 2.6, [(104, 60), (106, 60), (134, 104), (134, 134), (92, 134)], False); f.shape('bg', .5, [(84, 62), (98, 56), (112, 59), (134, 54), (134, 60), (84, 64)])
    for x, y, h in ((100.6, 72, 7), (96.6, 86, 11), (109, 68, 5), (117, 80, 9), (128, 97, 14)): L(f, 'bg', [(x, y), (x, y - h)], (.5 + h * .05, .4 + h * .04), .3, .3); f.shape('bg', 4.6, [(x - .8, y - h), (x + h * .5, y - h + h * .14), (x - .6, y - h + h * .34)], False)
    f.shape('bg', 5.4, disc(4, 18, 5)); f.shape('white', 5, disc(3, 18, 2.6))

def draw(mood='plain'):
    f = begin(OWN, SOFTS); ground(f); neck(f, 51, 75, 62, cords=True); shoulders(f, 'coat', 3.8, 3, -3); folds(f, 'coat', [(27, 110), (30, 122), (27, 136)], [(108, 112), (111, 124), (108, 136)])
    f.shape('shirt', 4, [(48, 96), (86, 96), (86, 136), (58, 136)], edge=0); f.slope(-1.8, 64, 112, 86, 112, 'shirt')
    f.shape('coat', 4.8, [(37, 94), (43, 90), (51, 102), (62, 122), (65, 136), (50, 136), (37, 114)], edge=-1.5); f.shape('coat', 2.6, [(92, 90), (98, 95), (98, 114), (88, 136), (76, 136), (81, 120), (88, 104)], edge=-1.4); f.line(-1.8, [(39, 104), (49, 107), (45, 113)], (.7, .7), 'coat'); f.line(1.3, [(43, 91), (51, 103), (62, 123)], (.4, .7, .4), 'coat')
    # high points of the collar, a narrow red cravat, exactly centred
    f.shape('shirt', 5.2, [(44, 78), (49, 85), (60, 96), (64, 106), (54, 103), (45, 93)], edge=-1.2); f.shape('shirt', 3.4, [(83, 80), (87, 88), (84, 99), (73, 106), (66, 106), (68, 97), (77, 91)], edge=-1.2)
    L(f, 'cravat', [(47, 90), (55, 99), (66, 103.6), (77, 99), (85, 90)], (2.6, 3.6, 3.8, 3.4, 2.4), 3, 1.7, ((.25, .16, 1.4),), .4, -1.3); f.slope(-1.4, 64, 100, 86, 96, 'cravat'); f.line(-1.2, [(52, 97), (64, 102), (74, 101)], (.3, .6, .3), 'cravat')
    L(f, 'cravat', [(65, 105), (59, 113), (60, 121)], (2.4, 4, 2.6), 3.2, 1.6, ((.4, .2, 1.2),), .4, -1.3); L(f, 'cravat', [(67, 105), (71, 115), (69, 127)], (2.4, 4, 2.8), 2.4, 1.5, (), .4, -1.3); f.shape('cravat', 4, disc(66, 105, 3.4, 3), edge=-1.5, rim=1.4); f.shape('chain', 5, disc(66, 105, 1.3), edge=-1.2, rim=.8)
    # two short capes on the coat, for weather
    f.line(-2, [(-6, 128), (12, 120), (30, 120), (46, 127)], (1, 1.1, .8), 'coat'); f.line(1.3, [(-6, 126), (12, 118), (30, 118), (45, 125)], (.6, .8, .5), 'coat'); f.line(-2, [(88, 122), (104, 117), (126, 125)], (.8, 1, .8), 'coat')
    # the measuring chain over his shoulder, link by link; rolled plans under the arm
    P = curve([(14, 101), (24, 112), (30, 124), (31, 138)], n=16); D = np.r_[0, np.cumsum(np.hypot(*np.diff(P, axis=0).T))]
    for i, s in enumerate(np.arange(1, D[-1], 3.5)):
        x, y = [np.interp(s, D, P[:, j]) for j in (0, 1)]; a, b = [np.interp(min(s + 1, D[-1]), D, P[:, j]) - np.interp(max(s - 1, 0), D, P[:, j]) for j in (0, 1)]; n = np.hypot(a, b); a, b = a / n, b / n
        (f.lock('chain', [(x - a * 2 - b * 1.8, y - b * 2 + a * 1.8), (x + a * 2 - b * 1.8, y + b * 2 + a * 1.8), (x + a * 2 + b * 1.8, y + b * 2 - a * 1.8), (x - a * 2 + b * 1.8, y - b * 2 - a * 1.8), (x - a * 2 - b * 1.8, y - b * 2 + a * 1.8)], (.75,) * 5, 3.6, 1.8, .5, ((.1, .15, 2),), -.6) if i % 2 else L(f, 'chain', [(x - a * 2.4, y - b * 2.4), (x + a * 2.4, y + b * 2.4)], (.9, .9), 3, 1.6))
    for k, v in ((0, 2.6), (7, 3.2)): L(f, 'map', [(112 - k, 138), (116 - k, 112 + k * .4), (120 - k, 92 + k)], (3.8, 3.8, 3.8), v, 1.6, (), -.4, -1.2); f.shape('map', v + 1.4, disc(120 - k, 92 + k, 3.8, 2.4), edge=-1.4, rim=1); f.shape('map', 1, disc(120 - k, 92 + k, 1.6, 1))
    f.turn(1, .99, (64, 92), (0, 1))
    bones(f, mood, FACE, ((72, 45), (76, 52), (80.6, 64.6), 68.6, 68.8, 3), (65, 82, 76.6, 1.6, 2.6), (56.6, 58.4, 7.6, 3), (54.6, 66.6, 52), (77, 85, 52), jaw=[(48.6, 68), (55, 77.6), (62, 85), (69, 89)], ear=(41, 56, 1.04), hollow=2, age=1)
    f.spot(.8, 60, 30, 13, 6, -8, 'skin')
    eyes(f, mood, (54.6, 66.6, 52), (77, 85, 52), narrow=.4, bw=1.4, brows=([(50.4, 44), (55, 41.2), (61, 40.6), (66.4, 42), (69.4, 43.6)], [(76, 43.8), (79.8, 41.8), (84, 41.2), (87.4, 42.8)]))
    with over(f, f.earmask):   # cropped close, grey over the ears, parted with a ruler
        f.shape('hair', 1.8, [(41, 62), (36, 54), (34, 42), (35, 28), (42, 17), (55, 10), (70, 9.6), (81, 14), (88, 24), (88.6, 35), (85, 27), (76, 21.6), (62, 21), (53, 25), (49, 32), (48, 43), (46.4, 55)], edge=-.8); f.add(1, [(42, 26), (52, 16), (66, 13), (60, 20), (48, 26)], 5, 'hair'); f.line(-1.6, [(56, 21), (50, 15), (45, 13.6)], (.5, .7, .3), 'hair'); f.line(1.1, [(58, 20.4), (62, 14.6), (72, 12.6)], (.4, .8, .3), 'hair')
        f.add(3, [(36, 40), (44, 36), (49, 44), (47, 58), (40, 62), (35, 52)], 5, 'hair'); [f.line(-1.3, q, (.3, .5, .3), 'hair') for q in ([(39, 40), (38, 50)], [(43, 40), (42.4, 50)], [(46.4, 42), (45.4, 53)])]; [f.line(1, q, (.3, .5, .3), 'hair') for q in ([(41, 40), (40, 52)], [(44.6, 41), (44, 53)])]
    # spectacles: two thin rounds of brass, the near one full of lamplight
    for x, y, a, b, v in ((61, 52.4, 9, 8, 4.2), (81.6, 52.4, 6.2, 7.6, 3)):
        c, d = f.mask(disc(x, y, a, b, 14)); r = (np.abs(d) < .62); f.m[r] = f.id('chain'); f.v[r] = (v + 1.6 * np.clip((y - YY) / b, -1, 1) - .8 * np.clip((XX - x) / a, -1, 1))[r]
    f.lock('chain', [(69.6, 51), (72.6, 49.4), (75.6, 51)], (.6, .8, .6), 4, 1); L(f, 'chain', [(52.2, 51), (43, 52.4)], (.6, .6), 3.6, 1)
    for p, w in (([(55, 57), (57.6, 49)], .9), ([(57.6, 58), (59.4, 53)], .5)): f.lock('white', p, (w, w * .5), 4.4, .4, on='skin white')
    f.turn(); dusk_edge(f, OWN, ('hair', 78, 8, 40, .6), ('skin', 78, 40, 90, .5), ('coat', 94, 92, 134, 1), air='bg white map'); return finish(f)
