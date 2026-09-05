# BÁO CÁO CÁC PATTERN TỐI ƯU GAME & ĐỌC ĐOẠN COMMENT CODE TRONG DỰ ÁN

Tài liệu này tổng hợp toàn bộ các **Design Patterns & Game Optimization Patterns** (Mẫu thiết kế & Tối ưu hiệu năng game) được áp dụng trong codebase của dự án `MyTopDownGame`, đi kèm hướng dẫn chi tiết và các đề xuất tối ưu nâng cao.

---

## I. TỔNG QUAN CÁC GAME OPTIMIZATION PATTERNS TRONG CODE

### 1. Dictionary Lookup Pattern (Tra cứu dữ liệu độ phức tạp \(O(1)\))
* **File áp dụng:** `ItemDictionary.cs`
* **Nguyên lý:** Thay vì lưu danh sách vật phẩm dưới dạng `List<Item>` và dùng vòng lặp `for`/`Find` với độ phức tạp \(O(N)\) mỗi khi cần tìm 1 vật phẩm theo ID, code sử dụng `Dictionary<int, GameObject>`.
* **Lợi ích tối ưu:** Truy xuất Prefab vật phẩm theo ID với độ phức tạp thời gian **\(O(1)\)** (hằng số), giúp game không bị sụt giảm FPS khi số lượng vật phẩm trong từ điển tăng lên hàng trăm/hàng ngàn items.

---

### 2. Event-Driven Input Pattern (Xử lý đầu vào theo sự kiện)
* **File áp dụng:** `PlayerController.cs`
* **Nguyên lý:** Sử dụng **Unity Input System** mới (`UnityEngine.InputSystem`) thông qua hàm sự kiện `Move(InputAction.CallbackContext context)`.
* **Lợi ích tối ưu:** 
  * Loại bỏ việc gọi liên tục `Input.GetKey()` hoặc kiểm tra phím trong hàm `Update()` mỗi khung hình khi người chơi không thao tác.
  * Chỉ tính toán và cập nhật giá trị Vector `moveInput` cũng như trạng thái Animation khi người chơi bấm hoặc thả phím (`context.canceled`).

---

### 3. Component Caching Pattern (Cache thành phần trong Awake/Start)
* **File áp dụng:** `PlayerController.cs`, `MapTransition.cs`, `ItemDraghandle.cs`
* **Nguyên lý:** Tìm kiếm và lưu trữ (cache) các tham chiếu đến các Component nặng (`Rigidbody2D`, `Animator`, `CanvasGroup`, `CinemachineConfiner2D`) ngay trong hàm khởi tạo `Start()` hoặc `Awake()`.
* **Lợi ích tối ưu:** Tránh việc gọi hàm `GetComponent<T>()` hoặc `FindFirstObjectByType<T>()` bên trong hàm `Update()` hay khi xử lý va chạm liên tục. Hàm `GetComponent` tốn chi phí CPU nếu gọi nhiều lần trong khung hình.

---

### 4. DTO / Serialization Pattern (Tách biệt Dữ liệu và Logic)
* **File áp dụng:** `SaveData.cs` & `SaveController.cs`
* **Nguyên lý:** Sử dụng lớp trung gian `SaveData` đánh dấu `[System.Serializable]` làm **Data Transfer Object (DTO)** để chứa các thông tin thuần dữ liệu (`Vector3 playerPosition`, `string mapBoundry`) không phụ thuộc vào `MonoBehaviour`.
* **Lợi ích tối ưu:**
  * Giảm dung lượng file Save JSON và chi phí chuyển đổi (Serialization/Deserialization) của `JsonUtility`.
  * Tránh tình trạng lưu dư thừa các biến logic runtime không cần thiết.

---

### 5. UI Event System & CanvasGroup Raycast Toggling Pattern
* **File áp dụng:** `ItemDraghandle.cs`
* **Nguyên lý:** 
  * Sử dụng các Interface sự kiện UI chuẩn của Unity (`IBeginDragHandler`, `IDragHandler`, `IEndDragHandler`).
  * Tắt `canvasGroup.blocksRaycasts = false` khi bắt đầu kéo để con trỏ chuột có thể đâm xuyên qua item hiện tại và phát hiện ô `Slot` bên dưới (Pointer Enter).
* **Lợi ích tối ưu:** 
  * Loại bỏ hoàn toàn việc phải Raycast thủ công trong `Update()` hoặc tự tính khoảng cách UI bằng toán học.
  * Phản hồi sự kiện kéo thả cực kỳ mượt mà và chuẩn xác theo chuẩn EventSystem của Unity.

---

### 6. UI Slot Swap Pattern (Tráo đổi vị trí UI mượt mà)
* **File áp dụng:** `ItemDraghandle.cs`
* **Nguyên lý:** Xử lý việc đổi chỗ 2 vật phẩm giữa 2 ô `Slot` thông qua việc hoán đổi `transform.SetParent()` và cập nhật tham chiếu `currentItem`.
* **Lợi ích tối ưu:** Đặt lại vị trí tương đối `anchoredPosition = Vector2.zero` giúp vật phẩm tự động căn lề vào giữa ô Slot mà không cần tính toán tọa độ thế giới (World Position) phức tạp.

---

## II. DANH SÁCH CHI TIẾT TẤT CẢ FILE CODE VÀ CHÚ THÍCH (COMMENTS)

Dưới đây là danh sách toàn bộ các file C# trong dự án đã được bổ sung đầy đủ comment chi tiết:

### 1. [Item.cs](file:///c:/Users/Laptop/MyTopDownGame/Assets/Script/Item.cs)
```csharp
using UnityEngine;

/// <summary>
/// Component đại diện cho một vật phẩm (Item) trong game.
/// Chứa thông tin nhận dạng cơ bản như ID vật phẩm.
/// </summary>
public class Item : MonoBehaviour
{
    // ID duy nhất của vật phẩm để tra cứu trong ItemDictionary
    public int ID;
}
```

---

### 2. [Slot.cs](file:///c:/Users/Laptop/MyTopDownGame/Assets/Script/Slot.cs)
```csharp
using UnityEngine;

/// <summary>
/// Component quản lý một ô chứa vật phẩm (Slot) trong giao diện Inventory.
/// </summary>
public class Slot : MonoBehaviour
{
    // Chứa tham chiếu đến GameObject vật phẩm hiện đang nằm trong ô này (nếu có)
    public GameObject currentItem;
}
```

---

### 3. [InventoryController.cs](file:///c:/Users/Laptop/MyTopDownGame/Assets/Script/InventoryController.cs)
```csharp
using UnityEngine;

/// <summary>
/// Component điều khiển việc tạo lập và khởi tạo giao diện Inventory (Túi đồ).
/// Tự động sinh ra các ô chứa (Slot) và gán các vật phẩm ban đầu vào từng Slot.
/// </summary>
public class InventoryController : MonoBehaviour
{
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
        // Khởi tạo số lượng Slot theo slotCount cấu hình
        for(int i = 0; i < slotCount; i++)
        {
            // Sinh ra một Slot mới và gán vào làm con của inventoryPanel
            Slot slot = Instantiate(slotPrefabs, inventoryPanel.transform).GetComponent<Slot>();
            
            // Nếu còn vật phẩm trong danh sách itemPrefabs thì sinh vật phẩm đặt vào Slot
            if(i < itemPrefabs.Length)
            {
                GameObject item = Instantiate(itemPrefabs[i], slot.transform);
                // Đặt vị trí UI của item về tâm ô Slot
                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                // Cập nhật tham chiếu vật phẩm cho Slot
                slot.currentItem = item;
            }
        }   
    }
}
```

---

### 4. [ItemDictionary.cs](file:///c:/Users/Laptop/MyTopDownGame/Assets/Script/ItemDictionary.cs)
```csharp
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
```

---

### 5. [ItemDraghandle.cs](file:///c:/Users/Laptop/MyTopDownGame/Assets/Script/ItemDraghandle.cs)
```csharp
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
```

---

### 6. [PlayerController.cs](file:///c:/Users/Laptop/MyTopDownGame/Assets/Script/PlayerController.cs)
```csharp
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
```

---

### 7. [SaveController.cs](file:///c:/Users/Laptop/MyTopDownGame/Assets/Script/SaveController.cs)
```csharp
using UnityEngine;
using System.IO; // Thư viện đọc/ghi file hệ thống (File, Path)
using Unity.Cinemachine; // Thư viện camera Cinemachine của Unity

public class SaveController : MonoBehaviour
{
    // Biến lưu trữ đường dẫn thư mục tuyệt đối đến file saveData.json trên đĩa cứng
    private string saveLocation;

    // Hàm Start chạy 1 lần khi game mới khởi chạy
    void Start()
    {
        // Tạo đường dẫn chuẩn trỏ tới file "saveData.json" trong thư mục dữ liệu bền vững (persistentDataPath)
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");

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
        SaveData saveData = new SaveData
        {
            playerPosition = player != null ? player.transform.position : Vector3.zero,
            mapBoundry = currentMapBoundry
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
```

---

### 8. [MapTransition.cs](file:///c:/Users/Laptop/MyTopDownGame/Assets/Script/MapTransition.cs)
```csharp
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
```

---

## III. ĐỀ XUẤT CÁC PATTERN TỐI ƯU THÊM CHO TƯƠNG LAI

1. **Singleton Pattern (Mẫu đơn thể):**
   * Nên áp dụng cho `SaveController` và `ItemDictionary` (ví dụ: `SaveController.Instance`, `ItemDictionary.Instance`).
   * Giúp các script khác có thể gọi hàm dễ dàng mà không cần dùng `GameObject.Find()` hay `FindFirstObjectByType()`.

2. **Object Pooling Pattern (Quản lý và tái sử dụng đối tượng):**
   * Hiện tại `InventoryController.cs` dùng `Instantiate()` trực tiếp. Khi game có nhặt/thả item rơi trên mặt đất nhiều lần, việc `Instantiate()` và `Destroy()` liên tục sẽ gây rác bộ nhớ (Garbage Collection spikes).
   * Dùng Object Pool sẽ lưu sẵn danh sách Object và tái sử dụng bằng `SetActive(true/false)`.
