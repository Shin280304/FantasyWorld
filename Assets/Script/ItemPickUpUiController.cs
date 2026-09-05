using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

/// <summary>
/// Quản lý giao diện thông báo (UI Popup) khi nhặt vật phẩm.
/// Áp dụng Pattern: Singleton (Khởi tạo duy nhất) và Queue FIFO (Hàng đợi giới hạn số lượng thông báo).
/// </summary>
public class ItemPickUpUiController : MonoBehaviour
{
    // Singleton Instance cho phép các script khác (như Item.cs) gọi trực tiếp thông qua ItemPickUpUiController.Instance
    public static ItemPickUpUiController Instance { get; private set; }
    
    // UI Prefab của khung thông báo nhặt vật phẩm
    public GameObject popupPrefab;
    
    // Số lượng thông báo tối đa hiển thị cùng lúc trên màn hình (vượt quá sẽ xóa cái cũ nhất)
    public int maxPopups = 5;
    
    // Thời gian thông báo hiển thị trước khi bắt đầu mờ dần (tính bằng giây)
    public float popupDuration = 3f;

    // Hàng đợi (Queue) quản lý danh sách các Popup đang hiển thị (Vào trước - Ra trước / FIFO)
    private readonly Queue<GameObject> activePopups = new();

    private void Awake()
    {
        // Khởi tạo Singleton: Đảm bảo chỉ có 1 UI Controller duy nhất tồn tại trong game
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.LogError("Cảnh báo: Có nhiều hơn 1 ItemPickUpUiController trong Scene!");
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Hàm hiển thị khung thông báo Popup khi người chơi nhặt vật phẩm
    /// </summary>
    /// <param name="itemName">Tên vật phẩm nhặt được</param>
    /// <param name="itemIcon">Hình ảnh Icon đại diện của vật phẩm</param>
    public void ShowItemPopUp(string itemName, Sprite itemIcon)
    {
        // 1. Sinh ra (Instantiate) một khung Popup UI mới làm con của UI Container này
        GameObject newPopup = Instantiate(popupPrefab, transform);
        
        // 2. Gán tên vật phẩm vào thành phần văn bản TextMeshPro
        newPopup.GetComponentInChildren<TMP_Text>().text = itemName;
        
        // 3. Tìm thành phần Image có tên "ItemIcon" trong Popup để gán hình ảnh vật phẩm
        Image itemImage = newPopup.transform.Find("ItemIcon")?.GetComponent<Image>();
        if (itemImage != null)
        {
            itemImage.sprite = itemIcon;
        }

        // 4. Thêm Popup mới vừa tạo vào hàng đợi (Queue)
        activePopups.Enqueue(newPopup);

        // 5. Nếu số lượng Popup vượt quá maxPopups cho phép -> Xóa ngay Popup cũ nhất ở đầu hàng đợi (Dequeue)
        if (activePopups.Count > maxPopups)
        {
            Destroy(activePopups.Dequeue());
        }        

        // 6. Chạy Coroutine xử lý đếm ngược thời gian và hiệu ứng mờ dần (Fade Out) rồi hủy Popup
        StartCoroutine(FadeOutDestroy(newPopup));
    }

    /// <summary>
    /// Coroutine xử lý chờ hết thời gian hiển thị, làm mờ dần độ trong suốt (Alpha) và hủy Popup
    /// </summary>
    private IEnumerator FadeOutDestroy(GameObject popup)
    {
        // Chờ khoảng thời gian popupDuration (ví dụ: 3 giây)
        yield return new WaitForSeconds(popupDuration);
        
        // Kiểm tra an toàn: Nếu Popup đã bị hủy trước đó (do vượt maxPopups) thì thoát hàm
        if (popup == null) yield break;

        // Lấy CanvasGroup của Popup để điều chỉnh độ trong suốt (alpha)
        CanvasGroup canvasGroup = popup.GetComponent<CanvasGroup>();
        
        // Thực hiện hiệu ứng làm mờ dần từ 1.0 (rõ) về 0.0 (trong suốt) trong vòng 1 giây
        for (float timePassed = 0f; timePassed < 1f; timePassed += Time.deltaTime)
        {
            if (popup == null) yield break;
            
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f - timePassed;
            }
            
            yield return null; // Chờ sang khung hình (frame) tiếp theo
        }

        // Hủy hoàn toàn GameObject Popup sau khi đã làm mờ xong
        if (popup != null)
        {
            Destroy(popup);
        }
    }
}

