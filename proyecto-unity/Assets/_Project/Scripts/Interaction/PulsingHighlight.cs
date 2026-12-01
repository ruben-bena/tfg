using UnityEngine;

public class PulsingHighlight : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    [SerializeField] private Renderer bodyRenderer;
    [SerializeField] private Color highlightColor = Color.yellow;
    [SerializeField, Min(0f)] private float pulseSpeed = 1.5f;

    private MaterialPropertyBlock block;
    private Color originalColor;

    private void Awake()
    {
        block = new MaterialPropertyBlock();

        if (!bodyRenderer)
        {
            Debug.LogError($"{name}: {nameof(bodyRenderer)} is not assigned", this);
            return;
        }

        originalColor = bodyRenderer.sharedMaterial.GetColor(BaseColorId);
    }

    private void Update()
    {
        float t = Mathf.PingPong(Time.time * pulseSpeed, 1f);
        SetColor(Color.Lerp(originalColor, highlightColor, t));
    }

    private void OnDisable()
    {
        if (!bodyRenderer) return;

        // Removes our override so the renderer goes back to its material's color.
        block.Clear();
        bodyRenderer.SetPropertyBlock(block);
    }

    private void SetColor(Color color)
    {
        bodyRenderer.GetPropertyBlock(block);
        block.SetColor(BaseColorId, color);
        bodyRenderer.SetPropertyBlock(block);
    }
}