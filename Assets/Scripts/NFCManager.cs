using UnityEngine;
using System;

/// <summary>
/// Android NFC 태그를 감지하여 OnNFCTagDetected 이벤트를 발생시킵니다.
/// 에디터에서는 SimulateNFC() 메서드로 테스트할 수 있습니다.
/// </summary>
public class NFCManager : MonoBehaviour
{
    public static NFCManager Instance { get; private set; }

    /// <summary>NFC 태그가 감지될 때 발생하는 이벤트</summary>
    public static event Action OnNFCTagDetected;

#if UNITY_ANDROID && !UNITY_EDITOR
    private AndroidJavaObject _currentActivity;
    private string _lastProcessedAction = "";
#endif

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        _currentActivity = new AndroidJavaClass("com.unity3d.player.UnityPlayer")
            .GetStatic<AndroidJavaObject>("currentActivity");
#endif
    }

    /// <summary>
    /// 앱이 포커스를 받을 때(NFC 태그로 앱이 열릴 때 포함) intent를 확인합니다.
    /// </summary>
    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
            CheckNFCIntent();
    }

    private void CheckNFCIntent()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            AndroidJavaObject intent = _currentActivity.Call<AndroidJavaObject>("getIntent");
            if (intent == null) return;

            string action = intent.Call<string>("getAction");
            if (string.IsNullOrEmpty(action)) return;

            bool isNFCAction =
                action == "android.nfc.action.NDEF_DISCOVERED" ||
                action == "android.nfc.action.TAG_DISCOVERED"  ||
                action == "android.nfc.action.TECH_DISCOVERED";

            if (isNFCAction && action != _lastProcessedAction)
            {
                _lastProcessedAction = action;

                // 중복 트리거 방지 – intent action 초기화
                intent.Call("setAction", "android.intent.action.MAIN");

                Debug.Log($"[NFCManager] NFC 태그 감지: {action}");
                OnNFCTagDetected?.Invoke();
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"[NFCManager] NFC 읽기 오류: {e.Message}");
        }
#endif
    }

    // ──────────────────────────────────────
    //  에디터 / 테스트용 시뮬레이션
    // ──────────────────────────────────────

    /// <summary>
    /// 에디터나 빌드에서 버튼으로 NFC 태그를 시뮬레이션합니다.
    /// </summary>
    [ContextMenu("Simulate NFC Tag")]
    public void SimulateNFC()
    {
        Debug.Log("[NFCManager] NFC 시뮬레이션 실행");
        OnNFCTagDetected?.Invoke();
    }
}
