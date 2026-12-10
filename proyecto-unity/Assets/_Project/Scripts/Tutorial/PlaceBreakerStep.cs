using UnityEngine;

public class PlaceBreakerStep : TutorialStep
{
    [SerializeField] private DinRail rail;
    [SerializeField] private Breaker target;
    [SerializeField] private int expectedSlotIndex;
    private PulsingHighlight highlight;

    private void Awake()
    {
        ValidateReferences();
        highlight = target.GetComponent<PulsingHighlight>();
    }

    public override void Enter()
    {
        rail.BreakerInserted += OnBreakerInserted;
        highlight.enabled = true;
        bool isAlreadyPlaced = rail.GetBreakerAt(expectedSlotIndex) == target;
        if (isAlreadyPlaced)
        {
            target.Lock();
            Complete();
        }
    }

    public override void Exit()
    {
        rail.BreakerInserted -= OnBreakerInserted;
        highlight.enabled = false;
    }

    private void OnBreakerInserted(Breaker breaker, int slotIndex)
    {
        bool isExpectedBreaker = breaker == target;
        if (!isExpectedBreaker) return;
        bool isCorrectSlot = slotIndex == expectedSlotIndex;
        if (!isCorrectSlot)
        {
            ReportMistake("Los interruptores van de izquierda a derecha: ICP, IGA, ID y magnetotérmico.");
            return;
        }
        target.Lock();
        Complete();
    }

    private void ValidateReferences()
    {
        if (!rail) Debug.LogError($"{name}: DinRail {nameof(rail)} is not assigned", this);
        if (!target) Debug.LogError($"{name}: Breaker {nameof(target)} is not assigned", this);
    }
}