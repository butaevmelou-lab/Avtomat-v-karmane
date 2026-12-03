using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterButton : MonoBehaviour
{
    public int characterIndex;
    public Button button;

    [Header("Картинка персонажа (не меняется)")]
    public Image characterImage;

    [Header("Картинка-состояние (меняется)")]
    public Image stateImage;

    [Header("Имя персонажа на кнопке")]
    public TMP_Text nameText;   // <-- TextMeshPro

    private void Start()
    {
        if (button == null) button = GetComponent<Button>();
        button.onClick.AddListener(() => CharacterSelection.Instance.SelectCharacter(characterIndex));

        if (CharacterSelection.Instance != null)
        {
            CharacterSelection.Instance.OnCharacterClicked += UpdateState;
            CharacterSelection.Instance.OnSelectionChanged += RefreshState;

            var data = CharacterSelection.Instance.characters[characterIndex];
            if (data != null)
            {
                if (characterImage != null && data.menuIcon != null)
                    characterImage.sprite = data.menuIcon;
                if (stateImage != null && data.normalStateSprite != null)
                    stateImage.sprite = data.normalStateSprite;

                if (nameText != null)
                    nameText.text = data.isUnlocked ? data.characterName : "???";
            }
        }

        RefreshState(CharacterSelection.Instance != null && CharacterSelection.Instance.HasValidSelection);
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
        var data = CharacterSelection.Instance.characters[characterIndex];
        if (data == null) return;
        stateImage.sprite = (clickedIdx == characterIndex) ? data.selectedStateSprite : data.normalStateSprite;
    }

    private void RefreshState(bool hasSelection)
    {
        if (stateImage == null || CharacterSelection.Instance == null) return;
        var data = CharacterSelection.Instance.characters[characterIndex];
        if (data == null) return;
        bool isSelected = CharacterSelection.Instance.SelectedIndex == characterIndex;
        stateImage.sprite = isSelected ? data.selectedStateSprite : data.normalStateSprite;
    }
}