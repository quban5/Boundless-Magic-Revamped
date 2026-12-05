using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.EventSystems;

[DefaultExecutionOrder(-100)]
public class PlayerInputManager : MonoBehaviour
{
    public static PlayerInputManager Instance { get; private set; }

    private PlayerInputActions actions;

    private Vector3 firstPosition; // first touch position
    private Vector3 lastPosition; //last touch position
    private float dragDistance; // minimum distance for swipe to be registered

    private bool swipeLeft;
    private bool swipeRight;
    private bool tapShoot;
    private bool swipeAvailable = true;

    private bool isTouchOverUI;

    //public bool JumpPressed => actions.Player.Jump.IsPressed();
    public bool ShootClicked => tapShoot || actions.Player.Shoot.WasPressedThisFrame();
    public bool restartClicked => actions.Player.Restart.WasPressedThisFrame();

    public bool leftClicked =>
        swipeLeft ||
        actions.Player.Move.WasPressedThisFrame() &&
        actions.Player.Move.ReadValue<Vector2>().x < 0;

    public bool rightClicked =>
        swipeRight ||
        actions.Player.Move.WasPressedThisFrame() &&
        actions.Player.Move.ReadValue<Vector2>().x > 0;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        actions = new PlayerInputActions();
    }

    void Start()
    {
        dragDistance = Screen.width * 0.08f;
    } 

    private void Update()
    {
        HandleTouchInput();

        if (actions.Player.Magic.WasPressedThisFrame())
        {
            SpellManager.Instance.CastSpell();
        }
    }

    private void LateUpdate()
    {
        swipeLeft = false;
        swipeRight = false;
        tapShoot = false;
    }

    private void HandleTouchInput()
    {
        if (Touchscreen.current == null) return;

        var touch = Touchscreen.current.primaryTouch;

        if (touch.press.wasPressedThisFrame) 
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.touchId.ReadValue()))
            {
                isTouchOverUI = true;
            }
            else
            {
                isTouchOverUI = false;
                firstPosition = touch.position.ReadValue();
                lastPosition = touch.position.ReadValue();
            }
        }
        else if (touch.press.isPressed) 
        {
            if (isTouchOverUI) return;
            lastPosition = touch.position.ReadValue();

            if (Mathf.Abs(lastPosition.x - firstPosition.x) > dragDistance && swipeAvailable)
            {
                if (lastPosition.x > firstPosition.x)
                {
                    swipeRight = true; 
                }
                else
                {
                    swipeLeft = true; 
                }

                swipeAvailable = false;
            }
        }
        else if (touch.press.wasReleasedThisFrame) 
        {
            if (isTouchOverUI)
            {
                isTouchOverUI = false;
                return;
            }

            swipeAvailable = true;

            

                if (Mathf.Abs(lastPosition.x - firstPosition.x) < dragDistance)
                {
                    tapShoot = true;
                }
        }
    }

    private void OnEnable() => actions.Enable();
    private void OnDisable() => actions.Disable();
}