using UnityEngine;

public class CollectionManager : MonoBehaviour
{
    [Header("Сетка предметов")]
    public Transform gridContent;
    public GameObject itemBtnPrefab;

    [Header("Массивы ассетов")]
    public WeaponData[] allWeapons;
    public BuffData[] allBuffs;
    public ItemData[] allItems;

    [Header("Окно информации")]
    public InfoPanelManager infoPanel;

    void Start()
    {
        LoadCollection();
    }

    void LoadCollection()
    {
        foreach (Transform child in gridContent)
            Destroy(child.gameObject);

        // 1. Оружие
        foreach (var w in allWeapons)
        {
            if (w == null) continue;
            GameObject btn = Instantiate(itemBtnPrefab, gridContent);
            var btnScript = btn.GetComponent<CollectionItemBtn>();

            if (btnScript != null)
            {
                btnScript.itemName = w.weaponName;
                btnScript.itemDescription = w.description;
                btnScript.itemIcon = w.icon;
                btnScript.infoPanel = infoPanel;
            }
        }

        // 2. Баффы
        foreach (var b in allBuffs)
        {
            if (b == null) continue;
            GameObject btn = Instantiate(itemBtnPrefab, gridContent);
            var btnScript = btn.GetComponent<CollectionItemBtn>();

            if (btnScript != null)
            {
                btnScript.itemName = b.buffName;
                btnScript.itemDescription = b.description;
                btnScript.itemIcon = b.icon;
                btnScript.infoPanel = infoPanel;
            }
        }

        // 3. Простые предметы
        foreach (var item in allItems)
        {
            if (item == null) continue;
            GameObject btn = Instantiate(itemBtnPrefab, gridContent);
            var btnScript = btn.GetComponent<CollectionItemBtn>();

            if (btnScript != null)
            {
                btnScript.itemName = item.itemName;
                btnScript.itemDescription = item.description;
                btnScript.itemIcon = item.icon;
                btnScript.infoPanel = infoPanel;
            }
        }
    }
}