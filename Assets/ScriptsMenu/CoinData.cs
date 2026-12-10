using UnityEngine;

[CreateAssetMenu(fileName = "NewCoin", menuName = "Game/Coin Data")]
public class CoinData : ScriptableObject
{
    [Header("Основное")]
    public string coinName = "Бронзовая монета";
    public Sprite icon;

    [Header("Ценность")]
    public int value = 1; // Сколько монет дает при подборе (1, 5, 10)
}