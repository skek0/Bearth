using UnityEngine;
using UnityEngine.Windows;

public class InputController : GlobalSingleton<InputController>
{
    public PlayerInputActions Actions { get; private set; }

    [Header("Pointer")]
    [SerializeField] LayerMask pointerLayerMask;
    public PointerInputHandler Pointer { get; private set; }
    UIInputHandler uiInput;

    public void SetGameplayInput(bool enabled)
    {
        if (enabled) 
        { 
            Actions.Player.Enable(); 
            Actions.PointerControl.Enable(); 
        }
        else 
        { 
            Actions.Player.Disable(); 
            Actions.PointerControl.Disable();
        }
    }
    protected override void Awake()
    {
        base.Awake();

        Actions = new PlayerInputActions(); 
        Pointer = new PointerInputHandler(Actions.PointerControl, pointerLayerMask);
    }
    private void Start()
    {
        uiInput = new UIInputHandler(this, UIManager.Instance);
        uiInput.OnEnable();
    }
    private void Update()
    { 
        Pointer.Tick(); 
    }
    private void OnEnable()
    {
        Actions.Enable();
        uiInput?.OnEnable();
        Pointer.OnEnable();
    }

    private void OnDisable()
    {
        Actions.Disable();
        uiInput?.OnDisable();
        Pointer.OnDisable();
    }

    
}
