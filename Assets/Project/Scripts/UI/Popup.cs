using UnityEngine;
using UnityEngine.UI;

public class Popup : MonoBehaviour
{
    [SerializeField] protected UIManager.PopupType popupType;
    [SerializeField] PopupBackdrop backdrop;

    [Tooltip("ESC로 닫을 수 있는지 여부. 끄면 맨 위에 있을 때 ESC가 무시된다.")]
    [SerializeField] bool closeOnEsc = true;

    public UIManager.PopupType PopupType => popupType;
    public bool CloseOnEsc => closeOnEsc;

    protected virtual void OnEnable()
    {
        if (backdrop != null) backdrop.Clicked += Cancel;
    }

    protected virtual void OnDisable()
    {
        if (backdrop != null) backdrop.Clicked -= Cancel;
    }

    /// <summary>
    /// 외부(UIManager의 ESC 처리 등)에서 팝업을 닫을 때 호출.
    /// </summary>
    public void Close() { Cancel(); }

    protected virtual void Cancel() { UIManager.Instance.HidePopup(popupType); }
}
