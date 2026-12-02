using System;
using UnityEngine;

public class CharacterSelection : MonoBehaviour
{
    public static CharacterSelection Instance;

    [Header("Все персонажи (по порядку)")]
    public CharacterData[] characters;

    private int selectedIndex = -1;
    public int SelectedIndex => selectedIndex;
    public bool HasValidSelection => selectedIndex >= 0 && IsUnlocked(selectedIndex);

    public event Action<int> OnCharacterClicked;
    public event Action<int> OnCharacterFocused;
    public event Action<bool> OnSelectionChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool IsUnlocked(int index)
    {
        return index >= 0 && index < characters.Length
            && characters[index] != null
            && characters[index].prefab != null
            && characters[index].isUnlocked;
    }

    public void SelectCharacter(int index)
    {
        if (index < 0 || index >= characters.Length) return;
        if (characters[index] == null) return;

        OnCharacterClicked?.Invoke(index);
        OnCharacterFocused?.Invoke(index);

        if (IsUnlocked(index))
        {
            selectedIndex = index;
            Debug.Log($"Выбран персонаж: {characters[index].characterName}");
        }
        else
        {
            selectedIndex = -1;
            Debug.Log("Персонаж заблокирован");
        }

        OnSelectionChanged?.Invoke(HasValidSelection);
    }
}