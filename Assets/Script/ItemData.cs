using UnityEngine;

[CreateAssetMenu(fileName = "NewItemData", menuName = "Car Assembly/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemName;      // Понятное название (например, "Переднее левое колесо")
    public string itemID;        // Уникальный ID латиницей (например, "wheel_fl")
}
