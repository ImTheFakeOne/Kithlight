from heads import *

def ground():
    f = new()
    # a street at nightfall, far off and dim: two gables, a gap of last light, one lamp on its bracket
    f.shape('bg', 1, [(0, 0), (128, 0), (128, 128), (0, 128)], False)
    f.slope(2.4, 74, -20, 96, 66, 'bg'); f.slope(-1, 60, 40, 20, 60, 'bg')
    f.shape('bg', 1.6, [(84, 128), (84, 50), (96, 39), (106, 49), (106, 128)], False, edge=.5, rim=1.4)
    f.shape('bg', .8, [(110, 128), (110, 34), (124, 17), (140, 26), (140, 128)], False, edge=.6, rim=1.4)
    f.lock('bg', [(111, 57), (107, 55.6), (103.6, 57), (103.4, 60)], (.6, .6), .2, 0)
    f.spot(2.2, 103.4, 64, 13, 15, 0, 'bg'); f.shape('glow', 1, [(101.4, 60.6), (105.4, 60.6), (106, 67), (100.8, 67)], False); f.spot(4, 103.4, 64, 2.6, 4, 0, 'glow')
    for x in (115, 119): f.shape('glow', 0, [(x, 84), (x + 3, 84), (x + 3, 89), (x, 89)], False)

    return done(f)
