using UnityEngine;

public class GameSceneStarter : MonoBehaviour
{
    void Start()
    {
        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.playTime = 0f;
            GameDataManager.Instance.isGameActive = true;

            // --- ВЫДАЕМ СТАРТОВОЕ ОРУЖИЕ ---
            if (CharacterSelection.Instance != null)
            {
                int charIndex = CharacterSelection.Instance.SelectedCharacterIndex;
                if (charIndex >= 0 && charIndex < CharacterSelection.Instance.characters.Length)
                {
                    var charData = CharacterSelection.Instance.characters[charIndex];

                    // Если у персонажа есть стартовое оружие, добавляем его в список
                    if (charData != null && charData.startingWeapon != null)
                    {
                        GameDataManager.Instance.AddWeapon(charData.startingWeapon);
                    }
                }
            }
        }
    }
}