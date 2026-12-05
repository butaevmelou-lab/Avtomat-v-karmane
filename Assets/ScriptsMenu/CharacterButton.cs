using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterButton : MonoBehaviour
{
    public int characterIndex;
    public Button button;

    [Header("Кот (не меняется)")]
    public Image characterImage;

    [Header("Фон (меняется)")]
    public Image stateImage;

    [Header("Имя")]
    public TMP_Text nameText;

    private void Start()
    {
        if (button == null) button = GetComponent<Button>();
        button.onClick.AddListener(() => CharacterSelection.Instance.SelectCharacter(characterIndex));

        if (CharacterSelection.Instance != null)
        {
            CharacterSelection.Instance.OnCharacterClicked += UpdateState;
            CharacterSelection.Instance.OnSelectionChanged += RefreshState;

            if (characterIndex >= 0 && characterIndex < CharacterSelection.Instance.characters.Length)
            {
                var data = CharacterSelection.Instance.characters[characterIndex];
                if (data != null)
                {
                    if (characterImage != null && data.menuIcon != null)
                        characterImage.sprite = data.menuIcon;

                    if (nameText != null)
                        nameText.text = data.isUnlocked ? data.characterName : "???";

                    if (stateImage != null && data.normalStateSprite != null)
                        stateImage.sprite = data.normalStateSprite;
                }
            }
        }

        // ИСПРАВЛЕНО ТУТ
        RefreshState(CharacterSelection.Instance != null && CharacterSelection.Instance.CanStartGame);
    }

    private void OnDestroy()
    {
        if (CharacterSelection.Instance != null)
        {
            CharacterSelection.Instance.OnCharacterClicked -= UpdateState;
            CharacterSelection.Instance.OnSelectionChanged -= RefreshState;
        }
    }

    private void UpdateState(int clickedIdx)
    {
        if (stateImage == null || CharacterSelection.Instance == null) return;
        if (characterIndex < 0 || characterIndex >= CharacterSelection.Instance.characters.Length) return;

        var data = CharacterSelection.Instance.characters[characterIndex];
        if (data == null) return;

        bool isSelected = (clickedIdx == characterIndex);
        stateImage.sprite = isSelected ? data.selectedStateSprite : data.normalStateSprite;
    }

    private void RefreshState(bool canStart)
    {
        if (stateImage == null || CharacterSelection.Instance == null) return;
        if (characterIndex < 0 || characterIndex >= CharacterSelection.Instance.characters.Length) return;

        var data = CharacterSelection.Instance.characters[characterIndex];
        if (data == null) return;

        // ИСПРАВЛЕНО ТУТ
        bool isSelected = CharacterSelection.Instance.SelectedCharacterIndex == characterIndex;
        stateImage.sprite = isSelected ? data.selectedStateSprite : data.normalStateSprite;
    }
}