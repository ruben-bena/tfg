using TMPro;
using UnityEngine;

public class InstructionPanel : MonoBehaviour
{
    [SerializeField] private TutorialManager manager;
    [SerializeField] private TMP_Text instructionText;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private TMP_Text buttonHintText;
    [SerializeField, TextArea] private string completedMessage;

    private void Awake() => ValidateReferences();

    private void OnEnable()
    {
        manager.StepStarted += OnStepStarted;
        manager.MistakeMade += OnMistakeMade;
        manager.TutorialCompleted += OnTutorialCompleted;
    }

    private void OnDisable()
    {
        manager.StepStarted -= OnStepStarted;
        manager.MistakeMade -= OnMistakeMade;
        manager.TutorialCompleted -= OnTutorialCompleted;
    }

    private void OnStepStarted(TutorialStep step)
    {
        SetText(instructionText, step.Instruction);
        SetText(feedbackText, "");
        SetText(buttonHintText, step.ButtonHint);
    }

    private void OnMistakeMade(TutorialStep step, string message)
    {
        SetText(feedbackText, message);
    }

    private void OnTutorialCompleted()
    {
        SetText(instructionText, completedMessage);
        SetText(feedbackText, "");
        SetText(buttonHintText, "");
    }

    private static void SetText(TMP_Text label, string text)
    {
        label.text = text;
        bool shouldBeActive = !string.IsNullOrWhiteSpace(text);
        label.gameObject.SetActive(shouldBeActive);
    }

    private void ValidateReferences()
    {
        if (!manager) Debug.LogError($"{name}: {nameof(manager)} is not assigned", this);
        if (!instructionText) Debug.LogError($"{name}: {nameof(instructionText)} is not assigned", this);
        if (!feedbackText) Debug.LogError($"{name}: {nameof(feedbackText)} is not assigned", this);
        if (!buttonHintText) Debug.LogError($"{name}: {nameof(buttonHintText)} is not assigned", this);
    }
}