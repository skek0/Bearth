using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public sealed class PointerInputHandler
{
    public event Action<GameObject> HoverTargetChanged;

    readonly PlayerInputActions.PointerControlActions pointerControl;
    readonly LayerMask layerMask;

    Camera mainCam;
    bool enabled;
    bool dragging;
    bool selectRequested;
    ISelectable controllingObj;
    IHoverable currentHover;

    public PointerInputHandler(PlayerInputActions.PointerControlActions pointerControl, LayerMask layerMask)
    {
        this.pointerControl = pointerControl;
        this.layerMask = layerMask;
    }

    public void OnEnable()
    {
        if (enabled) return;
        enabled = true;

        pointerControl.Select.performed += OnSelectStart;
        pointerControl.Select.canceled += OnSelectEnd;
    }

    public void OnDisable()
    {
        if (!enabled) return;
        enabled = false;

        pointerControl.Select.performed -= OnSelectStart;
        pointerControl.Select.canceled -= OnSelectEnd;

        dragging = false;
        selectRequested = false;
        ClearHover();
        ClearCurrentControl();
    }

    /// <summary> InputController.Update에서 매 프레임 호출 </summary>
    public void Tick()
    {
        if (!enabled) return;

        // 게임 입력 차단 중(맵 꺼짐)이면 PointerPos가 (0,0)이므로 처리하지 않음
        if (!pointerControl.enabled || !TryCacheCamera())
        {
            ClearHover();
            return;
        }

        UpdateHover();
        UpdateDrag();
        if (selectRequested)
        {
            selectRequested = false;
            ProcessSelect();
        }
    }

    // 씬이 바뀌면 카메라가 바뀌므로 파괴됐을 때 다시 찾음
    bool TryCacheCamera()
    {
        if (mainCam == null) mainCam = Camera.main;
        return mainCam != null;
    }

    static bool IsPointerOverUI() =>
        EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

    Collider2D OverlapPointer()
    {
        Vector2 screenPos = pointerControl.PointerPos.ReadValue<Vector2>();
        var sp = new Vector3(screenPos.x, screenPos.y, -mainCam.transform.position.z);
        Vector2 worldPos = mainCam.ScreenToWorldPoint(sp);
        return Physics2D.OverlapPoint(worldPos, layerMask);
    }

    void UpdateHover()
    {
        // UI 위에 마우스가 올라가있으면 hover 처리하지 않음
        if (IsPointerOverUI())
        {
            ClearHover();
            return;
        }

        Collider2D col = OverlapPointer();

        IHoverable nextHover = null;
        if (col != null)
            col.TryGetComponent(out nextHover);

        if (currentHover.IsNull()) currentHover = null; // 호버 중 파괴된 경우

        if (ReferenceEquals(currentHover, nextHover))
        {
            currentHover?.OnHoverStay();
            return;
        }

        currentHover?.OnHoverExit();
        currentHover = nextHover;
        if (currentHover != null)
        {
            currentHover.OnHoverEnter();
            HoverTargetChanged?.Invoke(col.gameObject);
        }
    }

    void UpdateDrag()
    {
        // 드래그중인 오브젝트 파괴 고려
        if (controllingObj.IsNull()) return;
        if (!dragging) return;

        Vector2 screenPos = pointerControl.PointerPos.ReadValue<Vector2>();
        controllingObj.OnDrag(screenPos);
    }

    void OnSelectStart(InputAction.CallbackContext ctx)
    {
        selectRequested = true;
    }

    void ProcessSelect()
    {
        ClearCurrentControl();

        if (IsPointerOverUI())
            return;

        dragging = false;

        Collider2D col = OverlapPointer();
        if (col == null)
            return;

        if (!col.TryGetComponent<ISelectable>(out var selectable)
            || selectable == null
            || !selectable.CanSelect)
            return;

        controllingObj = selectable;
        dragging = true;
        controllingObj.OnSelected();
    }

    void OnSelectEnd(InputAction.CallbackContext ctx)
    {
        if (!dragging) return;

        dragging = false;

        if (controllingObj.IsNull()) return;
        controllingObj.OnDeselected();

        ClearCurrentControl();
    }

    void ClearHover()
    {
        if (!currentHover.IsNull()) currentHover.OnHoverExit();
        currentHover = null;
    }

    void ClearCurrentControl() => controllingObj = null;
}