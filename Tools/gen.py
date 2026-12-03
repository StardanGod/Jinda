#!/usr/bin/env python3
"""Arrow Plus level generator. Usage: python3 gen.py [N=1000] [outdir]
Deterministic: fixed seeds -> identical boards every run.
Construction guarantees solvability (each new arrow's exit lane is free of all
previously placed arrows, so reverse placement order is a valid solve order);
verify.py re-checks every board independently."""
import sys, json, csv, random, os
GEN_VERSION = 2  # cells stored flat [r,c,r,c,...] for Unity JsonUtility
N = int(sys.argv[1]) if len(sys.argv) > 1 else 1000
OUT = sys.argv[2] if len(sys.argv) > 2 else "."
DIRS = {"U": (-1, 0), "D": (1, 0), "L": (0, -1), "R": (0, 1)}
MAXGRID = 16
WAVE = [0.00, 0.03, 0.06, 0.09, 0.12, 0.15, 0.20, 0.00, 0.22, 0.30]  # pos 8 = breather

def params(lv):
    t = (lv - 1) / max(1, N - 1)
    pos = (lv - 1) % 10
    base = min(1.0, 0.03 + 0.74 * t ** 1.15)
    score = max(0.0, min(1.0, base + WAVE[pos] * (0.6 + 0.6 * t)))
    if pos == 7:  # breather: easier than wave neighbours
        score = max(0.0, score - 0.06)
    grid = max(5, min(MAXGRID, round(5 + (MAXGRID - 5) * t ** 0.9 + (0.6 if pos in (6, 8, 9) else 0))))
    if lv <= 10:
        arrows = 2 + round((lv - 1) * 6 / 9)
        fill = None
    else:
        fill = 0.40 + 0.28 * score
        avg_len = 2.0 + 3.0 * t
        arrows = max(8, round(fill * grid * grid / avg_len))
        arrows = int(arrows * 1.0)
    colours = 1 if lv < 40 else 2 if lv < 120 else 3 if lv < 300 else 4 if lv < 600 else 5
    tier = None
    maxlen = 2 + int(3 * t) + (1 if score > .5 else 0)
    return dict(level=lv, grid=grid, arrows=arrows, colours=colours, tier=tier,
                score=round(score, 4), wave_pos=pos + 1, maxlen=min(maxlen, 6), fill=fill)

def lane(r, c, d, n):
    dr, dc = DIRS[d]; out = []
    r += dr; c += dc
    while 0 <= r < n and 0 <= c < n:
        out.append((r, c)); r += dr; c += dc
    return out

def candidate(rnd, p, n, occ):
    L = rnd.randint(1, p["maxlen"])
    r, c = rnd.randrange(n), rnd.randrange(n)
    if (r, c) in occ: return None
    path = [(r, c)]; last = None
    for _ in range(L - 1):
        opts = []
        for d, (dr, dc) in DIRS.items():
            q = (path[-1][0] + dr, path[-1][1] + dc)
            if 0 <= q[0] < n and 0 <= q[1] < n and q not in occ and q not in path:
                opts.append((d, q))
        if not opts: break
        if last and rnd.random() < 0.6:
            same = [o for o in opts if o[0] == last]
            if same: opts = same
        last, q = rnd.choice(opts); path.append(q)
    head = rnd.choice("UDLR") if len(path) == 1 else last
    ln = lane(path[-1][0], path[-1][1], head, n)
    if any(q in occ or q in path for q in ln): return None
    hits = len({occ[q] for q in ln if q in occ})
    return path, head, hits

def build(p, seed):
    rnd = random.Random(seed); n = p["grid"]
    occ = {}; arrows = []; cells = 0
    want_fill = p["fill"]
    tries = 0
    prefer = 1 + int(3 * p["score"])  # more blockers wanted on harder levels
    while tries < 60000:
        if want_fill is None:
            if len(arrows) >= p["arrows"]: break
        elif cells >= want_fill * n * n or len(arrows) >= p["arrows"] * 3: break
        tries += 1
        best = None
        for _ in range(6):
            cd = candidate(rnd, p, n, occ)
            if cd and (best is None or abs(cd[2] - prefer) < abs(best[2] - prefer)): best = cd
        if not best: continue
        path, head, _ = best
        idx = len(arrows)
        arrows.append({"id": idx, "cells": path, "dir": head, "colour": rnd.randrange(p["colours"])})
        for q in path: occ[q] = idx
        cells += len(path)
    return arrows

def depth_of(n, arrows):
    occ = {q: a["id"] for a in arrows for q in a["cells"]}
    blockers = {}
    for a in arrows:
        hr, hc = a["cells"][-1]
        blockers[a["id"]] = {occ[q] for q in lane(hr, hc, a["dir"], n) if q in occ}
    memo = {}
    def d(i):
        if i not in memo:
            memo[i] = 1 + max((d(j) for j in blockers[i]), default=0)
        return memo[i]
    return max((d(i) for i in blockers), default=0), sum(len(b) for b in blockers.values())

def assign_tiers():
    order = sorted(range(1, N + 1), key=lambda l: (params(l)["score"], l))
    cuts = [(0.06, "Easy"), (0.32, "Normal"), (0.64, "Hard"), (0.88, "Super Hard"), (1.01, "Extreme")]
    out = {}
    for rank, l in enumerate(order):
        f = rank / N
        out[l] = next(name for c, name in cuts if f < c)
    return [out[l] for l in range(1, N + 1)]

TIERS = None

def main():
    global TIERS
    TIERS = assign_tiers()
    os.makedirs(OUT, exist_ok=True)
    specs, boards = [], []
    for lv in range(1, N + 1):
        p = params(lv)
        best = None
        for attempt in range(8):
            arrows = build(p, 7919 * lv + 13 + attempt)
            if best is None or len(arrows) > len(best): best = arrows
            if len(arrows) >= p["arrows"]: break
        arrows = best
        n = p["grid"]
        depth, blocks = depth_of(n, arrows)
        cells = sum(len(a["cells"]) for a in arrows)
        specs.append(dict(level=lv, tier=TIERS[lv - 1], score=p["score"], grid=n, arrows=len(arrows),
                          target_arrows=p["arrows"], fill=round(cells / (n * n), 3), colours=p["colours"],
                          wave_pos=p["wave_pos"], chain_depth=depth, block_links=blocks, lives=5))
        boards.append({"level": lv, "grid": n, "arrows": [
            {"id": a["id"], "cells": [v for q in a["cells"] for v in q], "dir": a["dir"], "colour": a["colour"]}
            for a in arrows]})
    with open(os.path.join(OUT, "levels_boards.json"), "w") as f:
        json.dump({"version": GEN_VERSION, "levels": boards}, f, separators=(",", ":"))
    with open(os.path.join(OUT, "levels_specs.csv"), "w", newline="") as f:
        w = csv.DictWriter(f, fieldnames=list(specs[0].keys())); w.writeheader(); w.writerows(specs)
    print("wrote", len(boards), "levels to", OUT)

if __name__ == "__main__":
    main()
