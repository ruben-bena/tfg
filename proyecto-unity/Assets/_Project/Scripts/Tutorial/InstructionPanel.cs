using TMPro;
using UnityEngine;

public class InstructionPanel : MonoBehaviour
{
    [SerializeField] private TutorialManager manager;
    [SerializeField] private TMP_Text instructionText;
    [SerializeField] private TMP_Text buttonHintText;
    [SerializeField, TextArea] private string completedMessage;

    private void OnEnable()
    {
        manager.TutorialCompleted += OnTutorialCompleted;
        manager.StepStarted += OnStepStarted;
    }

    private void OnDisable()
    {
        manager.TutorialCompleted -= OnTutorialCompleted;
        manager.StepStarted -= OnStepStarted;
    }

    private void OnTutorialCompleted()
    {
        instructionText.text = completedMessage;
        buttonHintText.gameObject.SetActive(false);
    }

    private void OnStepStarted(TutorialStep step)
    {
        instructionText.text = step.Instruction;
        buttonHintText.text = step.ButtonHint;
        buttonHintText.gameObject.SetActive(step.HasButtonHint);
    }
}
