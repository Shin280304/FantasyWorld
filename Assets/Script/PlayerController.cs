using UnityEngine;
using UnityEngine.InputSystem; // Thư viện Input System mới của Unity

public class PlayerController : MonoBehaviour
{
    // Tốc độ di chuyển của nhân vật (có thể tùy chỉnh trong Unity Inspector)
    [SerializeField] private float moveSpeed = 5f;

    // Component Rigidbody2D dùng để xử lý vật lý và di chuyển nhân vật
    private Rigidbody2D rb;

    // Lữu trữ hướng di chuyển nhập từ bàn phím/tay cầm (Vector2: x, y)
    private Vector2 moveInput;

    // Component Animator để quản lý và điều khiển hoạt ảnh (Animation) nhân vật
    private Animator animator;

    // Hàm Start khởi tạo và lấy các Component gắn trên nhân vật
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Hàm Update chạy liên tục mỗi khung hình (Frame)
    void Update()
    {
        // Gán vận tốc di chuyển cho Rigidbody2D dựa trên hướng input * tốc độ
        rb.linearVelocity = moveInput * moveSpeed;
    }
    
    /// <summary>
    /// Hàm xử lý sự kiện di chuyển, được gọi từ Unity Input System (Player Input)
    /// </summary>
    public void Move(InputAction.CallbackContext context)
    {
        // Khi bắt đầu hoặc đang bấm phím di chuyển: Bật animation đi bộ
        animator.SetBool("isWalking", true);

        // Khi người chơi thả phím di chuyển ra (canceled)
        if (context.canceled)
        {
            // Tắt animation đi bộ
            animator.SetBool("isWalking", false);
            // Lưu lại hướng nhìn cuối cùng để nhân vật giữ nguyên hướng khi đứng yên
            animator.SetFloat("LastInputX", moveInput.x);
            animator.SetFloat("LastInputY", moveInput.y);
        }
        
        // Đọc giá trị đầu vào hướng di chuyển (trục X và Y)
        moveInput = context.ReadValue<Vector2>();
        
        // Truyền giá trị hướng di chuyển vào Animator để chuyển tiếp animation phù hợp (Lên, Xuống, Trái, Phải)
        animator.SetFloat("InputX", moveInput.x);
        animator.SetFloat("InputY", moveInput.y);
    }
}

