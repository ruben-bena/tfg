using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class WireEnd : MonoBehaviour
{
    public Wire Wire { get; private set; }
    public string Label
    {
        get
        {
            string label = Wire ? $"{Wire.name}.{name}" : $"{name}";
            return label;
        } 
    }

    private void Awake()
    {
        Wire = GetComponentInParent<Wire>();
        if (!Wire)
        {
            Debug.LogError($"{name}: No Wire found in parents", this);
        }
    }
}