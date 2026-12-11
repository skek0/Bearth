using UnityEngine.InputSystem;

public sealed class UIInputHandler
{
    readonly InputController input;
    readonly UIManager uiManager;
    readonly PlayerInputActions.UIActions ui;
    bool enabled;

    public UIInputHandler(InputController input, UIManager uiManager)
    {
        this.input = input;
        this.uiManager = uiManager;
        ui = input.Actions.UI;
    }

    public void OnEnable()
    {
        if (enabled) return;
        enabled = true;

        ui.Cancel.performed += OnCancel;
        uiManager.InputBlockingChanged += OnBlockingChanged;
    }

    public void OnDisable()
    {
        if (!enabled) return;
        enabled = false;

        ui.Cancel.performed -= OnCancel;
        uiManager.InputBlockingChanged -= OnBlockingChanged;
    }

    void OnCancel(InputAction.CallbackContext ctx)
    {
        if (!uiManager.CloseTop())
        {
            // 닫을 UI가 없음 → 게임 메뉴 열기 등
        }
    }

    void OnBlockingChanged(bool blocking) => input.SetGameplayInput(!blocking);
}