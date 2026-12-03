using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
    public Transform spawnPoint;

    private void Start()
    {
        if (CharacterSelection.Instance == null || !CharacterSelection.Instance.HasValidSelection)
        {
            Debug.LogError("Нет валидного выбора персонажа!");
            return;
        }

        var data = CharacterSelection.Instance.characters[CharacterSelection.Instance.SelectedIndex];
        Instantiate(data.prefab, spawnPoint.position, spawnPoint.rotation);
    }
}