using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Tên scene game sẽ được load khi bấm PLAY (phải có trong Build Settings)
    public string gameSceneName = "SampleScene";

    // Panel chính chứa các nút PLAY / SETTINGS / QUIT
    public GameObject mainPanel;

    // Panel cài đặt (ẩn khi mới vào menu)
    public GameObject settingsPanel;

    // Chữ hiển thị trạng thái âm thanh và toàn màn hình trong panel cài đặt
    public TMP_Text soundLabel;
    public TMP_Text fullscreenLabel;

    // Nút được chọn sẵn khi mở mỗi panel (để điều khiển bằng bàn phím / tay cầm)
    public GameObject mainFirstSelected;
    public GameObject settingsFirstSelected;

    private const string SoundKey = "SoundOn";

    void Start()
    {
        // Áp dụng cài đặt âm thanh đã lưu
        AudioListener.volume = IsSoundOn() ? 1f : 0f;
        ShowMain();
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenSettings()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
        RefreshLabels();
        Select(settingsFirstSelected);
    }

    public void CloseSettings()
    {
        ShowMain();
    }

    public void ToggleSound()
    {
        bool soundOn = !IsSoundOn();
        PlayerPrefs.SetInt(SoundKey, soundOn ? 1 : 0);
        PlayerPrefs.Save();
        AudioListener.volume = soundOn ? 1f : 0f;
        RefreshLabels();
    }

    public void ToggleFullscreen()
    {
        Screen.fullScreen = !Screen.fullScreen;
        // Screen.fullScreen chỉ đổi ở frame sau, nên hiển thị trạng thái mới ngay
        if (fullscreenLabel != null)
            fullscreenLabel.text = Screen.fullScreen ? "FULLSCREEN: OFF" : "FULLSCREEN: ON";
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ShowMain()
    {
        if (mainPanel != null) mainPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        Select(mainFirstSelected);
    }

    private void Select(GameObject target)
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(target);
    }

    private bool IsSoundOn()
    {
        return PlayerPrefs.GetInt(SoundKey, 1) == 1;
    }

    private void RefreshLabels()
    {
        if (soundLabel != null)
            soundLabel.text = IsSoundOn() ? "SOUND: ON" : "SOUND: OFF";
        if (fullscreenLabel != null)
            fullscreenLabel.text = Screen.fullScreen ? "FULLSCREEN: ON" : "FULLSCREEN: OFF";
    }
}
