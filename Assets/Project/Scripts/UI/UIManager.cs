using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 씬 전역에서 팝업 UI를 등록/관리하는 싱글톤 매니저.
/// 열린 팝업은 스택으로 관리하며, ESC(UI/Cancel)를 누르면 맨 위 팝업부터 하나씩 닫는다.
/// 열린 팝업이 없을 때 ESC를 누르면 일시정지 팝업을 연다(씬에 PauseManager가 있을 때만).
/// </summary>
public class UIManager : GlobalSingleton<UIManager>
{
    // 관리할 팝업 종류. 새 팝업이 생기면 여기에 enum만 추가하면 됨.
    public enum PopupType
    {
        SaveName,
        Pause,
        // Confirm,
        // Settings,
    }

    [Serializable]
    private struct PopupEntry
    {
        public PopupType type;
        public GameObject prefab;
    }

    [Header("Popup Prefabs")]
    [SerializeField] private List<PopupEntry> popupEntries;

    [Header("팝업이 생성될 부모 (Canvas)")]
    [SerializeField] private Transform popupRoot;

    private readonly Dictionary<PopupType, GameObject> _prefabMap = new();
    private readonly Dictionary<PopupType, Popup> _instances = new();

    // 열린 팝업 스택. 맨 뒤가 가장 위(최근에 연) 팝업.
    // 버튼 등으로 중간 팝업이 닫힐 수도 있어서 Stack 대신 List로 관리.
    private readonly List<Popup> _openStack = new();

    private InputAction _cancelAction;

    public int OpenPopupCount => _openStack.Count;
    public Popup TopPopup => _openStack.Count > 0 ? _openStack[^1] : null;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this) return;

        foreach (var entry in popupEntries)
        {
            _prefabMap[entry.type] = entry.prefab;
        }
    }

    private void Start()
    {
        if (InputController.Instance == null)
        {
            Debug.LogError("[UIManager] InputController가 없어 ESC 입력을 받을 수 없습니다.");
            return;
        }

        _cancelAction = InputController.Instance.Actions.UI.Cancel;
        _cancelAction.performed += OnCancel;
    }

    protected override void OnDestroy()
    {
        if (_cancelAction != null)
            _cancelAction.performed -= OnCancel;
        base.OnDestroy();
    }

    /// <summary>
    /// 팝업을 생성(또는 재사용)하여 스택 맨 위에 올리고 반환한다. 필요한 만큼 GetComponent로 캐스팅해서 사용.
    /// 이미 열려 있는 팝업이면 맨 위로 올린다.
    /// </summary>
    public GameObject ShowPopup(PopupType type)
    {
        if (!_prefabMap.TryGetValue(type, out var prefab))
        {
            Debug.LogError($"[UIManager] {type}에 등록된 프리팹이 없습니다.");
            return null;
        }

        if (!_instances.TryGetValue(type, out var popup) || popup == null)
        {
            var instance = Instantiate(prefab, popupRoot);
            if (!instance.TryGetComponent(out popup))
            {
                Debug.LogError($"[UIManager] {type} 프리팹에 Popup 컴포넌트가 없습니다.");
                Destroy(instance);
                return null;
            }
            _instances[type] = popup;
        }

        _openStack.Remove(popup);
        _openStack.Add(popup);

        popup.transform.SetAsLastSibling(); // 화면상으로도 맨 위에 그리기
        popup.gameObject.SetActive(true);
        return popup.gameObject;
    }

    public void HidePopup(PopupType type)
    {
        if (_instances.TryGetValue(type, out var popup) && popup != null)
        {
            _openStack.Remove(popup);
            popup.gameObject.SetActive(false);
        }
    }

    public bool IsOpen(PopupType type)
    {
        return _instances.TryGetValue(type, out var popup) && popup != null && _openStack.Contains(popup);
    }

    private void OnCancel(InputAction.CallbackContext ctx)
    {
        // 씬 전환 등으로 파괴된 팝업 정리
        _openStack.RemoveAll(p => p == null);

        if (_openStack.Count > 0)
        {
            var top = _openStack[^1];
            if (top.CloseOnEsc)
                top.Close();
            return; // ESC로 닫히지 않는 팝업이 맨 위면 아무것도 하지 않음
        }

        // 열린 팝업이 없으면 일시정지 (PauseManager가 있는 씬에서만)
        if (PauseManager.Instance != null)
            ShowPopup(PopupType.Pause);
    }
}
