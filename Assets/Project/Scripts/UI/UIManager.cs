using System;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : GlobalSingleton<UIManager>
{
    public event Action<bool> InputBlockingChanged;

    [SerializeField] List<UIView> prefabs;

    [Header("UILayer Roots (Hierarchy 순서 = 그려지는 순서)")]
    [SerializeField] Transform hudRoot;
    [SerializeField] Transform windowRoot;
    [SerializeField] Transform fullscreenRoot;
    [SerializeField] Transform modalRoot;

    readonly Dictionary<Type, UIView> _prefabMap = new();
    readonly Dictionary<Type, UIView> _instances = new();
    readonly List<UIView> _openOrder = new(); // 마지막 = 최근

    bool _blocking;

    protected override void Awake()
    {
        base.Awake();
        foreach (var p in prefabs) _prefabMap[p.GetType()] = p;
    }

    public T Show<T>() where T : UIView
    {
        var view = GetOrCreate<T>();
        if (view == null) return null;

        bool alreadyOpen = _openOrder.Remove(view);
        _openOrder.Add(view);
        view.transform.SetAsLastSibling(); // 맨 앞으로
        if (!alreadyOpen) view.Open();

        RefreshWindowVisibility();
        return view;
    }

    public void Close(UIView view)
    {
        if (!_openOrder.Remove(view)) return;
        view.Hide();
        RefreshWindowVisibility();
    }

    /// <summary> ESC 처리. 닫을 게 없으면 false → 호출 측에서 게임 메뉴 열기 등 </summary>
    public bool CloseTop()
    {
        if (_openOrder.Count == 0) return false;
        var top = _openOrder[^1];
        if (top.CanCloseByEscape) Close(top);
        return true;
    }

    public bool IsOpen<T>() where T : UIView =>
        _instances.TryGetValue(typeof(T), out var v) && _openOrder.Contains(v);

    // Fullscreen이 하나라도 열려 있으면 Window 레이어 전체를 숨김
    void RefreshWindowVisibility()
    {
        bool fullscreenOpen = _openOrder.Exists(v => v.UILayer == UILayer.Fullscreen);
        windowRoot.gameObject.SetActive(!fullscreenOpen);
        hudRoot.gameObject.SetActive(!fullscreenOpen);

        bool blocking = _openOrder.Exists(v => v.UILayer != UILayer.Window);
        if (blocking != _blocking)
        {
            _blocking = blocking;
            InputBlockingChanged?.Invoke(blocking);
        }
    }

    T GetOrCreate<T>() where T : UIView
    {
        if (_instances.TryGetValue(typeof(T), out var inst) && inst != null) return (T)inst;

        if (!_prefabMap.TryGetValue(typeof(T), out var prefab))
        {
            Debug.LogError($"[UIManager] {typeof(T).Name} 프리팹이 등록되지 않았습니다.");
            return null;
        }

        var created = Instantiate(prefab, RootOf(prefab.UILayer));
        created.gameObject.SetActive(false);
        _instances[typeof(T)] = created;
        return (T)created;
    }

    Transform RootOf(UILayer layer) => layer switch
    {
        UILayer.Fullscreen => fullscreenRoot,
        UILayer.Modal => modalRoot,
        _ => windowRoot,
    };
}