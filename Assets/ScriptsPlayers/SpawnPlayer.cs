using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
    public Transform spawnPoint;

    private void Start()
    {
        // ИСПРАВЛЕНО ТУТ
        if (CharacterSelection.Instance == null || !CharacterSelection.Instance.CanStartGame)
        {
            Debug.LogError("Нет валидного выбора персонажа или локации!");
            return;
        }

        // ИСПРАВЛЕНО ТУТ
        var data = CharacterSelection.Instance.characters[CharacterSelection.Instance.SelectedCharacterIndex];
        Instantiate(data.prefab, spawnPoint.position, spawnPoint.rotation);
    }
}