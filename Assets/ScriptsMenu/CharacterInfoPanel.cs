using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterInfoPanel : MonoBehaviour
{
    [Header("UI-элементы панели")]
    public TMP_Text nameText;
    public TMP_Text descriptionText;
    public Image characterImage;
    public Image weaponImage;

    [Header("Для заблокированного")]
    public GameObject unlockedGroup;
    public GameObject lockedGroup;
    public TMP_Text unlockText;

    private void Start()
    {
        if (CharacterSelection.Instance != null)
            CharacterSelection.Instance.OnCharacterFocused += ShowCharacter;

        // Панель пустая до первого клика
        ClearPanel();
    }

    private void OnDestroy()
    {
        if (CharacterSelection.Instance != null)
            CharacterSelection.Instance.OnCharacterFocused -= ShowCharacter;
    }

    private void ClearPanel()
    {
        if (nameText != null) nameText.text = "";
        if (descriptionText != null) descriptionText.text = "";
        if (unlockText != null) unlockText.text = "";

        if (characterImage != null)
        {
            characterImage.sprite = null;
            characterImage.gameObject.SetActive(false);
        }

        if (weaponImage != null)
        {
            weaponImage.sprite = null;
            weaponImage.gameObject.SetActive(false);
        }

        unlockedGroup?.SetActive(false);
        lockedGroup?.SetActive(false);
    }

    private void ShowCharacter(int index)
    {
        if (CharacterSelection.Instance == null) return;
        var data = CharacterSelection.Instance.characters[index];
        if (data == null) return;

        bool unlocked = CharacterSelection.Instance.IsUnlocked(index);

        nameText.text = unlocked ? data.characterName : "???";

        if (unlocked)
        {
            unlockedGroup?.SetActive(true);
            lockedGroup?.SetActive(false);

            descriptionText.text = data.description;
            if (data.fullCharacterSprite != null) characterImage.sprite = data.fullCharacterSprite;
            if (data.weaponSprite != null) weaponImage.sprite = data.weaponSprite;

            characterImage.gameObject.SetActive(true);
            weaponImage.gameObject.SetActive(true);
        }
        else
        {
            unlockedGroup?.SetActive(false);
            lockedGroup?.SetActive(true);

            if (data.lockedSilhouetteSprite != null) characterImage.sprite = data.lockedSilhouetteSprite;
            unlockText.text = data.unlockDescription;

            characterImage.gameObject.SetActive(true);
            weaponImage.gameObject.SetActive(false);
        }
    }
}