using System;
using UnityEngine;

// Lamp that lights up only when it is powered (by the tutorial) AND its switch is on.
// It knows nothing about the circuit: deciding when it gets power is the tutorial's job.
public class Lamp : MonoBehaviour
{
    [SerializeField] private Lever lightSwitch;
    [SerializeField] private Renderer bulbRenderer;
    [SerializeField] private Material offMaterial;
    [SerializeField] private Material onMaterial;
    [SerializeField] private Light bulbLight;

    public bool IsPowered { get; private set; }
    public bool IsLit { get; private set; }

    public event Action<Lamp, bool> LitChanged;

    private void Awake() => ValidateReferences();

    private void Start() => ApplyVisuals(false);

    private void OnEnable()
    {
        if (lightSwitch) lightSwitch.StateChanged += OnSwitchChanged;
    }

    private void OnDisable()
    {
        if (lightSwitch) lightSwitch.StateChanged -= OnSwitchChanged;
    }

    [ContextMenu("Power")]
    public void Power() => SetPowered(true);

    [ContextMenu("Unpower")]
    public void Unpower() => SetPowered(false);

    private void SetPowered(bool isPowered)
    {
        if (isPowered == IsPowered) return;

        IsPowered = isPowered;
        Debug.Log($"{name}: {(isPowered ? "powered" : "unpowered")}", this);
        RefreshLight();
    }

    private void OnSwitchChanged(Lever lever, bool isOn) => RefreshLight();

    private void RefreshLight()
    {
        bool shouldBeLit = IsPowered && lightSwitch && lightSwitch.IsOn;
        if (shouldBeLit == IsLit) return;

        IsLit = shouldBeLit;
        ApplyVisuals(IsLit);
        Debug.Log($"{name}: light {(IsLit ? "ON" : "OFF")}", this);
        LitChanged?.Invoke(this, IsLit);
    }

    private void ApplyVisuals(bool isLit)
    {
        // sharedMaterial: swaps the reference without creating a hidden material copy.
        if (bulbRenderer) bulbRenderer.sharedMaterial = isLit ? onMaterial : offMaterial;
        if (bulbLight) bulbLight.enabled = isLit;
    }

    private void ValidateReferences()
    {
        if (!lightSwitch) Debug.LogError($"{name}: {nameof(lightSwitch)} is not assigned", this);
        if (!bulbRenderer) Debug.LogError($"{name}: {nameof(bulbRenderer)} is not assigned", this);
        if (!offMaterial) Debug.LogError($"{name}: {nameof(offMaterial)} is not assigned", this);
        if (!onMaterial) Debug.LogError($"{name}: {nameof(onMaterial)} is not assigned", this);
        if (!bulbLight) Debug.LogError($"{name}: {nameof(bulbLight)} is not assigned", this);
    }
}