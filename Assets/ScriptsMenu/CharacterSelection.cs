using System;
using UnityEngine;

public class CharacterSelection : MonoBehaviour
{
    public static CharacterSelection Instance;

    [Header("Персонажи")]
    public CharacterData[] characters;

    [Header("Локации")]
    public LocationData[] locations;

    private int selectedCharacterIndex = -1;
    public int SelectedCharacterIndex => selectedCharacterIndex;

    private int selectedLocationIndex = -1;
    public int SelectedLocationIndex => selectedLocationIndex;

    // Игра начнется только если выбран И кот, И локация
    public bool CanStartGame =>
        selectedCharacterIndex >= 0 && IsCharacterUnlocked(selectedCharacterIndex) &&
        selectedLocationIndex >= 0 && IsLocationUnlocked(selectedLocationIndex);

    public event Action<int> OnCharacterClicked;
    public event Action<int> OnCharacterFocused;
    public event Action<int> OnLocationClicked;
    public event Action<bool> OnSelectionChanged;

    private void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
    }

    public bool IsCharacterUnlocked(int index)
    {
        return index >= 0 && index < characters.Length && characters[index] != null
            && characters[index].prefab != null && characters[index].isUnlocked;
    }

    public bool IsLocationUnlocked(int index)
    {
        return index >= 0 && index < locations.Length && locations[index] != null && locations[index].isUnlocked;
    }

    public void SelectCharacter(int index)
    {
        if (index == -1) { selectedCharacterIndex = -1; OnCharacterClicked?.Invoke(-1); OnSelectionChanged?.Invoke(CanStartGame); return; }
        if (index < 0 || index >= characters.Length || characters[index] == null) return;

        OnCharacterClicked?.Invoke(index);
        OnCharacterFocused?.Invoke(index);

        selectedCharacterIndex = IsCharacterUnlocked(index) ? index : -1;
        OnSelectionChanged?.Invoke(CanStartGame);
    }

    public void SelectLocation(int index)
    {
        if (index == -1) { selectedLocationIndex = -1; OnLocationClicked?.Invoke(-1); OnSelectionChanged?.Invoke(CanStartGame); return; }
        if (index < 0 || index >= locations.Length || locations[index] == null) return;

        OnLocationClicked?.Invoke(index);
        selectedLocationIndex = IsLocationUnlocked(index) ? index : -1;
        OnSelectionChanged?.Invoke(CanStartGame);
    }

    public void ResetAll()
    {
        SelectCharacter(-1);
        SelectLocation(-1);
    }
}