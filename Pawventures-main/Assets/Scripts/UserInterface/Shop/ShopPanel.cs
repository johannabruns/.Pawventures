using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Manages the UI panel that displays and handles the purchase of a shop item.
public class ShopPanel : MonoBehaviour
{
    // The ShopItem currently being displayed.
    public ShopItem item;

    // UI element references.
    public TextMeshProUGUI itemName;
    public TextMeshProUGUI price;
    public Image image;
    public TextMeshProUGUI description;
    public Button buyButton;
    public Animator animator;
    public CoinManager coinManager;

    // Panel to display when a purchase is successful.
    public GameObject successPanel;

    // When the panel is activated, update the UI with the item's data.
    private void OnEnable()
    {
        itemName.text = item.ItemName;
        price.text = item.Price.ToString();
        image.sprite = item.Sprite;
        description.text = item.description;

        // Ensure the success panel is hidden when opening the item view.
        if (successPanel != null)
            successPanel.SetActive(false);
    }

    // Handles the item purchase logic.
    public void Buy()
    {
        // Check if the player has enough coins.
        if (GameData.Instance.coinCount >= item.Price)
        {
            // Add the purchased power-up to the player's inventory.
            switch (item.powerUp)
            {
                case PowerUps.Halsband: GameData.Instance.halsBandCount++; break;
                case PowerUps.Doppelsprung: GameData.Instance.doubleJumpCount++; break;
                case PowerUps.GigaBeller: GameData.Instance.gigaBellerCount++; break;
                case PowerUps.CoinMagnet: GameData.Instance.coinMagnetCount++; break;
                case PowerUps.Revive: GameData.Instance.reviveCount++; break;
                case PowerUps.Checkpoint: GameData.Instance.checkPointCount++; break;
                case PowerUps.DoubleCoins: GameData.Instance.doubleCoinCount++; break;
            }

            // Deduct the cost and save the game data.
            coinManager.RemoveCoins(item.Price);
            GameData.Instance.SaveData();

            // Show the success panel.
            if (successPanel != null)
                successPanel.SetActive(true);
        }
        else
        {
            // Trigger an animation if the player cannot afford the item.
            animator.SetTrigger("Broke");
        }
    }
}