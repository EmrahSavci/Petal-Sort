using System.Collections;
using System.Linq;
using UnityEngine;

// Aynı el ve dokunma katmanını kullanır; sahneye ikinci bir öğretici objesi eklenmez.
public sealed partial class FirstGameTutorial
{
    private const string HiddenKey = "Tutorial.HiddenFlower.Completed";
    private static string BrushKey(bool anyColor) => "Tutorial.Brush." + (anyColor ? "AnyColor" : "Color") + ".Completed";
    private static string BoosterKey(BoosterBase b) => "Tutorial.Booster." + b.boosterDataKey + ".Completed";
    private static bool Done(string key) => PlayerPrefs.GetInt(key, 0) == 1;
    private static void Complete(string key) { PlayerPrefs.SetInt(key, 1); PlayerPrefs.Save(); }
    private BoosterBase demoBooster;
    private int demoStock;

    private IEnumerator ContextLessons(int level)
    {
        // Booster stokları ve sahnedeki Start metotları hazır olmadan örnek başlatılmaz.
        yield return null;
        var boosters = FindObjectsByType<BoosterBase>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
            .OrderBy(b => b.boosterOpenLevelIndex).ToArray();
        Branch shownBrush = null;
        int shownBrushCount = 0;
        bool hiddenIntroduced = false;
        while (!levelEnded)
        {
            yield return null;
            if (IsActive || movement.IsAnimating || movement.isMixActive || movement.isCutActive || potManager.PotList.Count == 0) continue;
            if (level >= 3 && !Done(HiddenKey))
            {
                if (!hiddenIntroduced && loader.ActiveColumns.Any(b => b != null && b.Flowers.Any(f => f.colorId == FlowerColorId.Gray)))
                {
                    hiddenIntroduced = true;
                    yield return Message("Hidden colors appear when you move the flowers in front of them.");
                }
                // Uzun bir çözümü zorlamayız; gizli çiçeği açacak tek hamle mümkün olunca gösteririz.
                if (FindMove(out var source, out var target, reveal: true))
                {
                    yield return TeachMove(source, target);
                    Complete(HiddenKey);
                    GameData.CompleteLevelTutorial(3);
                    yield return Message("Hidden color revealed! Now keep sorting.");
                }
            }
            if (levelEnded) break;
            // Oyuncu örneği kendisi yaptıysa da aynı ilerlemeyi tanır, dersi tekrar göstermeyiz.
            if (shownBrush != null && shownBrush.BrushCollectionsRemaining < shownBrushCount
                && !Done(BrushKey(shownBrush.BrushRequirement.isSecretFlower)))
            {
                Complete(BrushKey(shownBrush.BrushRequirement.isSecretFlower));
                yield return Message("Good match! Each completed pot reduces the brush counter.");
            }
            var brush = loader.ActiveColumns.FirstOrDefault(b => b != null && b.IsHaveBrush && !Done(BrushKey(b.BrushRequirement.isSecretFlower)));
            if (brush != null)
            {
                var requirement = brush.BrushRequirement;
                if (shownBrush != brush)
                {
                    shownBrush = brush;
                    shownBrushCount = brush.BrushCollectionsRemaining;
                    string color = requirement.isSecretFlower ? "any color" : requirement.brushOpenColors.ToString().ToLowerInvariant();
                    yield return Point(brush.transform,
                        "Collect " + brush.BrushCollectionsRemaining + " sets of four in " + color + " to clear this brush. Tap to try!",
                        () => { }, (RectTransform)brush.transform);
                    HidePrompt();
                }
                // Örnekte gerçek saksı dolunca sayaç da gerçek oyun olayıyla azalır.
                FlowerColorId? colorFilter = requirement.isSecretFlower ? (FlowerColorId?)null : requirement.brushOpenColors;
                if (FindMove(out var source, out var target, color: colorFilter, matchOnly: true))
                {
                    int remaining = brush.BrushCollectionsRemaining;
                    yield return TeachMove(source, target);
                    if (brush != null && brush.BrushCollectionsRemaining < remaining)
                    {
                        Complete(BrushKey(requirement.isSecretFlower));
                        yield return Message(brush.IsHaveBrush
                            ? "The counter went down! Keep collecting to clear the brush."
                            : "Brush cleared! You can use these flowers now.");
                    }
                    continue;
                }
            }
            var booster = boosters.FirstOrDefault(b => level >= b.boosterOpenLevelIndex && !Done(BoosterKey(b))
                && b.boosterCount > 0 && CanTeachBooster(b));
            if (booster != null)
            {
                yield return TeachBooster(booster);
                continue;
            }
            // İkinci bölüm serbesttir; sekiz saniye beklenirse eli gösterir, dokununca anında kaldırırız.
            if (level == 2 && Time.unscaledTime - lastInput >= idleHintDelay
                && FindMove(out var hintSource, out var hintTarget))
            {
                ShowPrompt(hintSource.GetTopFlower().transform, "Try moving this group...", false);
                yield return new WaitForSecondsRealtime(1.5f);
                if (passiveHint && !levelEnded && hintTarget != null)
                {
                    ShowPrompt(hintTarget.FlowerContainer, "...onto this branch", false);
                    yield return new WaitForSecondsRealtime(1.5f);
                }
                HidePrompt();
            }
        }
    }
    private bool FindMove(out Branch source, out Branch target, bool reveal = false,
        FlowerColorId? color = null, bool matchOnly = false, bool undoable = false)
    {
        source = target = null;
        int best = -1;
        foreach (var a in loader.ActiveColumns.Where(Available))
        {
            var top = a.GetTopFlower();
            if (top == null || top.IsMoveLocked || (color.HasValue && top.colorId != color.Value)) continue;
            var group = a.GetSelectedGroupFromTopFlower(top);
            if (group == null || group.Count == 0 || (reveal && !HasHiddenBelowGroup(a))) continue;
            foreach (var b in loader.ActiveColumns.Where(Available))
            {
                if (a == b) continue;
                int count = b.GetAcceptableMoveCount(group);
                if (count <= 0) continue;
                bool pure = b.Flowers.All(f => f.colorId == top.colorId);
                bool fills = pure && b.FlowerCount + count == b.Capacity;
                if (undoable && (fills || HasHiddenBelowGroup(a))) continue;
                if (matchOnly && (b.FlowerCount == 0 || !pure
                    || (b.FlowerCount < group.Count && !fills) || potManager.GetCompletedPot(top.colorId) == null)) continue;
                // Aynı renkleri büyütmek, boş bir dalı gereksiz yere doldurmaktan önce gelir.
                int score = (fills ? 100 : 0) + (b.FlowerCount > 0 ? 20 : 0) + b.FlowerCount * 4 + count;
                if (score <= best) continue;
                best = score; source = a; target = b;
            }
        }
        return source != null;
    }
    private Branch EmptyBranch() => loader.ActiveColumns.FirstOrDefault(b => Available(b) && b.FlowerCount == 0);
    private Branch MixBranch() => loader.ActiveColumns.FirstOrDefault(b => Available(b) && b.FlowerCount > 1
        && !b.GetTopFlower().IsMoveLocked && b.Flowers.Select(f => f.colorId).Distinct().Count() > 1);
    private PetalFlower CutFlower() => loader.ActiveColumns.Where(Available)
        .SelectMany(b => b.Flowers.Skip(1).Where(f => b.GetCutGroupFromFlower(f) is var group
            && group != null && group.Count > 0 && group.All(item => item.colorId != FlowerColorId.Gray))).FirstOrDefault();
    private bool CanTeachBooster(BoosterBase b)
    {
        if (b is BoosterBackMove) return FindMove(out _, out _, undoable: true);
        if (b is MixBooster) return MixBranch() != null;
        if (b is BoosterAddColumn) return loader.CanAddExtraColumn;
        if (b is BoosterCutColumn) return EmptyBranch() != null && CutFlower() != null;
        return false;
    }
    private IEnumerator TeachBooster(BoosterBase b)
    {
        demoBooster = b; demoStock = b.boosterCount;
        if (b is BoosterBackMove)
        {
            FindMove(out var source, out var target, undoable: true);
            yield return TeachMove(source, target);
            movement.RefreshUndoState();
        }
        b.BoosterData();
        string message = b is BoosterBackMove ? "Tap Undo to bring the last group back"
            : b is MixBooster ? "Tap Mix to reverse the flowers on a branch"
            : b is BoosterCutColumn ? "Tap the scissors to move a group from inside a branch"
            : "Tap Add Branch to create an empty space";
        yield return Point(b.boosterButton.transform, message, () => b.boosterButton.onClick.Invoke(),
            b.boosterButton.GetComponent<RectTransform>());
        if (b is MixBooster)
        {
            var branch = MixBranch();
            yield return Point(branch.GetTopFlower().transform, "Tap this branch to mix its flowers",
                () => movement.OnFlowerClicked(branch.GetTopFlower()));
            Waiting("Watch the flowers swap places!");
            yield return new WaitUntil(() => branch == null || !branch.IsBusy);
        }
        else if (b is BoosterCutColumn)
        {
            var flower = CutFlower();
            var empty = EmptyBranch();
            yield return Point(flower.transform, "Select the group you want to cut",
                () => movement.OnFlowerClicked(flower));
            yield return Point(empty.FlowerContainer, "Send the cut group to the empty branch",
                () => movement.OnColumnClicked(empty), (RectTransform)empty.transform);
        }
        Waiting("Great! Use this booster whenever you need help.");
        yield return new WaitUntil(() => !movement.IsAnimating);
        // Yalnızca gerçekten bir hak harcanmışsa tanıtım tamamlandı sayılır.
        if (b.boosterCount < demoStock) Complete(BoosterKey(b));
        demoBooster = null;
        yield return new WaitForSecondsRealtime(1.2f);
        HidePrompt();
    }
    private void RefundUnfinishedDemo()
    {
        // Menüye dönülürse yarım kalan örnek için tüketilen tek hakkı geri veririz.
        if (demoBooster.boosterCount < demoStock)
        {
            demoBooster.boosterCount++;
            PlayerPrefs.SetInt(demoBooster.boosterDataKey, demoBooster.boosterCount);
            PlayerPrefs.Save();
        }
        if (demoBooster is MixBooster mix) mix.CloseMixBooster();
        if (demoBooster is BoosterCutColumn cut) cut.CloseCutBooster();
        demoBooster = null;
    }
}
