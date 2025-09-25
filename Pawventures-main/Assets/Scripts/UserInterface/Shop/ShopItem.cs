using UnityEngine;

// Represents the data for a single item available in the shop.
public class ShopItem : MonoBehaviour
{
    // The main shop panel this item will be displayed on.
    public ShopPanel shopPanel;
    // The specific PowerUp this item grants.
    public PowerUps powerUp;
    // The display name of the item.
    public string ItemName;
    // The cost of the item in coins.
    public int Price;
    // The icon for the item.
    public Sprite Sprite;
    // A longer description of the item's effect.
    [TextArea]
    public string description;

    // Sends this item's data to the shop panel to be displayed.
    public void SetItem()
    {
        shopPanel.item = this;
        shopPanel.gameObject.SetActive(true);
    }
}