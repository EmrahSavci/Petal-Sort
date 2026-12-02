using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Dal sayısına uygun aralıkla içeriği kendi tarafında dikey olarak ortalar.
public sealed class PetalBranchLayout : MonoBehaviour
{
    [SerializeField, Min(0)] private float crowdedSpacing = 20f;
    [SerializeField, Min(0)] private float sparseSpacing = 100f;
    [SerializeField, Range(0f, .1f)] private float growthPerBranch = .035f;
    [SerializeField, Range(1f, 1.3f)] private float maximumScale = 1.15f;
    [SerializeField, Min(0)] private float centerGap = 48f;

    private sealed class Area
    {
        public RectTransform rect;
        public VerticalLayoutGroup group;
        public float maximumHeight, parentHeight;
        public int initialCount, lastCount = -1;
        public readonly List<RectTransform> rows = new List<RectTransform>();
        public readonly Dictionary<RectTransform, Vector3> scales = new Dictionary<RectTransform, Vector3>();
    }

    private Area[] areas;
    private Vector2 lastSize;

    // 3–6 dalda en fazla 100; 7–10 dalda kademeli azalma; 11 dalda en fazla 20.
    private float MaximumSpacing(int count) => Mathf.Lerp(sparseSpacing, crowdedSpacing,
        Mathf.InverseLerp(6f, 11f, count));

    public void Initialize(Transform[] parents)
    {
        areas = new Area[parents.Length];
        for (int i = 0; i < parents.Length; i++)
        {
            var rect = (RectTransform)parents[i];
            areas[i] = new Area { rect = rect, group = rect.GetComponent<VerticalLayoutGroup>(),
                maximumHeight = rect.rect.height, parentHeight = ((RectTransform)rect.parent).rect.height };
        }
    }

    public void ResetForLevel()
    {
        if (areas == null) return;
        foreach (var area in areas)
        {
            area.scales.Clear();
            area.initialCount = 0;
            area.lastCount = -1;
        }
        Refresh();
    }

    private void LateUpdate()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (areas == null || areas.Length == 0) return;
        // Başka dal tamamlanıp kaybolsa bile devam eden uçuşların hedef slotları sabit kalır.
        bool moving = FlowerClickMoveController.Instance != null && FlowerClickMoveController.Instance.IsAnimating;
        foreach (var area in areas) area.group.enabled = !moving;
        if (moving) return;
        var size = ((RectTransform)areas[0].rect.parent).rect.size;
        bool changed = size != lastSize;
        foreach (var area in areas)
        {
            area.rows.Clear();
            foreach (Transform child in area.rect)
            {
                // Kapanan dalın fade animasyonu bitince inactive olması da sayıyı günceller.
                if (!child.gameObject.activeSelf || child.GetComponent<Branch>() == null) continue;
                var row = (RectTransform)child;
                area.rows.Add(row);
                if (!area.scales.ContainsKey(row)) area.scales[row] = row.localScale;
            }
            changed |= area.rows.Count != area.lastCount;
        }
        if (!changed) return;
        lastSize = size;
        foreach (var area in areas)
        {
            var group = area.group;
            group.childControlWidth = group.childControlHeight = false;
            group.childForceExpandWidth = group.childForceExpandHeight = false;
            group.childScaleWidth = group.childScaleHeight = true;
            int count = area.rows.Count;
            area.initialCount = Mathf.Max(area.initialCount, count);
            float baseHeight = 0f;
            foreach (var row in area.rows) baseHeight = Mathf.Max(baseHeight, row.rect.height * area.scales[row].y);
            float available = area.maximumHeight * size.y / Mathf.Max(1f, area.parentHeight);
            float padding = group.padding.vertical;
            // Yoğun level ilk yüklendiğinde bütün dalları ayrılan yüksekliğe sığdırırız.
            float startScale = Mathf.Min(1f, (available - padding - MaximumSpacing(area.initialCount) * Mathf.Max(0, area.initialCount - 1))
                / Mathf.Max(1f, baseHeight * area.initialCount));
            float scale = Mathf.Min(maximumScale, Mathf.Max(.1f, startScale)
                * (1f + growthPerBranch * (area.initialCount - count)));
            foreach (var row in area.rows)
            {
                // Karşı alanın merkezine göre ortak sınır kullanılır; iki taraf da büyüse çakışmaz.
                float safeScale = scale;
                foreach (var other in areas)
                {
                    if (other == area) continue;
                    float distance = Mathf.Abs(area.rect.TransformPoint(area.rect.rect.center).x
                        - other.rect.TransformPoint(other.rect.rect.center).x);
                    float gap = centerGap * Mathf.Abs(area.rect.parent.lossyScale.x);
                    float width = row.rect.width * Mathf.Abs(area.rect.lossyScale.x * area.scales[row].x);
                    safeScale = Mathf.Min(safeScale, Mathf.Max(.1f, (distance - gap) / Mathf.Max(1f, width)));
                }
                row.localScale = area.scales[row] * safeScale;
            }
            float contentHeight = 0f;
            foreach (var row in area.rows) contentHeight += row.rect.height * Mathf.Abs(row.localScale.y);
            // Büyüyen dallar ayrılan yüksekliği aşacaksa yalnızca aralığı azaltırız.
            float spacing = MaximumSpacing(count);
            // Yoğun dizilimlerde de dal kaldırıldıkça parent bir miktar küçülmeye devam eder.
            float fitHeight = available - crowdedSpacing * Mathf.Max(0, area.initialCount - count);
            if (count > 1) spacing = Mathf.Min(spacing, Mathf.Max(0f, (fitHeight - padding - contentHeight) / (count - 1)));
            group.spacing = spacing;
            float height = padding + contentHeight + spacing * Mathf.Max(0, count - 1);
            // X konumunu koruruz; dal sayısı ne olursa olsun Y merkezi ekranın merkezidir.
            var anchorMin = area.rect.anchorMin;
            var anchorMax = area.rect.anchorMax;
            var pivot = area.rect.pivot;
            anchorMin.y = anchorMax.y = pivot.y = .5f;
            area.rect.anchorMin = anchorMin;
            area.rect.anchorMax = anchorMax;
            area.rect.pivot = pivot;
            var parent = (RectTransform)area.rect.parent;
            float centerY = parent.rect.center.y;
            var canvas = area.rect.GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                var screen = (RectTransform)canvas.rootCanvas.transform;
                centerY = parent.InverseTransformPoint(screen.TransformPoint(screen.rect.center)).y;
            }
            area.rect.anchoredPosition = new Vector2(area.rect.anchoredPosition.x, centerY - parent.rect.center.y);
            group.childAlignment = TextAnchor.MiddleCenter;
            area.rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
            area.lastCount = count;
            LayoutRebuilder.ForceRebuildLayoutImmediate(area.rect);
        }
    }
}
