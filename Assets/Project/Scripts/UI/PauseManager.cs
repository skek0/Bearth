using System;
using UnityEngine;

/// <summary>
/// Game 씬 전용 일시정지 관리자. 씬에 배치되어 있어야 ESC 일시정지가 동작한다.
/// 일시정지 중에는 Time.timeScale = 0 이고, 플레이어 조작(Player)과 카메라 줌(Camera) 입력이 꺼진다.
/// </summary>
public class PauseManager : SceneSingleton<PauseManager>
{
    public bool IsPaused { get; private set; }

    public event Action<bool> PauseChanged;

    private float _prevTimeScale = 1f;

    public void Pause()
    {
        if (IsPaused) return;
        IsPaused = true;

        _prevTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        SetGameplayInput(false);

        PauseChanged?.Invoke(true);
    }

    public void Resume()
    {
        if (!IsPaused) return;
        IsPaused = false;

        Time.timeScale = _prevTimeScale;
        SetGameplayInput(true);

        PauseChanged?.Invoke(false);
    }

    protected override void OnDestroy()
    {
        // 일시정지 상태로 씬이 내려가도 시간/입력이 멈춘 채 남지 않도록 복구
        Resume();
        base.OnDestroy();
    }

    private static void SetGameplayInput(bool enabled)
    {
        if (InputController.Instance == null) return;
        var actions = InputController.Instance.Actions;
        if (enabled)
        {
            actions.Player.Enable();
            actions.Camera.Enable();
        }
        else
        {
            actions.Player.Disable();
            actions.Camera.Disable();
        }
    }
}
