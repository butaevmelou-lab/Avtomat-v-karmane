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
    public TMP_Text nameText;

    private void Start()
    {
        if (button == null) button = GetComponent<Button>();
        button.onClick.AddListener(() => CharacterSelection.Instance.SelectCharacter(characterIndex));

        // === ОТЛАДКА ===
        Debug.Log($"=== Кнопка {name} (index {characterIndex}) ===");
        Debug.Log($"CharacterSelection.Instance = {(CharacterSelection.Instance == null ? "NULL" : "OK")}");
        Debug.Log($"characterImage = {(characterImage == null ? "NULL" : "OK")}");
        Debug.Log($"stateImage = {(stateImage == null ? "NULL" : "OK")}");
        Debug.Log($"nameText = {(nameText == null ? "NULL" : "OK")}");
        // ================

        if (CharacterSelection.Instance != null)
        {
            CharacterSelection.Instance.OnCharacterClicked += UpdateState;
            CharacterSelection.Instance.OnSelectionChanged += RefreshState;

            if (characterIndex >= 0 && characterIndex < CharacterSelection.Instance.characters.Length)
            {
                var data = CharacterSelection.Instance.characters[characterIndex];
                if (data != null)
                {
                    Debug.Log($"data.characterName = '{data.characterName}'");
                    Debug.Log($"data.menuIcon = {(data.menuIcon == null ? "NULL" : "OK")}");
                    Debug.Log($"data.normalStateSprite = {(data.normalStateSprite == null ? "NULL" : "OK")}");
                    Debug.Log($"data.isUnlocked = {data.isUnlocked}");

                    if (characterImage != null && data.menuIcon != null)
                        characterImage.sprite = data.menuIcon;

                    if (stateImage != null && data.normalStateSprite != null)
                        stateImage.sprite = data.normalStateSprite;

                    if (nameText != null)
                        nameText.text = data.isUnlocked ? data.characterName : "???";
                }
                else
                {
                    Debug.LogError($"data = null для индекса {characterIndex}");
                }
            }
            else
            {
                Debug.LogError($"characterIndex {characterIndex} вне массива (длина {CharacterSelection.Instance.characters.Length})");
            }
        }
        else
        {
            Debug.LogError("CharacterSelection.Instance = null — скрипт CharacterSelection не в сцене или выключен!");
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
        if (characterIndex < 0 || characterIndex >= CharacterSelection.Instance.characters.Length) return;
        var data = CharacterSelection.Instance.characters[characterIndex];
        if (data == null) return;
        stateImage.sprite = (clickedIdx == characterIndex) ? data.selectedStateSprite : data.normalStateSprite;
    }

    private void RefreshState(bool hasSelection)
    {
        if (stateImage == null || CharacterSelection.Instance == null) return;
        if (characterIndex < 0 || characterIndex >= CharacterSelection.Instance.characters.Length) return;
        var data = CharacterSelection.Instance.characters[characterIndex];
        if (data == null) return;
        bool isSelected = CharacterSelection.Instance.SelectedIndex == characterIndex;
        stateImage.sprite = isSelected ? data.selectedStateSprite : data.normalStateSprite;
    }
}