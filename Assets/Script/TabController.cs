using UnityEngine;
using UnityEngine.UI; // Thư viện làm việc với các phần tử UI của Unity (Image, Text, Button...)

public class TabController : MonoBehaviour
{
    // Mảng chứa các hình ảnh Nút bấm Tab (Player, Inventory, Map, Setting...)
    public Image[] tabImages;

    // Mảng chứa các trang nội dung tương ứng với từng Tab
    public GameObject[] pages;

    // Hàm Start chạy khi bắt đầu
    void Start()
    {
        // Mặc định chọn và hiển thị Tab đầu tiên (index 0)
        ActiveTab(0);
    }

    /// <summary>
    /// Hàm chuyển đổi Tab khi người chơi bấm vào từng nút Tab
    /// </summary>
    /// <param name="tabNo">Thứ tự trang Tab cần kích hoạt (0, 1, 2, 3...)</param>
    public void ActiveTab(int tabNo)
    {
        // Duyệt qua tất cả các trang Tab hiện có
        for (int i = 0; i < pages.Length; i++)
        {
            // Ẩn tất cả các trang
            pages[i].SetActive(false);

            // Đổi màu hình ảnh nút Tab chưa được chọn thành màu xám
            tabImages[i].color = Color.grey;
        }

        // Bật duy nhất trang Tab được người chơi chọn
        pages[tabNo].SetActive(true);

        // Đổi màu nút Tab đang chọn thành màu sáng/trắng nổi bật
        tabImages[tabNo].color = Color.white;
    }
}

