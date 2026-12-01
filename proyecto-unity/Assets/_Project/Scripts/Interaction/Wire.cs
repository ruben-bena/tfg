using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Wire : MonoBehaviour
{
    [SerializeField] private ConductorType conductor;
    [SerializeField] private Transform endA;
    [SerializeField] private Transform endB;

    private LineRenderer line;

    public ConductorType Conductor => conductor;

    private void Awake()
    {
        line = GetComponent<LineRenderer>();
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }
        line.positionCount = 2;
    }

    private void LateUpdate()
    {
        UpdateLinePoints();
    }

    private bool ValidateReferences()
    {
        bool isValid = true;
        if (!endA)
        {
            isValid = false;
            Debug.LogError($"{name}: Missing 'endA' reference", this);
        }
        if (!endB)
        {
            isValid = false;
            Debug.LogError($"{name}: Missing 'endB' reference", this);
        }
        return isValid;
    }

    private void UpdateLinePoints()
    {
        line.SetPosition(0, endA.position);
        line.SetPosition(1, endB.position);
    }
}