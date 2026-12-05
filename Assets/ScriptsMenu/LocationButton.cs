using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LocationButton : MonoBehaviour
{
    public int locationIndex;
    public Button button;

    [Header("Картинка локации")]
    public Image locationImage;

    [Header("Фон (меняется)")]
    public Image stateImage;

    [Header("Имя локации")]
    public TMP_Text nameText;

    private void Start()
    {
        if (button == null) button = GetComponent<Button>();
        button.onClick.AddListener(() => CharacterSelection.Instance.SelectLocation(locationIndex));

        if (CharacterSelection.Instance != null)
        {
            CharacterSelection.Instance.OnLocationClicked += UpdateState;
            CharacterSelection.Instance.OnSelectionChanged += RefreshState;

            if (locationIndex >= 0 && locationIndex < CharacterSelection.Instance.locations.Length)
            {
                var data = CharacterSelection.Instance.locations[locationIndex];
                if (data != null)
                {
                    if (locationImage != null && data.menuIcon != null)
                        locationImage.sprite = data.menuIcon;
                    if (nameText != null)
                        nameText.text = data.isUnlocked ? data.locationName : "???";
                    if (stateImage != null && data.backgroundSprite != null)
                        stateImage.sprite = data.backgroundSprite;
                }
            }
        }
        RefreshState(CharacterSelection.Instance != null && CharacterSelection.Instance.CanStartGame);
    }

    private void OnDestroy()
    {
        if (CharacterSelection.Instance != null)
        {
            CharacterSelection.Instance.OnLocationClicked -= UpdateState;
            CharacterSelection.Instance.OnSelectionChanged -= RefreshState;
        }
    }

    private void UpdateState(int clickedIdx)
    {
        if (stateImage == null || CharacterSelection.Instance == null) return;
        var data = CharacterSelection.Instance.locations[locationIndex];
        if (data == null) return;

        // Если кликнули — меняем прозрачность или цвет (или спрайт)
        stateImage.color = (clickedIdx == locationIndex) ? Color.white : new Color(1, 1, 1, 0.5f);
    }

    private void RefreshState(bool canStart)
    {
        if (stateImage == null || CharacterSelection.Instance == null) return;
        bool isSelected = CharacterSelection.Instance.SelectedLocationIndex == locationIndex;
        stateImage.color = isSelected ? Color.white : new Color(1, 1, 1, 0.5f);
    }
}