using UnityEngine;

public class MenuController : MonoBehaviour
{
    // Tham chiếu đến Canvas giao diện Menu trong Unity (Menu UI)
    public GameObject menuCanvas;

    // Hàm Start chạy khi bắt đầu vào game
    void Start()
    {
        // Ẩn Menu Canvas đi khi mới bắt đầu game
        if (menuCanvas != null)
        {
            menuCanvas.SetActive(false);
        }
    }

    // Hàm Update kiểm tra thao tác phím người chơi mỗi khung hình
    void Update()
    {
        // Khi người chơi nhấn phím Tab trên bàn phím
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (menuCanvas != null)
            {
                // Bật/tắt giao diện Menu (đổi trạng thái ngược lại với trạng thái hiện tại)
                menuCanvas.SetActive(!menuCanvas.activeSelf);
            }
        }
    }
}

