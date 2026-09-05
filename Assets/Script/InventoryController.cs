using UnityEngine;
using System.Collections.Generic;


/// <summary>
/// Component điều khiển việc tạo lập và khởi tạo giao diện Inventory (Túi đồ).
/// Tự động sinh ra các ô chứa (Slot) và gán các vật phẩm ban đầu vào từng Slot.
/// </summary>
public class InventoryController : MonoBehaviour
{
    private ItemDictionary itemDictionary;
    // Bảng giao diện chứa các Slot (UI Panel)
    public GameObject inventoryPanel;
    
    // Prefab ô chứa (Slot) dùng để sinh ra hàng loạt
    public GameObject slotPrefabs;
    
    // Tổng số lượng ô chứa (Slot) cần khởi tạo
    public int slotCount;
    
    // Danh sách các Prefab vật phẩm ban đầu để sinh vào các ô Slot
    public GameObject[] itemPrefabs;

    // Start được gọi trước khung hình đầu tiên khi MonoBehaviour được khởi tạo
    void Start()
    {
        itemDictionary = FindObjectOfType<ItemDictionary>();
        // Khởi tạo số lượng Slot theo slotCount cấu hình
        // for(int i = 0; i < slotCount; i++)
        // {
        //     // Sinh ra một Slot mới và gán vào làm con của inventoryPanel
        //     Slot slot = Instantiate(slotPrefabs, inventoryPanel.transform).GetComponent<Slot>();
            
        //     // Nếu còn vật phẩm trong danh sách itemPrefabs thì sinh vật phẩm đặt vào Slot
        //     if(i < itemPrefabs.Length)
        //     {
        //         GameObject item = Instantiate(itemPrefabs[i], slot.transform);
        //         // Đặt vị trí UI của item về tâm ô Slot
        //         item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        //         // Cập nhật tham chiếu vật phẩm cho Slot
        //         slot.currentItem = item;
        //     }
        // }

    }

    public bool AddItem(GameObject itemPrefab)
    {
        foreach(Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if(slot != null && slot.currentItem == null)
            {
                GameObject newItem = Instantiate(itemPrefab, slot.transform);
                newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = newItem;
                return true;
            }
        }
        Debug.Log("Inventory is full!");
        return false;
    }

    /// <summary>
    /// Lấy danh sách thông tin vật phẩm và vị trí Slot hiện tại để lưu game
    /// </summary>
    public List<InventorySaveData> GetInventoryItem()
    {
        List<InventorySaveData> invData = new List<InventorySaveData>();

        if (inventoryPanel == null) return invData;

        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                if (item != null)
                {
                    invData.Add(new InventorySaveData
                    {
                        itemID = item.ID,
                        slotIndex = slotTransform.GetSiblingIndex()
                    });
                }
            }
        }
        return invData;
    }

    /// <summary>
    /// Khôi phục vật phẩm vào các ô Slot dựa trên dữ liệu đã đọc từ file Save
    /// </summary>
    public void SetInventoryItem(List<InventorySaveData> inventorySaveData)
    {
        if (inventoryPanel == null) return;
        if (itemDictionary == null) itemDictionary = FindObjectOfType<ItemDictionary>();

        // 1. Dọn dẹp sạch các vật phẩm cũ nằm trong các ô Slot (Không xóa chính các ô Slot)
        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem != null)
            {
                Destroy(slot.currentItem);
                slot.currentItem = null;
            }
        }

        // 2. Kiểm tra nếu chưa có đủ số lượng Slot thì sinh thêm cho đủ
        int currentSlots = inventoryPanel.transform.childCount;
        for (int i = currentSlots; i < slotCount; i++)
        {
            Instantiate(slotPrefabs, inventoryPanel.transform);
        }

        // 3. Đặt các vật phẩm đã lưu vào đúng vị trí ô Slot
        if (inventorySaveData != null)
        {
            foreach (InventorySaveData data in inventorySaveData)
            {
                if (data.slotIndex < inventoryPanel.transform.childCount)
                {
                    Transform slotTransform = inventoryPanel.transform.GetChild(data.slotIndex);
                    Slot slot = slotTransform.GetComponent<Slot>();
                    if (slot != null)
                    {
                        GameObject itemPrefab = itemDictionary.GetItemPrefabs(data.itemID);
                        if (itemPrefab != null)
                        {
                            GameObject item = Instantiate(itemPrefab, slot.transform);
                            item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                            slot.currentItem = item;
                        }
                    }
                }
            }
        }
    }

}

