using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 일시정지 팝업. 열려 있는 동안 게임이 멈추고, 닫히면(ESC/계속하기/배경 클릭) 재개된다.
/// </summary>
public class PausePopup : Popup
{
    [SerializeField] Button resumeButton;

    protected override void OnEnable()
    {
        base.OnEnable();
        if (resumeButton != null) resumeButton.onClick.AddListener(Cancel);
        if (PauseManager.Instance != null) PauseManager.Instance.Pause();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (resumeButton != null) resumeButton.onClick.RemoveListener(Cancel);
        if (PauseManager.Instance != null) PauseManager.Instance.Resume();
    }
}
