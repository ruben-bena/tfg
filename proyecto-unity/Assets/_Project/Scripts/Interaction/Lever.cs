using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable))]
public class Lever : MonoBehaviour
{
    private static readonly int IsOnParameterId = Animator.StringToHash("IsOn");
    private static readonly int OnStateId = Animator.StringToHash("On");
    private static readonly int OffStateId = Animator.StringToHash("Off");

    [SerializeField] private Animator animator;
    [SerializeField] private bool startsOn;
    [SerializeField] private bool isOperable = true;

    private XRSimpleInteractable interactable;
    private ITerminalOwner owner;

    public bool IsOn { get; private set; }

    public event Action<Lever, bool> StateChanged;

    private string OwnerName => owner != null ? owner.DisplayName : name;

    private void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        owner = GetComponentInParent<ITerminalOwner>();
        IsOn = startsOn;
        ValidateReferences();
    }

    private void Start()
    {
        // A disabled interactable is unregistered from the XRInteractionManager: it can't be hovered or activated.
        interactable.enabled = isOperable;

        if (!animator) return;
        animator.SetBool(IsOnParameterId, IsOn);
        // Jump to the end of the clip so the lever appears in its initial position without animating.
        animator.Play(IsOn ? OnStateId : OffStateId, 0, 1f);
    }

    private void OnEnable() => interactable.activated.AddListener(OnActivated);

    private void OnDisable() => interactable.activated.RemoveListener(OnActivated);

    private void OnActivated(ActivateEventArgs args) => Toggle();

    [ContextMenu("Toggle")]
    public void Toggle() => SetOn(!IsOn);

    public void SetOn(bool isOn)
    {
        if (isOn == IsOn) return;

        IsOn = isOn;
        if (animator) animator.SetBool(IsOnParameterId, isOn);

        Debug.Log($"{OwnerName} lever: {(isOn ? "ON" : "OFF")}", this);
        StateChanged?.Invoke(this, isOn);
    }

    private void ValidateReferences()
    {
        if (!animator) Debug.LogError($"{name}: {nameof(animator)} is not assigned", this);
    }
}
