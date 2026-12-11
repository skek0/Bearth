using System;
using Unity.VisualScripting;
using UnityEngine;

public enum UILayer { HUD, Window, Fullscreen, Modal } // 아래 → 위 순서

public abstract class UIView : MonoBehaviour
{
    [SerializeField] UILayer uiLayer = UILayer.Window;
    public UILayer UILayer => uiLayer;

    public event Action<UIView> Closed;

    /// <summary> false면 ESC로 닫히지 않음 (ESC 입력은 소비) </summary>
    public virtual bool CanCloseByEscape => true;

    internal void Open() { gameObject.SetActive(true); OnOpen(); }
    internal void Hide() { OnClose(); gameObject.SetActive(false); Closed?.Invoke(this); }

    protected virtual void OnOpen() { }
    protected virtual void OnClose() { }

    public void Close() => UIManager.Instance.Close(this);
}