using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Component đại diện cho một vật phẩm (Item) trong game.
/// Chứa thông tin nhận dạng cơ bản như ID vật phẩm.
/// </summary>
public class Item : MonoBehaviour
{
    // ID duy nhất của vật phẩm để tra cứu trong ItemDictionary
    public int ID;
    public string itemName;

    public virtual void PickUp()
    {
        Sprite itemIcon = null;
        if (TryGetComponent<SpriteRenderer>(out var sr))
        {
            itemIcon = sr.sprite;
        }
        else if (TryGetComponent<Image>(out var img))
        {
            itemIcon = img.sprite;
        }

        if (ItemPickUpUiController.Instance != null)
        {
            ItemPickUpUiController.Instance.ShowItemPopUp(itemName, itemIcon);
        }
    }
}


