"""Makes src/Kithlight.Core/Rules/Land.cs from a list of FFXIV's named places (territory,zone,use,name,x,z,aetheryte; the last is 1 for a way out, 3 or 4 for an aetheryte).
Run it only when zones are added: python3 -I land.py places.csv ../../src/Kithlight.Core/Rules/Land.cs   Everything written by hand is at the top."""
import csv, sys, re, math, zlib
W, S, F, G, L, C, M, H, R = 'W', 'S', 'F', 'G', 'L', 'C', 'M', 'H', 'R'
# What grows there, first choice first: L lantern grass, R reeds, G glowing fern, F ember brush, W frost bloom, C crystal scrub, M mist bells, H sea holly.
GROWS = {134:'LHF',148:'GLM',140:'FC',141:'FC',135:'HLC',154:'GWR',152:'MLG',145:'FC',138:'HML',153:'MGR',137:'HLG',139:'LRF',146:'FC',155:'WLC',147:'FMC',180:'FCL',156:'MCW',
 397:'WFM',398:'GLF',399:'MRG',400:'LCM',401:'LCW',402:'CM',612:'GLF',613:'HFC',614:'GRL',620:'FLC',621:'FRL',622:'LCF',813:'MGL',814:'CHF',815:'FLC',816:'GML',817:'GMR',818:'HMR',
 956:'CGM',957:'FGH',958:'WCM',959:'MLF',961:'LMG',960:'MCW',1187:'FLW',1188:'RGL',1189:'GMF',1190:'FCL',1191:'CMF',1192:'LMR'}
# Where the easy end of a zone is and where the hard end, for zones whose ways out don't say it by themselves. No hard end: whatever lies furthest from the easy one.
ENDS = {140:([(481,163)],[(265,-16),(-572,-304)]),138:([(812,390)],[(411,-12),(-351,426)]),153:([(-368,-244),(276,-260)],[(-267,679)]),137:([(247,844),(-132,740),(698,392)],[(79,-115)]),
 139:([(724,212)],[(285,-203),(-344,-18),(-478,287)]),155:([(10,582),(223,-235)],['Natalan',"Behemoth's Dominion",(-224,708)]),156:([(119,-760)],[]),399:([(-543,-522),(-232,-638)],[(909,192),(768,514)]),
 397:([(465,895)],[(-844,-653),(-158,728)]),401:([(-613,552)],[]),612:([(-669,-529)],[(851,361)]),814:([(806,276)],[(-496,586),'Mt. Gulg']),815:([(691,-659)],[(385,511),(-511,-213)]),956:([(-30,-827)],[(-335,312),(-730,302)]),
 957:([(196,628)],[(404,-247)]),958:([(-499,637)],[(-488,-692),(-369,-624),(518,-179)]),959:([(-664,728)],[]),961:([(158,126)],[(-531,-222),(809,-244)]),1187:([(659,-453)],[]),1188:([(-284,-850),(759,565)],[(-895,474)]),1191:([(650,747)],[(-293,-861)]),
 614:([(838,-429)],[(514,-870),'Doma Castle']),621:([(-779,-19)],[(745,543)]),622:([(544,700),(-158,868)],[]),1192:([(0,797)],[])}
START = {134:2,148:2,140:2,141:5,135:6,154:6,152:10,145:15,138:11,153:20,137:29,139:31,146:25,155:35,147:44,180:40,156:45,397:50,398:52,399:57,400:54,401:50,402:58,612:60,613:61,614:63,620:61,621:67,622:65,813:70,814:70,815:71,816:72,817:74,818:77,956:80,957:80,958:82,959:83,961:85,960:88,1187:90,1188:90,1189:93,1190:95,1191:97,1192:98}
HINTS = [('R', r'Lake|River|Swim|Marsh|Pond|Fount|Falls|Swamp|Wash|Canal|Creek|Cenote|Spring|Hydro|Mere|Ribbons'),('H', r'Shore|Bay|\bIsle|Cove|Quay|Beach|Reef|Coral|Coast|Salt|Banquet'),('C', r'Crystal|Shard|Mythril|Mines?\b|Conduit|Station|Electr|Quarr'),
 ('M', r'Moon|Grave|Tomb|Lost|Sepulchre|Fog|Dark|Mourn|Corses|Shadow|Sorrow|Hollow|Dead|Mist'),('F', r'Fire|Ember|Burn|Cinder|Hells|Smoulder|Smolder|Searing|Heat|Ash'),('W', r'Snow|Frost|Ice|Slate|Numbing|Biting|Cold'),('G', r'Forest|Grove|Wood|Garden|Fern|Fungus|Thick|Bloom|Bower')]
SKIP = r'Chocobokeep|Summoning Stone|Amarokeep|Docks?$|Guard$|^Gate of|Gate$|Labyrinth Guide|\n|\*|\(|Landing$|Trailhead|Counter|Ward$'
rows = list(csv.DictReader(open(sys.argv[1], encoding='utf-8'))); out = []
def d(a, b): return math.hypot(a[0] - b[0], a[1] - b[1])
for t in START:
    exits, ae, rest = {}, {}, {}
    for r in rows:
        if int(r['territory']) != t: continue
        p = (int(float(r['x'])), int(float(r['z']))); n = r['name'].strip(); k = r['aetheryte']
        (exits if k == '1' else ae if k in '34' else rest).setdefault(p, n)
    ids = {r['zone']: int(r['territory']) for r in rows}; cities = {r['zone'] for r in rows if r['use'] == '0'}
    easy = [p for p, n in exits.items() if n in cities or START.get(ids.get(n), 999) < START[t]]; hard = [p for p, n in exits.items() if n not in cities and 999 > START.get(ids.get(n), 999) >= START[t]]
    if t in ENDS: easy, hard = ENDS[t]; hard = [next(p for p, n in rest.items() if n == h) if isinstance(h, str) else h for h in hard]
    every = list(ae) + list(rest)
    assert easy, t
    if not hard: hard = [max(every, key=lambda p: min(d(p, e) for e in easy))]
    # Areas: the aetherytes first, then whatever stands furthest from those taken, until nobody is more than so far from one.
    areas = dict(ae); pool = {p: n for p, n in rest.items() if not re.search(SKIP, n) and n not in cities and n not in ae.values()}
    while pool:
        p = max(pool, key=lambda q: min((d(q, a) for a in areas), default=999)); gap = min((d(p, a) for a in areas), default=999)
        if gap < 120 or len(areas) >= 20: break
        if pool[p] in areas.values(): del pool[p]; continue
        areas[p] = pool.pop(p)
    s = 'E' + ' '.join(f'{x},{z}' for x, z in easy) + '|H' + ' '.join(f'{x},{z}' for x, z in hard) + '|X' + ' '.join(f'{x},{z}' for x, z in exits) + '|P' + ' '.join(f'{x},{z}' for x, z in rest if (x, z) not in areas)
    for p, n in areas.items():
        g = GROWS[t]; near = lambda c: c in g or c == 'R' and 'H' in g
        kind = next((c for c, w in HINTS if re.search(w, n) and (near(c) or c in 'RHC')), None) or (g + g[0] + g[0] + g[1])[zlib.crc32(f'{t}{n}'.encode()) % (len(g) + 3)]
        s += f"|{'A' if p in ae else 'N'}{p[0]},{p[1]} {kind} {n}"
    out.append(f'        [{t}] = "{s}",')
open(sys.argv[2], 'w', encoding='utf-8').write('''namespace Kithlight.Core;

/// <summary>Where FFXIV's own named places lie in each zone, in yalms, made by tests/WildsTest/land.py. E: the easy end of the zone, H: the hard end, X: the ways out, P: other places a road may lead to.
/// A and N are our areas, with what mostly grows there and FFXIV's English name for them; A has an aetheryte.</summary>
static class Land
{
    public static readonly Dictionary<uint, string> Zones = new()
    {
''' + '\n'.join(out) + '\n    };\n}\n')
print(sum(map(len, out)), 'letters,', sum(o.count('|N') + o.count('|A') for o in out), 'areas; fewest', min((o.count('|N') + o.count('|A'), o[8:14]) for o in out))
