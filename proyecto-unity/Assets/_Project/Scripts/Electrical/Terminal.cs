using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRSocketInteractor))]
public class Terminal : MonoBehaviour
{
    [SerializeField] private ConductorType conductor;
    [SerializeField] private TerminalSide side;

    private XRSocketInteractor socket;
    private ITerminalOwner owner;

    public event Action<Terminal, WireEnd> Connected;
    public event Action<Terminal, WireEnd> Disconnected;

    public ConductorType Conductor => conductor;
    public TerminalSide Side => side;
    public ITerminalOwner Owner => owner;
    public string Label => $"{owner.DisplayName} {conductor} ({side})"; // e.g. "IGA Phase (Top)"

    public WireEnd ConnectedEnd
    {
        get
        {
            if (!socket.hasSelection) return null;
            return GetWireEndFrom(socket.firstInteractableSelected);
        }
    }

    private void Awake()
    {
        socket = GetComponent<XRSocketInteractor>();
        owner = GetComponentInParent<ITerminalOwner>();
        if (owner == null)
        {
            Debug.LogError($"{name}: No ITerminalOwner component found in parents", this);
        }
    }

    private void OnEnable()
    { 
        socket.selectEntered.AddListener(OnSelectEntered);
        socket.selectExited.AddListener(OnSelectExited);
    }
    private void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnSelectEntered);
        socket.selectExited.RemoveListener(OnSelectExited);
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        WireEnd wireEnd = GetWireEndFrom(args.interactableObject);
        if (!wireEnd)
        {
            Debug.LogWarning($"{name}: '{args.interactableObject.transform.name}' entered the socket but has no WireEnd", this);
            return;
        }
        Connected?.Invoke(this, wireEnd);
    }

    private void OnSelectExited(SelectExitEventArgs args)
    {
        WireEnd wireEnd = GetWireEndFrom(args.interactableObject);
        if (!wireEnd)
        {
            Debug.LogWarning($"{name}: '{args.interactableObject.transform.name}' exited the socket but has no WireEnd", this);
            return;
        }
        Disconnected?.Invoke(this, wireEnd);
    }

    private WireEnd GetWireEndFrom(IXRSelectInteractable interactable)
    {
        return interactable.transform.GetComponent<WireEnd>();
    }
}
