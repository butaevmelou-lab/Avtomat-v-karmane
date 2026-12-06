using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LocationButton : MonoBehaviour
{
    public int locationIndex;
    public Button button;
    public Image locationImage;
    public TMP_Text nameText;

    private void Start()
    {
        if (button == null) button = GetComponent<Button>();
        button.onClick.AddListener(() => CharacterSelection.Instance.SelectLocation(locationIndex));

        if (CharacterSelection.Instance != null)
        {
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
                }
            }
        }
    }

    private void OnDestroy()
    {
        if (CharacterSelection.Instance != null)
            CharacterSelection.Instance.OnSelectionChanged -= RefreshState;
    }

    private void RefreshState(bool canStart)
    {
        if (button == null || CharacterSelection.Instance == null) return;

        // Если эта кнопка выбрана - включаем состояние Selected, иначе Normal
        bool isSelected = CharacterSelection.Instance.SelectedLocationIndex == locationIndex;

        if (isSelected)
            button.Select(); // Включает Selected Color
        else
        {
            // Принудительно сбрасываем выделение (возвращаем Normal Color)
            if (UnityEngine.EventSystems.EventSystem.current != null)
                UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
        }
    }
}