using UnityEngine;

public class TerminalBlock : MonoBehaviour, ITerminalOwner
{
    [SerializeField] private string displayName;
    public string DisplayName => displayName;
}
