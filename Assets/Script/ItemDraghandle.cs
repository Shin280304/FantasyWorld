using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Quản lý thao tác kéo-thả vật phẩm (Drag & Drop) trong UI Inventory.
/// Áp dụng Pattern: UI Event System Handler (Interface Segregation for Event Handling)
/// và CanvasGroup Raycast Toggling (Tối ưu phản hồi sự kiện va chạm UI).
/// </summary>
public class ItemDraghandle : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    // Lưu lại Slot cha ban đầu trước khi bắt đầu kéo
    Transform originalParent;
    
    // Component CanvasGroup dùng để điều chỉnh độ trong suốt và tắt/bật raycast khi kéo
    CanvasGroup canvasGroup;

    void Start()
    {
        // Cache lại component CanvasGroup ngay khi bắt đầu
        canvasGroup = GetComponent<CanvasGroup>();
    }
    
    /// <summary>
    /// Được gọi tự động khi người dùng bắt đầu giữ chuột/tay kéo vật phẩm
    /// </summary>
    public void OnBeginDrag(PointerEventData eventData)
    {
        // 1. Lưu lại ô cha gốc
        originalParent = transform.parent;
        
        // 2. Chuyển vật phẩm lên Canvas gốc (root) để hiển thị trên cùng (không bị các UI khác che)
        transform.SetParent(transform.root);
        
        // 3. Tắt blocksRaycasts để con trỏ chuột có thể xuyên qua vật phẩm, phát hiện được ô Slot bên dưới
        canvasGroup.blocksRaycasts = false;
        
        // 4. Làm mờ nhẹ vật phẩm khi đang kéo (phản hồi thị giác)
        canvasGroup.alpha = 0.6f;
    }

    /// <summary>
    /// Được gọi liên tục trong quá trình di chuyển chuột/tay khi đang kéo
    /// </summary>
    public void OnDrag(PointerEventData eventData)
    {
        // Cập nhật vị trí vật phẩm bám theo con trỏ chuột
        transform.position = eventData.position;
    }

    /// <summary>
    /// Được gọi tự động khi thả chuột/thả tay dừng kéo
    /// </summary>
    public void OnEndDrag(PointerEventData eventData)
    {
        // 1. Khôi phục lại tính năng nhận Raycast và độ đục 100%
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        // 2. Xác định ô Slot được thả vào (nếu có)
        Slot dropSlot = eventData.pointerEnter?.GetComponentInParent<Slot>();
        if(dropSlot != null)
        {
            GameObject dropItem = eventData.pointerEnter;
            if(dropItem == null)
            {
                dropSlot = dropItem.GetComponentInParent<Slot>();
            }
        }
        Slot originalSlot = originalParent.GetComponent<Slot>();

        // 3. Xử lý đổi chỗ hoặc đặt vào Slot mới
        if(dropSlot != null)
        {
            // Nếu Slot đích đã có vật phẩm -> Tráo đổi 2 vật phẩm cho nhau (Swap Pattern)
            if(dropSlot.currentItem != null)
            {
                dropSlot.currentItem.transform.SetParent(originalSlot.transform);
                originalSlot.currentItem = dropSlot.currentItem;
                dropSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            }
            else
            {
                // Slot đích trống -> Ô cũ trở thành trống
                originalSlot.currentItem = null;
            }

            // Chuyển vật phẩm hiện tại vào Slot mới
            transform.SetParent(dropSlot.transform);
            dropSlot.currentItem = gameObject;
        }
        else
        {
            // Thả ra ngoài các Slot hợp lệ -> Quay về ô gốc ban đầu
            transform.SetParent(originalParent);
        }
        
        // Đặt lại tọa độ về chính giữa ô Slot
        GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }
}

