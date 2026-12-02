"""Build deterministic campaign data and replay a booster-free witness for each level.

Writes JSON only; Unity imports it into PetalLevelDataSO assets separately.
Run with Python 3: build_campaign.py <output.json>
"""
import collections
import copy
import heapq
import json
import random
import sys
from pathlib import Path


def same(row):
    return len(row) == 4 and len(set(row)) == 1


def reverse_block(colors, seed, empty_count, complexity):
    """Undo legal pours from a sorted board; its reversed history is the solution."""
    rng = random.Random(seed)
    rows = [[c] * 4 for c in colors] + [[]]
    key = lambda: tuple(tuple(r) for r in rows)
    states, history, seen = [key()], [], {key(): 0}
    best = None
    for turn in range(8000):
        options = []
        for a, source in enumerate(rows):
            if not source:
                continue
            color = source[-1]
            run = 1
            while run < len(source) and source[-run - 1] == color:
                run += 1
            # A forward pour must return onto the same color, or onto an empty row.
            maximum = run if run == len(source) else run - 1
            for b, target in enumerate(rows):
                if a == b:
                    continue
                for count in range(1, min(maximum, 4 - len(target)) + 1):
                    # The actual game pours the whole exposed run up to capacity.
                    if target and target[-1] == color and len(source) != 4:
                        continue
                    # Completing a set retires a branch; never require it again later.
                    if same(target + [color] * count):
                        continue
                    options.append((a, b, count))
        if not options:
            break
        a, b, count = rng.choice(options)
        rows[b].extend(rows[a][-count:])
        del rows[a][-count:]
        state = key()
        # Remove reversible cycles so the witness avoids pointless repeated shuffling.
        if state in seen:
            at = seen[state]
            for old in states[at + 1:]:
                seen.pop(old, None)
            states, history = states[:at + 1], history[:at]
        else:
            history.append((a, b, count))
            seen[state] = len(history)
            states.append(state)
        shape = (sum(not r for r in rows) == empty_count
                 and all(not r or len(r) >= 2 for r in rows)
                 and not any(same(r) for r in rows))
        if len(history) >= len(colors) and shape:
            moves = [(b, a, n) for a, b, n in reversed(history)]
            result = trace_visible(rows, moves)
            if result is not None:
                best = copy.deepcopy(rows), moves, result
                if turn >= complexity * 3 and len(history) >= complexity:
                    return best
    if best is not None:
        return best
    raise ValueError("Could not build a reversible block")


def trace_visible(start, moves):
    """Track which initial flowers leave their branch before it is collected."""
    rows = [[(color, (a, i)) for i, color in enumerate(r)] for a, r in enumerate(start)]
    eligible, collected = set(), []
    for a, b, expected in moves:
        source, target = rows[a], rows[b]
        if source is None or target is None or not source or len(target) == 4:
            return None
        color = source[-1][0]
        if target and target[-1][0] != color:
            return None
        run = 1
        while run < len(source) and source[-run - 1][0] == color:
            run += 1
        count = min(run, 4 - len(target))
        if count != expected:
            return None
        flowers = source[-count:]
        del source[-count:]
        eligible.update(origin for _, origin in flowers if origin[0] == a)
        target.extend(flowers)
        if len(target) == 4 and len({f[0] for f in target}) == 1:
            collected.append(color)
            rows[b] = None
    if any(r for r in rows):
        return None
    return eligible, collected


def solve_mysteries(initial, limit=45000):
    """Search actual mystery rules on small blocks, including retained gray flowers."""
    def canonical(state):
        return tuple(sorted((99,) if row is None else row for row in state))
    def score(state):
        gray = sum(value < 0 for row in state if row for value in row)
        flowers = sum(len(row) for row in state if row)
        runs = sum(sum(row[i] != row[i - 1] for i in range(1, len(row)))
                   for row in state if row)
        return gray * 1.7 + flowers * .9 + runs * .6
    # A negative integer carries the true color of an unrevealed gray flower.
    start = tuple(tuple(-(actual + 1) if visible == 10 else visible + 1
                        for visible, actual in row) for row in initial)
    nodes = [(start, 0, None, None, None)]
    opened = [(score(start), 0, 0)]
    best = {canonical(start): 0}
    while opened and len(best) < limit:
        _, cost, index = heapq.heappop(opened)
        state = nodes[index][0]
        if cost != best.get(canonical(state)):
            continue
        if not any(state):
            moves, pots = [], []
            while nodes[index][2] is not None:
                _, _, parent, move, collected = nodes[index]
                moves.append(move)
                if collected is not None:
                    pots.append(collected)
                index = parent
            return list(reversed(moves)), list(reversed(pots))
        for a, source in enumerate(state):
            if not source:
                continue
            color = source[-1]
            run = 1
            while run < len(source) and source[-run - 1] == color:
                run += 1
            for b, target in enumerate(state):
                if a == b or target is None or len(target) == 4:
                    continue
                if target and target[-1] != color:
                    continue
                # Swapping a wholly visible group between empty rows changes nothing.
                if not target and run == len(source):
                    continue
                count = min(run, 4 - len(target))
                remaining = source[:-count]
                if remaining and remaining[-1] < 0:
                    remaining = remaining[:-1] + (-remaining[-1],)
                arriving = target + (color,) * count
                collected = color - 1 if same(arriving) else None
                changed = list(state)
                changed[a], changed[b] = remaining, None if collected is not None else arriving
                changed = tuple(changed)
                key = canonical(changed)
                if cost + 1 >= best.get(key, 10**9):
                    continue
                best[key] = cost + 1
                nodes.append((changed, cost + 1, index, (a, b, count), collected))
                heapq.heappush(opened, (cost + 1 + score(changed), cost + 1, len(nodes) - 1))
    raise ValueError("Mystery layout exceeded the search budget")


def difficulty(level):
    """Milestones introduce mechanics before increasing their frequency."""
    # İlk beş bölüm temel taşımayı öğretir; yeni mekanikler ayrı eşiklerde açılır.
    early_brush = {11: 1, 12: 1, 14: 2, 16: 1, 18: 2, 20: 2}
    early_empty = level in {1, 4, 6, 9, 12, 15}
    if level <= 2:
        return [2], 2, 0, 0, True
    if level <= 4:
        return [3], 3, 0, 0, True
    if level == 5:
        # Altı dalın ikisi kısmen doludur; tek boş dal ile temel mekanik korunur.
        return [3, 1], 3, 0, 0, True
    if level <= 10:
        # 6–8. bölümlerde sekiz, 9–10. bölümlerde dokuz dal bulunur.
        return [4, 2 if level <= 8 else 3], 4, .65 + (level - 6) * .06, 0, True
    if level <= 15:
        return [4, 3], 5, .84, early_brush.get(level, 0), early_empty
    if level <= 25:
        # 21–25 de bu sırayı sürdürür; önceki kolay düzene ani dönüş yapılmaz.
        return [4, 4], 6, .90, early_brush.get(level, 1 if level % 2 else 2), False
    if level <= 40:
        return [4, 3 + (level >= 34)], 5 + (level >= 36), .45, 1 if level < 34 else 2, True
    if level <= 60:
        return [4 + (level >= 56), 3, 3], 6 + (level >= 51), .60, 2, level < 51
    if level <= 80:
        return [4, 4, 3, 3 + (level >= 76)], 7 + (level >= 71), .78, 3, False
    # Son elli bölümde reklam dalları hariç bir veya iki kullanılabilir boş dal bulunur.
    return [4, 4, 4, 4], 9, .94, 3 if level < 91 else 4, (1 + (level % 3 == 0) if level > 100 else level % 7 == 0)


def hidden_prefix_length(row):
    # Dizinin başı dalın arkasıdır; gizli grup açık uçtan önce kesintisiz kalır.
    count = 0
    while count + 1 < len(row) and row[count] != row[count + 1]:
        count += 1
    return count


def build(level, attempt):
    if level == 3:
        return build_hidden_intro()
    rng = random.Random(20261111 + level * 7919 + attempt * 104729)
    sizes, color_count, gray_rate, brush_count, has_empty = difficulty(level)
    palette = list(range(9))
    rng.shuffle(palette)
    palette = palette[:color_count]
    gate_color = palette[0]
    rows, raw_moves, queue, hidden, block_ids = [], [], [], set(), []
    block_collection_counts = []
    for block, size in enumerate(sizes):
        # Later blocks reuse a gate color; all other colors rotate across the palette.
        rest = [c for c in palette if c != gate_color]
        rng.shuffle(rest)
        colors = [gate_color] + [rest[(block * 2 + i) % len(rest)] for i in range(size - 1)]
        if level >= 81 and block == 0:
            colors[-1] = gate_color
        offset = len(rows)
        initial, moves, (can_hide, pots) = reverse_block(
            colors, rng.randrange(2**31), int(block < int(has_empty)),
            5 + size * 2 + min(12, level // 8))
        rows.extend(initial)
        # Yalnız arkadan başlayan grubu gizleriz; gizli çiçeğin arkasında açık çiçek kalmaz.
        # Komşu gerçek renkler farklı olduğu için açılan çiçek taşınan rengi tekrarlamaz.
        block_hidden = {(a, i) for a, row in enumerate(initial)
                        for i in range(round(hidden_prefix_length(row) * gray_rate))}
        # Erken bölümlerde de üç gri ve bir açık çiçekli tam dallar bulunabilir.
        if (16 <= level <= 25 or level >= 45) and block == 0:
            full = [a for a, row in enumerate(initial) if len(row) == 4
                    and all(row[i] != row[i + 1] for i in range(3))]
            if not full:
                raise ValueError("Need one full three-gray branch")
            triple = rng.choice(full)
            block_hidden.update((triple, i) for i in range(3))
        if block_hidden or level <= 5:
            mystery_rows = [[(10 if (a, i) in block_hidden else c, c)
                             for i, c in enumerate(row)] for a, row in enumerate(initial)]
            moves, pots = solve_mysteries(mystery_rows)
        raw_moves.extend((a + offset, b + offset, n) for a, b, n in moves)
        hidden.update((a + offset, i) for a, i in block_hidden)
        block_ids.extend([block] * len(initial))
        block_collection_counts.append(collections.Counter(queue))
        queue.extend(pots)

    # Brush dependencies are taken from already collected pots, never from locked rows.
    brush_rows = [a for a, block in enumerate(block_ids) if block > 0 and rows[a]]
    rng.shuffle(brush_rows)
    brush_rows.sort(key=lambda a: block_ids[a], reverse=level >= 61)
    brush, secret_brush = {}, {}
    for index, a in enumerate(brush_rows[:brush_count]):
        block = block_ids[a]
        available = block_collection_counts[block]
        # Mix target colors and thresholds so several brushes need not open together.
        alternatives = [c for c, count in available.items() if c != gate_color and count]
        goal_color = alternatives[(level + index) % len(alternatives)] if index % 3 == 2 and alternatives else gate_color
        maximum = available[goal_color]
        threshold = min(maximum, 1 + (level >= 41) + (level >= 76))
        if index > 0:
            threshold = 1 + (level + index) % threshold
        if level >= 61:
            # Renkli hedef mümkün değilse herhangi renk hedefi kullanılır; kilit döngüsü oluşmaz.
            threshold = 3 + (level + index) % 2
            choices = [c for c, total in available.items() if total >= threshold]
            secret_brush[a] = index % 2 == 0 or not choices
            if choices:
                goal_color = choices[(level + index) % len(choices)]
        assert threshold > 0
        brush[a] = [goal_color] * threshold

    # Shuffle branch positions so independent dependencies are interleaved left and right.
    order = list(range(len(rows)))
    rng.shuffle(order)
    old_to_new = {old: new for new, old in enumerate(order)}
    level_rows = []
    for old in order:
        actual = rows[old]
        # Yeni veri şeması hedef rengi ve toplama sayısını ayrı alanlarda saklar.
        goal = brush.get(old, [])
        ordinal = list(brush).index(old) if old in brush else -1
        secret = bool(goal) and secret_brush.get(old, level % 3 != 0 if len(brush) == 1 else ordinal % 2 == 0)
        level_rows.append({
            "isEmptyColumn": not actual,
            "BrushData": {"isHaveBrush": bool(goal), "isSecretFlower": secret,
                          "isAddBranchPanel": False, "brushOpenColors": goal[0] if goal else 0,
                          "flowerCollectionCount": len(goal)},
            "hiddenFlowerTargetColor": 0,
            "hiddenFlowerColorsBottomToTop": actual,
            "flowersLeftToRight": [10 if (old, i) in hidden else c for i, c in enumerate(actual)]})
    # Her erken levelde hem iki hem üç çiçekli dal bulunur; yalnız tam dallar üretilmez.
    if 6 <= level <= 25:
        lengths = {len(row["flowersLeftToRight"]) for row in level_rows}
        assert 2 in lengths and 3 in lengths, "Early levels need both partial branch sizes"
    # Ödüllü dallar opsiyoneldir; ana çözüm bunları açmayı gerektirmez.
    ad_count = (2 if level >= 20 and level % 2 == 0 else 1) if level > 10 else 0
    for _ in range(ad_count):
        level_rows.append({"isEmptyColumn": False,
                           "BrushData": {"isHaveBrush": False, "isSecretFlower": False,
                                         "isAddBranchPanel": True, "brushOpenColors": 0,
                                         "flowerCollectionCount": 0},
                           "hiddenFlowerTargetColor": 0, "hiddenFlowerColorsBottomToTop": [],
                           "flowersLeftToRight": []})
    # Tek/çift indeksler soldaki/sağdaki alanı belirler. Reklam dalları altta kalmaz.
    total = len(level_rows)
    middle = 2 * (total // 4)
    ad_positions = [1, middle] if ad_count == 2 else ([1 if level % 3 else middle] if ad_count else [])
    base_rows = level_rows[:len(rows)]
    ads = iter(level_rows[len(rows):])
    base = iter(enumerate(base_rows))
    arranged, remap = [], {}
    for index in range(total):
        if index in ad_positions:
            arranged.append(next(ads))
        else:
            old, row = next(base)
            remap[old] = index
            arranged.append(row)
    level_rows = arranged
    level_data = {"LevelNumber": level, "ColumnCount": len(rows), "potColors": queue,
                  "LevelData": level_rows}
    level_data["ColumnCount"] = len(level_rows)
    assert len(level_rows) <= 22
    plan = [(remap[old_to_new[a]], remap[old_to_new[b]], n) for a, b, n in raw_moves]
    solution = replay(level_data, plan)
    if level <= 5:
        assert len(solution) <= (4 if level <= 2 or level == 4 else 6), "Opening levels need a short solution"
    else:
        # Altıncı bölümde üç gizli çiçekle başlar; ilk tanıtım bölümlerinde sayı kademeli artar.
        minimum = 3 + (level >= 8) + (level >= 10) if level <= 10 else 3
        assert len(hidden) >= minimum, "Need more hidden flowers after the introduction"
    return {"data": level_data, "solution": solution,
            "stats": {"level": level, "branches": len(level_rows), "pots": len(queue),
                      "flowers": sum(map(len, rows)), "colors": len(set(queue)),
                      "gray": len(hidden), "brush": len(brush),
                      "empty": sum(not r for r in rows), "moves": len(solution),
                      "adBranches": len(level_rows) - len(rows),
                      "secretBrush": sum(r["BrushData"]["isSecretFlower"] for r in level_rows)}}


def build_hidden_intro():
    # Üçüncü bölüm öğreticisinin sabit hamleleriyle iki farklı gizli renk tanıtılır.
    actual = [[3, 5, 5, 7], [5, 3, 3, 7], [7, 7, 3, 5], []]
    rows = []
    for index, colors in enumerate(actual):
        visible = colors.copy()
        if index < 2:
            visible[0] = 10
        rows.append({"isEmptyColumn": not colors,
                     "BrushData": {"isHaveBrush": False, "isSecretFlower": False,
                                   "isAddBranchPanel": False, "brushOpenColors": 0,
                                   "flowerCollectionCount": 0},
                     "hiddenFlowerTargetColor": 0, "hiddenFlowerColorsBottomToTop": colors,
                     "flowersLeftToRight": visible})
    data = {"LevelNumber": 3, "ColumnCount": 4, "potColors": [7, 3, 5], "LevelData": rows}
    plan = [(0, 3, 1), (1, 3, 1), (2, 0, 1), (2, 1, 1),
            (2, 3, 2), (0, 2, 3), (1, 0, 3), (2, 1, 3)]
    solution = replay(data, plan)
    return {"data": data, "solution": solution,
            "stats": {"level": 3, "branches": 4, "pots": 3, "flowers": 12,
                      "colors": 3, "gray": 2, "brush": 0, "empty": 1,
                      "moves": len(solution), "adBranches": 0, "secretBrush": 0}}


def replay(data, plan):
    """Replay actual max-run pours, mystery reveals, two pots, and brush thresholds."""
    rows = [list(zip(row["flowersLeftToRight"], row["hiddenFlowerColorsBottomToTop"]))
            for row in data["LevelData"]]
    brushes = [row["BrushData"] for row in data["LevelData"]]
    counts = collections.Counter()
    queue = collections.deque(data["potColors"])
    active = [queue.popleft() for _ in range(min(2, len(queue)))]
    actual_counts = collections.Counter(c for row in rows for _, c in row)
    assert actual_counts == collections.Counter({c: n * 4 for c, n in collections.Counter(data["potColors"]).items()})
    assert all(not r or r[-1][0] != 10 for r in rows)
    # İlk açık çiçekten sonra gizli çiçek bulunamaz; sağ dalda görsel sıra ters olsa da veri aynı yöndedir.
    for row in rows:
        exposed = False
        for visible, actual in row:
            assert visible != 10 or not exposed, "Hidden flowers must form a rear prefix"
            exposed |= visible != 10
    def unlocked(index):
        brush = brushes[index]
        if brush.get("isAddBranchPanel", False):
            return False
        if not brush["isHaveBrush"]:
            return True
        # Eski kayıtların listelerini de okuyabiliriz; yeni alanlarda herhangi renk desteklenir.
        goal = brush["brushOpenColors"]
        if isinstance(goal, list):
            return sum(counts[c] for c in set(goal)) >= len(goal)
        collected = sum(counts.values()) if brush.get("isSecretFlower", False) else counts[goal]
        return collected >= brush["flowerCollectionCount"]
    solution = []
    for a, b, expected in plan:
        remaining = expected
        # Gray flowers split a formerly contiguous run; repeat legal taps as they reveal.
        while remaining:
            assert rows[a] is not None and rows[b] is not None
            assert unlocked(a) and unlocked(b), "Brush dependency blocks solution"
            source, target = rows[a], rows[b]
            color = source[-1][0]
            assert color != 10 and (not target or target[-1][0] == color)
            run = 1
            while run < len(source) and source[-run - 1][0] == color:
                run += 1
            count = min(run, 4 - len(target))
            assert 0 < count <= remaining
            target.extend(source[-count:])
            del source[-count:]
            if source and source[-1][0] == 10:
                source[-1] = (source[-1][1], source[-1][1])
            remaining -= count
            solution.append({"from": a, "to": b, "count": count})
            if len(target) == 4 and len({f[0] for f in target}) == 1:
                assert color in active, "Solution needs a pot which is not visible"
                index = active.index(color)
                active.pop(index)
                if queue:
                    active.insert(index, queue.popleft())
                counts[color] += 1
                rows[b] = None
    assert not any(rows) and not queue and not active, "Incomplete solution"
    return solution


def main(path):
    levels = []
    signatures = set()
    for number in range(1, 151):
        for attempt in range(200):
            try:
                level = build(number, attempt)
                signature = json.dumps(level["data"]["LevelData"], sort_keys=True)
                if signature in signatures:
                    continue
                signatures.add(signature)
                levels.append(level)
                print(json.dumps(level["stats"]), flush=True)
                break
            except (ValueError, AssertionError, IndexError):
                continue
        else:
            raise RuntimeError("Failed to construct level " + str(number))
    with open(path, "w", encoding="utf-8") as stream:
        json.dump({"version": 4, "levels": levels}, stream, indent=2)
    write_guide(levels, Path(path).with_name("CampaignGuide.md"))
    print("PASS: 150 unique levels and 150 complete booster-free solutions.")


def write_guide(levels, path):
    """Keep the design milestones and verification scope alongside the level assets."""
    lines = ["# Petal Sort: 150 Level Kampanyası", "",
             "Her saksı için aynı renkten tam dört çiçek vardır. Gri çiçeklerin gerçek renkleri de toplama dahildir.",
             "Her dal en fazla dört çiçek taşır. Gri çiçeklerin üzerinde en az bir görünür çiçek vardır.", "",
             "Gizli çiçekler dalın arkasından başlayan kesintisiz bir gruptur; arkalarında açık çiçek bulunmaz.",
             "11. levelden itibaren 1–2 ödüllü reklam dalı bulunur. Bu dallar açılana kadar kullanılamaz ve boş alan sayılmaz.",
             "Secret brush herhangi bir renkte tamamlanan saksıyla ilerler; hedef simgesi Grey Flower sprite'ıdır.", "",
             "Toplam dal sınırı reklam dalları dahil 22'dir: sol ve sağ alanlarda en fazla 11'er dal bulunur.",
             "Reklam dalları sağ üst veya orta sıralardadır; en alt sıraya yerleştirilmez.",
             "Gizli çiçeğin gerçek rengi komşularından farklıdır; özellikle ilk 50 bölümde aynı renk tekrar açılmaz.",
             "101–150: her bölümde reklamla açılan dallardan ayrı 1–2 kullanılabilir boş dal bulunur.", "",
             "- 1–2: 3 dal, 2 renk, bir boş dal; gizli çiçek, reklam dalı ve brush yok.",
             "- 1–3: gerçek kampanya bölümünün üzerinde parmak yönlendirmesi vardır; tamamlanan öğreticiler tekrar gösterilmez.",
             "- 3: 4 dal, 3 renk, bir boş dal ve iki gizli çiçek; sekiz yönlendirilmiş hamleyle çözülür.",
             "- 4: 4 dal, 3 renk, bir boş dal; gizli çiçek, reklam dalı ve brush yok. Dört hamlede çözülebilir.",
             "- 5: 6 dal, 3 renk, bir boş dal ve kısmen dolu dallar; gizli çiçek, reklam dalı ve brush yok.",
             "- 6–8: 8 dal; 9–10: 9 dal. Bir boş dal ve en az 3–5 gizli çiçek; reklam dalı ve brush yok.",
             "- 11–150: her levelde en az üç gizli çiçek vardır.",
             "- 11–15: reklam dalları ve brush mekanikleri başlar; 11, 12 ve 14 dahil seçili levellarda brush bulunur.",
             "- 16–25: 10 dal, yoğun gri renkler ve hiç tam boş dal yok; 16, 18 ve 20 dahil seçili levellarda brush.",
             "- 6–25 arasında kısmen dolu dallar kullanılır; 16–25 arasında üç gri ve bir açık çiçekli dallar bulunabilir.",
             "- 26–40: 9–10 dal; bir veya iki brush, önce ulaşılabilen saksılardan açılır.",
             "- 41–50: 13 dal; daha çok gri ve iki brush.",
             "- 51–60: 13–14 dal; tam boş dal yok, 2–3 çiçekli dallar çalışma alanıdır.",
             "- 61–80: 18–19 dal; üç brush ve yoğun gizli renkler.",
             "- 61–150: brush hedefleri 3–4 tamamlanmış dörtlüdür; renkli hedef veya herhangi renk hedefi kullanılabilir.",
             "- 81–100: 20 dal, 16 saksı, 64 çiçek; son on levelde dört brush.",
             "- 45 ve sonrasında en az bir dört çiçekli dalda üç gri çiçek bulunur.", "",
             "## Çözüm doğrulaması", "",
             "CampaignSolutions.json her levelin başlangıcını ve boostersız çözümünü içerir. from/to sıfır tabanlı dal indeksleridir; count taşınan çiçek sayısıdır.",
             "Çözüm, kapasiteye kadar otomatik grup taşıma, açık uçtaki grinin açılması, iki aktif saksı, dalın toplandıktan sonra kaldırılması ve brush koşullarını denetler.",
             "flowerCollectionCount tamamlanması gereken dörtlü/saksı sayısıdır. isSecretFlower açıkken tüm renkler; kapalıyken brushOpenColors rengi sayılır.",
             "Bütün kayıtlı çözümler reklam dalları kilitli halde doğrulanmıştır; reklam izlemek tamamlamak için zorunlu değildir.",
             "Tablodaki hamle sayısı doğrulanmış yolun uzunluğudur; en kısa çözüm iddiası değildir. Elle asset düzenlenirse kayıtlı çözüm yeniden doğrulanmalıdır.", "",
             "Bu kampanya Level_1–Level_150 dosyalarını kapsar. Tutorial ayrı PetalTutorial.asset olarak kalır; sahnenin test level ayarı bu düzenlemeyle değiştirilmez.",
             "Eski kullanıcı örneği Reference/OriginalLevel_1.asset içinde korunmuştur.", "",
             "## Level tablosu", "",
             "| Level | Toplam dal | Saksı | Renk | Gri | Brush | Herhangi renk brush | Reklam dalı | Boş dal | Çözüm hamlesi |",
             "|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|"]
    for item in levels:
        s = item["stats"]
        lines.append("| " + " | ".join(str(s[k]) for k in
                     ("level", "branches", "pots", "colors", "gray", "brush", "secretBrush", "adBranches", "empty", "moves")) + " |")
    path.write_text("\n".join(lines) + "\n", encoding="utf-8")


if __name__ == "__main__":
    main(sys.argv[1])
