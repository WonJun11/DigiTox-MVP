using UnityEngine;
using System;

/// <summary>
/// 집중 시간을 카운트업하는 타이머입니다.
/// BlockingScreenController와 같은 GameObject에 붙여서 사용합니다.
/// </summary>
public class FocusTimer : MonoBehaviour
{
    /// <summary>매 초 포맷된 시간 문자열(HH:MM:SS)을 전달하는 이벤트</summary>
    public static event Action<string> OnTimerTick;

    private float _elapsed = 0f;
    private bool _running = false;

    // ──────────────────────────────────────
    //  제어
    // ──────────────────────────────────────

    public void StartTimer()
    {
        _elapsed = 0f;
        _running = true;
        // 즉시 0초 표시
        OnTimerTick?.Invoke(FormatTime(0f));
    }

    public void StopTimer()
    {
        _running = false;
    }

    public void ResetTimer()
    {
        _elapsed = 0f;
        OnTimerTick?.Invoke(FormatTime(0f));
    }

    // ──────────────────────────────────────
    //  업데이트
    // ──────────────────────────────────────

    void Update()
    {
        if (!_running) return;

        float before = _elapsed;
        _elapsed += Time.deltaTime;

        // 초가 바뀔 때만 이벤트 발생 (매 프레임 UI 갱신 방지)
        if (Mathf.FloorToInt(_elapsed) != Mathf.FloorToInt(before))
            OnTimerTick?.Invoke(FormatTime(_elapsed));
    }

    // ──────────────────────────────────────
    //  유틸
    // ──────────────────────────────────────

    public string GetFormattedTime() => FormatTime(_elapsed);

    public float GetElapsedSeconds() => _elapsed;

    private static string FormatTime(float seconds)
    {
        int total = Mathf.FloorToInt(seconds);
        int h = total / 3600;
        int m = (total % 3600) / 60;
        int s = total % 60;
        return $"{h:D2}:{m:D2}:{s:D2}";
    }
}
