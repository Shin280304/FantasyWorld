using UnityEngine;
using System.Collections.Generic;

// [System.Serializable] cho phép Unity chuyển đổi Class này thành chuỗi JSON (và ngược lại) để lưu vào file.
[System.Serializable]

public class SaveData 
{
    // Tọa độ vị trí của người chơi (X, Y, Z) tại thời điểm Save game
    public Vector3 playerPosition;

    // Tên của GameObject chứa khung giới hạn bản đồ (PolygonCollider2D) tại thời điểm Save game
    public string mapBoundry;
    public List<InventorySaveData> inventorySaveData;
}

