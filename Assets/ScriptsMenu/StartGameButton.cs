using UnityEngine;
using UnityEngine.UI;

public class StartGameButton : MonoBehaviour
{
    public GameObject visualRoot; // Сюда кидаем саму кнопку

    private void Start()
    {
        if (CharacterSelection.Instance != null)
            CharacterSelection.Instance.OnSelectionChanged += UpdateVisibility;
        UpdateVisibility(CharacterSelection.Instance != null && CharacterSelection.Instance.CanStartGame);
    }

    private void OnDestroy()
    {
        if (CharacterSelection.Instance != null)
            CharacterSelection.Instance.OnSelectionChanged -= UpdateVisibility;
    }

    private void UpdateVisibility(bool canStart)
    {
        if (visualRoot != null) visualRoot.SetActive(canStart);
    }
}