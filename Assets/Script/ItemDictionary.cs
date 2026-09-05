using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Quản lý từ điển vật phẩm (Item Dictionary).
/// Áp dụng Pattern: Dictionary Lookup / Fast Lookup O(1)
/// Giúp truy xuất Prefab của vật phẩm theo ID cực nhanh thay vì tìm kiếm tuyến tính trong List O(N).
/// </summary>
public class ItemDictionary : MonoBehaviour
{
    // Danh sách các Prefab vật phẩm cấu hình từ Unity Inspector
    public List<Item> itemPrefabs;
    
    // Từ điển tra cứu nhanh: Key là itemID (int), Value là GameObject Prefab
    private Dictionary<int, GameObject> itemDictionary; 

    private void Awake()
    {
        itemDictionary = new Dictionary<int, GameObject>();
        
        // Tự động gán ID duy nhất cho từng vật phẩm trong danh sách (bắt đầu từ 1)
        for(int i = 0; i < itemPrefabs.Count; i++)
        {
            itemPrefabs[i].ID = i + 1;
        }
        
        // Đưa các vật phẩm vào Dictionary để tra cứu O(1)
        foreach(Item item in itemPrefabs)
        {
            itemDictionary[item.ID] = item.gameObject;
        }
    }

    /// <summary>
    /// Lấy Prefab vật phẩm dựa theo ID với độ phức tạp O(1)
    /// </summary>
    /// <param name="itemID">ID của vật phẩm cần tìm</param>
    /// <returns>GameObject Prefab tương ứng hoặc null nếu không thấy</returns>
    public GameObject GetItemPrefabs(int itemID)
    {
        itemDictionary.TryGetValue(itemID, out GameObject prefabs);
        if(prefabs == null)
        {
            Debug.LogWarning($"Item not found in dictionary: {itemID}");
        }
        return prefabs;
    }
}

