using UnityEngine;
using Unity.Cinemachine; // Thư viện Cinemachine điều khiển camera

public class MapTransition : MonoBehaviour
{
    // PolygonCollider2D chứa vùng giới hạn camera của khu vực/bản đồ mới
    [SerializeField] PolygonCollider2D mapBoundry;

    // Hướng dịch chuyển nhân vật khi đi qua cổng/điểm chuyển bản đồ (Lên, Xuống, Trái, Phải)
    [SerializeField] Direction direction;

    // Khoảng cách dịch chuyển cộng thêm khi qua màn (mặc định 3 đơn vị)
    [SerializeField] float additivePos = 3f;

    // Thành phần CinemachineConfiner2D để giới hạn camera không ra ngoài bản đồ
    CinemachineConfiner2D confiner;

    // Danh sách các hướng chuyển map
    enum Direction { Up, Down, Left, Right }
    
    // Hàm Awake chạy khi GameObject vừa được khởi tạo
    private void Awake()
    {
        // Tìm CinemachineConfiner2D trong Scene để điều khiển camera
        confiner = Object.FindFirstObjectByType<CinemachineConfiner2D>();
    }

    // Hàm sự kiện khi có một Collider chui vào vùng Trigger của điểm chuyển map
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra xem đối tượng va chạm có phải là Nhân vật (Tag "Player") không
        if (collision.gameObject.CompareTag("Player"))
        {
            // 1. Cập nhật lại khung giới hạn camera cho bản đồ mới
            if (confiner != null)
            {
                confiner.BoundingShape2D = mapBoundry;
            }

            // 2. Đẩy nhân vật dịch tới một khoảng để đi hẳn sang khu vực mới
            UpdatePlayerPosition(collision.gameObject);
        }
    }

    /// <summary>
    /// Hàm tính toán lại và cập nhật vị trí mới cho nhân vật dựa trên hướng chuyển bản đồ
    /// </summary>
    private void UpdatePlayerPosition(GameObject player)
    {
        Vector3 newPos = player.transform.position;

        // Dịch chuyển nhân vật theo từng hướng tương ứng
        switch (direction)
        {
            case Direction.Up:
                newPos.y += additivePos;
                break;
            case Direction.Down:
                newPos.y -= additivePos;
                break;
            case Direction.Left:
                newPos.x += additivePos;
                break;
            case Direction.Right:
                newPos.x -= additivePos;
                break;
        }

        // Cập nhật vị trí mới cho Player
        player.transform.position = newPos;
    }
}

