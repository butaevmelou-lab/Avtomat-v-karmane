using UnityEngine;
using UnityEngine.UI;

public class StartGameButton : MonoBehaviour
{
    public Button button;
    public GameObject visualRoot;

    private void Awake()
    {
        if (button == null) button = GetComponent<Button>();
        if (visualRoot == null) visualRoot = gameObject;
    }

    private void Start()
    {
        if (CharacterSelection.Instance != null)
            CharacterSelection.Instance.OnSelectionChanged += UpdateVisibility;

        // ИСПРАВЛЕНО ТУТ
        UpdateVisibility(CharacterSelection.Instance != null && CharacterSelection.Instance.CanStartGame);
    }

    private void OnDestroy()
    {
        if (CharacterSelection.Instance != null)
            CharacterSelection.Instance.OnSelectionChanged -= UpdateVisibility;
    }

    private void UpdateVisibility(bool canStart)
    {
        if (visualRoot != null)
            visualRoot.SetActive(canStart);
    }
}