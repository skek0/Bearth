using UnityEngine;
using UnityEngine.UI;

public class Popup : UIView
{
    [SerializeField] PopupBackdrop backdrop;

    protected virtual void OnEnable()
    {
        backdrop.Clicked += Cancel;
    }

    protected virtual void OnDisable()
    {
        backdrop.Clicked -= Cancel;
    }

    protected virtual void Cancel() { UIManager.Instance.Close(this); }
}
