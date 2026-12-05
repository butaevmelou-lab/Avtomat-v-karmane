using System;
using UnityEngine;

public class CharacterSelection : MonoBehaviour
{
    public static CharacterSelection Instance;

    [Header("Персонажи")]
    public CharacterData[] characters;

    [Header("Локации")]
    public LocationData[] locations;

    // --- СОСТОЯНИЕ ПЕРСОНАЖА ---
    private int selectedCharacterIndex = -1;
    public int SelectedCharacterIndex => selectedCharacterIndex;
    public bool HasValidCharacter => selectedCharacterIndex >= 0 && IsCharacterUnlocked(selectedCharacterIndex);

    // --- СОСТОЯНИЕ ЛОКАЦИИ ---
    private int selectedLocationIndex = -1;
    public int SelectedLocationIndex => selectedLocationIndex;
    public bool HasValidLocation => selectedLocationIndex >= 0 && IsLocationUnlocked(selectedLocationIndex);

    // --- ОБЩЕЕ СОСТОЯНИЕ (для кнопки "Начать игру") ---
    public bool CanStartGame => HasValidCharacter && HasValidLocation;

    // События для персонажей
    public event Action<int> OnCharacterClicked;
    public event Action<int> OnCharacterFocused;

    // События для локаций
    public event Action<int> OnLocationClicked;
    public event Action<int> OnLocationFocused;

    // Общее событие (вызывается при любом изменении)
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

    // --- ПРОВЕРКИ ---
    public bool IsCharacterUnlocked(int index)
    {
        return index >= 0 && index < characters.Length
            && characters[index] != null
            && characters[index].prefab != null
            && characters[index].isUnlocked;
    }

    public bool IsLocationUnlocked(int index)
    {
        return index >= 0 && index < locations.Length
            && locations[index] != null
            && locations[index].isUnlocked;
    }

    // --- ВЫБОР ПЕРСОНАЖА ---
    public void SelectCharacter(int index)
    {
        if (index == -1) // Сброс
        {
            selectedCharacterIndex = -1;
            OnCharacterClicked?.Invoke(-1);
            OnSelectionChanged?.Invoke(CanStartGame);
            return;
        }

        if (index < 0 || index >= characters.Length) return;
        if (characters[index] == null) return;

        OnCharacterClicked?.Invoke(index);
        OnCharacterFocused?.Invoke(index);

        if (IsCharacterUnlocked(index))
            selectedCharacterIndex = index;
        else
            selectedCharacterIndex = -1;

        OnSelectionChanged?.Invoke(CanStartGame);
    }

    // --- ВЫБОР ЛОКАЦИИ ---
    public void SelectLocation(int index)
    {
        if (index == -1) // Сброс
        {
            selectedLocationIndex = -1;
            OnLocationClicked?.Invoke(-1);
            OnSelectionChanged?.Invoke(CanStartGame);
            return;
        }

        if (index < 0 || index >= locations.Length) return;
        if (locations[index] == null) return;

        OnLocationClicked?.Invoke(index);
        OnLocationFocused?.Invoke(index);

        if (IsLocationUnlocked(index))
            selectedLocationIndex = index;
        else
            selectedLocationIndex = -1;

        OnSelectionChanged?.Invoke(CanStartGame);
    }

    // Сброс всего (например, при возврате в главное меню)
    public void ResetAll()
    {
        SelectCharacter(-1);
        SelectLocation(-1);
    }
}