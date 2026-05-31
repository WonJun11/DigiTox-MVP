using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// NFC 태그 감지 시 전체화면 블로킹 오버레이를 표시/해제합니다.
///
/// [씬 설정]
/// - Canvas (Screen Space - Overlay, Sort Order 999)
///   └── BlockingPanel (Image, 전체화면, 반투명 검정)
///       ├── ModeLabel    (TextMeshProUGUI) ← 모드 이름
///       ├── TimerText    (TextMeshProUGUI) ← 타이머
///       └── UnlockButton (Button)         ← 해제 버튼 (NFC 재태그 시뮬레이션)
/// </summary>
public class BlockingScreenController : MonoBehaviour
{
    [Header("UI 레퍼런스")]
    [SerializeField] private GameObject blockingPanel;
    [SerializeField] private TextMeshProUGUI modeLabelText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Button unlockButton;

    [Header("설정")]
    [SerializeField] private string modeName = "공부 모드";

    private FocusTimer _timer;
    private bool _isBlocking = false;

    void Awake()
    {
        _timer = GetComponent<FocusTimer>();
        if (_timer == null)
            _timer = gameObject.AddComponent<FocusTimer>();

        // 시작 시 블로킹 패널 숨김
        blockingPanel.SetActive(false);

        // 버튼 이벤트 연결
        if (unlockButton != null)
            unlockButton.onClick.AddListener(OnUnlockPressed);
    }

    void OnEnable()
    {
        NFCManager.OnNFCTagDetected += HandleNFCTag;
        FocusTimer.OnTimerTick += UpdateTimerDisplay;
    }

    void OnDisable()
    {
        NFCManager.OnNFCTagDetected -= HandleNFCTag;
        FocusTimer.OnTimerTick -= UpdateTimerDisplay;
    }

    // ──────────────────────────────────────
    //  NFC 핸들러
    // ──────────────────────────────────────

    private void HandleNFCTag()
    {
        if (!_isBlocking)
            ShowBlockingScreen();
        else
            HideBlockingScreen();
    }

    // ──────────────────────────────────────
    //  블로킹 화면 표시 / 해제
    // ──────────────────────────────────────

    public void ShowBlockingScreen()
    {
        _isBlocking = true;
        blockingPanel.SetActive(true);

        if (modeLabelText != null)
            modeLabelText.text = modeName;

        _timer.StartTimer();

        // 상태바 숨기기 (Android 전체화면)
#if UNITY_ANDROID && !UNITY_EDITOR
        Screen.fullScreen = true;
        AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        AndroidJavaObject window = activity.Call<AndroidJavaObject>("getWindow");
        window.Call("addFlags", 0x00000400); // FLAG_KEEP_SCREEN_ON
#endif

        Debug.Log("[BlockingScreen] 블로킹 화면 활성화");
    }

    public void HideBlockingScreen()
    {
        _isBlocking = false;
        blockingPanel.SetActive(false);
        _timer.StopTimer();

        Debug.Log($"[BlockingScreen] 블로킹 해제 - 집중 시간: {_timer.GetFormattedTime()}");
    }

    // ──────────────────────────────────────
    //  UI 업데이트
    // ──────────────────────────────────────

    private void UpdateTimerDisplay(string formattedTime)
    {
        if (timerText != null)
            timerText.text = formattedTime;
    }

    private void OnUnlockPressed()
    {
        // 버튼으로 NFC 재태그를 시뮬레이션 (에디터/데모용)
        HideBlockingScreen();
    }
}
