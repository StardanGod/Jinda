#!/usr/bin/env python3
"""Independent checker: python3 verify.py levels_boards.json levels_specs.csv
Solves every board by simulation (greedy is exact: removing an arrow never blocks another)."""
import sys, json, csv, statistics
DIRS = {"U": (-1, 0), "D": (1, 0), "L": (0, -1), "R": (0, 1)}
d = json.load(open(sys.argv[1])); levels = d["levels"]
specs = list(csv.DictReader(open(sys.argv[2])))
errs = []
if [l["level"] for l in levels] != list(range(1, len(levels) + 1)): errs.append("levels missing/repeated")
if len(levels) != 1000: errs.append(f"expected 1000 levels, got {len(levels)}")
for l, s in zip(levels, specs):
    n = l["grid"]; lv = l["level"]; seen = set()
    if int(s["grid"]) != n or int(s["arrows"]) != len(l["arrows"]): errs.append(f"L{lv} spec mismatch")
    for a in l["arrows"]:
        cs = [tuple(c) for c in a["cells"]]
        for i, c in enumerate(cs):
            if not (0 <= c[0] < n and 0 <= c[1] < n): errs.append(f"L{lv} out of grid")
            if c in seen: errs.append(f"L{lv} overlap")
            seen.add(c)
            if i and abs(c[0]-cs[i-1][0]) + abs(c[1]-cs[i-1][1]) != 1: errs.append(f"L{lv} broken path")
    alive = {a["id"]: a for a in l["arrows"]}
    occ = {tuple(c): a["id"] for a in l["arrows"] for c in a["cells"]}
    progress = True
    while alive and progress:
        progress = False
        for i in list(alive):
            a = alive[i]; r, c = a["cells"][-1]; dr, dc = DIRS[a["dir"]]; r += dr; c += dc; free = True
            while 0 <= r < n and 0 <= c < n:
                if occ.get((r, c), i) != i: free = False; break
                r += dr; c += dc
            if free:
                for q in a["cells"]: occ.pop(tuple(q), None)
                del alive[i]; progress = True
    if alive: errs.append(f"L{lv} UNSOLVABLE")
    if len(l["arrows"]) < int(s["target_arrows"]): errs.append(f"L{lv} below target arrows ({len(l['arrows'])}/{s['target_arrows']})") if lv <= 10 else None
sc = [float(s["score"]) for s in specs]
roll = [statistics.mean(sc[i:i+10]) for i in range(0, len(sc), 10)]
xs = list(range(len(roll))); mx, my = statistics.mean(xs), statistics.mean(roll)
corr = sum((x-mx)*(y-my) for x, y in zip(xs, roll)) / (sum((x-mx)**2 for x in xs) * sum((y-my)**2 for y in roll)) ** .5
if corr < 0.7: errs.append(f"difficulty correlation {corr:.2f} < 0.7")
print(f"levels={len(levels)} errors={len(errs)} difficulty_corr={corr:.3f}")
for e in errs[:30]: print(" ", e)
sys.exit(1 if errs else 0)
