using UnityEngine;
using System.Collections.Generic;
using System.IO; // Thư viện đọc/ghi file hệ thống (File, Path)
using Unity.Cinemachine; // Thư viện camera Cinemachine của Unity

public class SaveController : MonoBehaviour
{
    // Biến lưu trữ đường dẫn thư mục tuyệt đối đến file saveData.json trên đĩa cứng
    private string saveLocation;
    private InventoryController inventoryController;
    // Hàm Start chạy 1 lần khi game mới khởi chạy
    void Start()
    {
        // Tạo đường dẫn chuẩn trỏ tới file "saveData.json" trong thư mục dữ liệu bền vững (persistentDataPath)
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        inventoryController = FindObjectOfType<InventoryController>();

        // Tự động tải lại dữ liệu đã lưu khi bắt đầu game
        LoadGame();
    }

    /// <summary>
    /// Hàm thực hiện lưu trạng thái game hiện tại vào file JSON
    /// </summary>
    public void SaveGame()
    {
        // Tìm nhân vật chính thông qua Tag "Player" trong Scene
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        // Tìm camera confiner (thành phần giới hạn camera Cinemachine) trong Scene
        CinemachineConfiner2D confiner = Object.FindFirstObjectByType<CinemachineConfiner2D>();

        // Lấy tên của GameObject giới hạn bản đồ hiện tại (nếu có)
        string currentMapBoundry = "";
        if (confiner != null && confiner.BoundingShape2D != null)
        {
            currentMapBoundry = confiner.BoundingShape2D.gameObject.name;
        }

        // Đóng gói dữ liệu cần lưu vào đối tượng SaveData
        if (inventoryController == null) inventoryController = FindObjectOfType<InventoryController>();

        SaveData saveData = new SaveData
        {
            playerPosition = player != null ? player.transform.position : Vector3.zero,
            mapBoundry = currentMapBoundry,
            inventorySaveData = inventoryController != null ? inventoryController.GetInventoryItem() : new List<InventorySaveData>()
        };

        // Chuyển đối tượng saveData thành chuỗi JSON và ghi đè vào file tại saveLocation
        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData, true));

        // In thông báo cùng đường dẫn lưu file ra bảng Console của Unity
        Debug.Log("Game Saved to: " + saveLocation);
    }

    /// <summary>
    /// Hàm đọc dữ liệu từ file JSON và khôi phục trạng thái game
    /// </summary>
    public void LoadGame()
    {
        // Kiểm tra xem file save đã tồn tại trên đĩa cứng chưa
        if (File.Exists(saveLocation))
        {
            // Đọc toàn bộ chuỗi text từ file saveData.json
            string json = File.ReadAllText(saveLocation);

            // Chuyển đổi chuỗi JSON ngược lại thành đối tượng dữ liệu SaveData
            SaveData saveData = JsonUtility.FromJson<SaveData>(json);

            if (saveData != null)
            {
                // 1. Khôi phục lại vị trí của nhân vật (Player)
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    player.transform.position = saveData.playerPosition;
                }

                // 2. Khôi phục lại khung giới hạn bản đồ cho camera (Cinemachine Confiner2D)
                if (!string.IsNullOrEmpty(saveData.mapBoundry))
                {
                    GameObject mapObj = GameObject.Find(saveData.mapBoundry);
                    CinemachineConfiner2D confiner = Object.FindFirstObjectByType<CinemachineConfiner2D>();
                    if (mapObj != null && confiner != null)
                    {
                        confiner.BoundingShape2D = mapObj.GetComponent<PolygonCollider2D>();
                    }
                }

                // 3. Khôi phục lại dữ liệu các vật phẩm trong Inventory (Túi đồ)
                if (saveData.inventorySaveData != null)
                {
                    if (inventoryController == null) inventoryController = FindObjectOfType<InventoryController>();
                    if (inventoryController != null)
                    {
                        inventoryController.SetInventoryItem(saveData.inventorySaveData);
                    }
                }

                Debug.Log("Game Loaded successfully!");
            }
        }
        else
        {
            // Nếu chưa từng có file save (lần đầu chơi), tiến hành tạo ngay file save mới
            SaveGame();
        }
    }
}


