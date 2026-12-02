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

        UpdateVisibility(CharacterSelection.Instance != null && CharacterSelection.Instance.HasValidSelection);
    }

    private void OnDestroy()
    {
        if (CharacterSelection.Instance != null)
            CharacterSelection.Instance.OnSelectionChanged -= UpdateVisibility;
    }

    private void UpdateVisibility(bool hasValidSelection)
    {
        if (visualRoot != null)
            visualRoot.SetActive(hasValidSelection);
    }
}