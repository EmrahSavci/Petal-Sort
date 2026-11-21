
using UnityEngine;

public enum FlowerVisualState
{
    Idle,
    Sleep,
    Selected
}

public class FlowerAmbientAnimation : MonoBehaviour
{
    [Header("Animation Target")]
    [SerializeField] private Transform visualPivot;

    [Header("Idle")]
    [SerializeField] private float idleAngle = 2.5f;
    [SerializeField] private float idleDuration = 2.8f;

    [Header("Sleep")]
    [SerializeField] private float breathAmountX = 0.01f;
    [SerializeField] private float breathAmountY = 0.03f;
    [SerializeField] private float sleepDuration = 3f;

    [Header("Selected")]
    [SerializeField] private float selectedAngle = 5f;
    [SerializeField] private float selectedDuration = 0.9f;

    [Header("Current State")]
    public FlowerVisualState currentState;

    private Quaternion initialRotation;
    private Vector3 initialScale;
    private int tweenId = -1;

    private void Awake()
    {
        if (visualPivot == null)
        {
            Debug.LogError("FlowerVisualPivot atanmamış!", this);
            enabled = false;
            return;
        }

        initialRotation = visualPivot.localRotation;
        initialScale = visualPivot.localScale;
    }

    private void OnEnable()
    {
        if (visualPivot != null)
            StartAnimation();
    }

    public void ChangeState(FlowerVisualState newState)
    {
        currentState = newState;

        if (!isActiveAndEnabled)
            return;

        StopAnimation();
        StartAnimation();
    }

    private void StartAnimation()
    {
        float duration = currentState switch
        {
            FlowerVisualState.Idle => idleDuration,
            FlowerVisualState.Sleep => sleepDuration,
            FlowerVisualState.Selected => selectedDuration,
            _ => idleDuration
        };

        // 0-360 derece faz döngüsü.
        // Sinüs sayesinde animasyon kesintisiz tekrar eder.
        float randomPhase = Random.Range(0f, Mathf.PI * 2f);

        tweenId = LeanTween.value(
            gameObject,
            randomPhase,
            randomPhase + Mathf.PI * 2f,
            Mathf.Max(0.1f, duration)
        )
                    .setEase(LeanTweenType.linear)
            .setLoopClamp()
            .setOnUpdate(AnimateFlower)
            .id;
    }

    private void AnimateFlower(float phase)
    {
        float wave = Mathf.Sin(phase);

        switch (currentState)
        {
            case FlowerVisualState.Idle:
                // Hafif sağ-sol sallanma
                RotateFlower(wave * idleAngle);
                break;

            case FlowerVisualState.Sleep:
                // Yavaş nefes alma-verme
                visualPivot.localScale = new Vector3(
                    initialScale.x * (1f + wave * breathAmountX),
                    initialScale.y * (1f + wave * breathAmountY),
                    initialScale.z
                );
                break;

            case FlowerVisualState.Selected:
                // Daha hızlı ve geniş sallanma
                RotateFlower(wave * selectedAngle);
                break;
        }
    }

    private void RotateFlower(float angle)
    {
        visualPivot.localRotation =
            initialRotation * Quaternion.Euler(0f, 0f, angle);
    }

    private void StopAnimation()
    {
        if (tweenId >= 0)
        {
            LeanTween.cancel(tweenId);
            tweenId = -1;
        }

        if (visualPivot != null)
        {
            visualPivot.localRotation = initialRotation;
            visualPivot.localScale = initialScale;
        }
    }

    private void OnDisable()
    {
        StopAnimation();
    }
}
