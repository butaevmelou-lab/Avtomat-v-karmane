using UnityEngine;
using UnityEngine.UI;

public class NextButton : MonoBehaviour
{
    public GameObject visualRoot; // Сама кнопка "Далее"

    private void Start()
    {
        if (CharacterSelection.Instance != null)
        {
            CharacterSelection.Instance.OnSelectionChanged += UpdateVisibility;
        }

        UpdateVisibility();
    }

    private void OnDestroy()
    {
        if (CharacterSelection.Instance != null)
        {
            CharacterSelection.Instance.OnSelectionChanged -= UpdateVisibility;
        }
    }

    private void UpdateVisibility(bool canStart = false)
    {
        if (visualRoot == null || CharacterSelection.Instance == null) return;

        // Кнопка "Далее" видна, если выбран КОТ (даже если локация еще не выбрана)
        bool hasCharacter = CharacterSelection.Instance.SelectedCharacterIndex >= 0;

        visualRoot.SetActive(hasCharacter);
    }
}