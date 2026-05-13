using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }
    public static bool isTutorial { get; set; }
    public PlayerInputActions inputActions;
    public PlayerInputActions GetInputActions() => inputActions;

    public bool isGamePad = false;
    public Vector2 MousePositionInScreen { get; private set; }
    public Vector2 MouseVelocity { get; private set; }

    public Vector2 PointerPositionInScreen { get; private set; }
    public Vector2 pointerVelocity { get; private set; }

    public Vector2 joyStickVelocity { get; private set; }     // 差分（前フレームとの差）
    public Vector2 joyStickDirection { get; private set; }    // 現在の向き

    private Vector2 prevJoyStick = Vector2.zero;
    private bool lastTouchActive = false;
    private Vector2 lastTouchPosition;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        inputActions = new PlayerInputActions();
        inputActions.Enable();

        DontDestroyOnLoad(gameObject);
    }
    private void OnEnable()
    {
        inputActions?.User.Enable();
    }

    private void OnDisable()
    {
        inputActions?.User.Disable();
    }

    private void OnDestroy()
    {
        inputActions?.Dispose();
        inputActions = null;
    }
    private void Update()
    {
        OnMouse();
        //OnGamePad();
        OnTouch(); // ← 新しく追加

        OnApplyMouse();
        OnApplyTouch(); // ← 新しく追加
        OnApplyGamePad();
    }
    public Vector2 GetPointerPosition()
    {
        return Input.touchCount > 0 
        ? (Vector2)Input.GetTouch(0).position 
        : InputManager.Instance.MousePositionInScreen;
    }
    // マウスに関する情報を更新する
    private void OnMouse()
    {
        if (Mouse.current != null)
        {
            MousePositionInScreen = Mouse.current.position.ReadValue();
            MouseVelocity = Mouse.current.delta.ReadValue();
        }
    }

    // ====== クリック系判定（マウス + タッチ + ゲームパッド） ======
    public bool IsClickDown()
    {
        bool mouseClick = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool gamepadClick = Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame;
        bool touchClick = Input.touchCount > 0 && Input.GetTouch(0).phase == UnityEngine.TouchPhase.Began;
        return mouseClick || gamepadClick || touchClick;
    }

    public bool IsClickUp()
    {
        bool mouseClick = Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame;
        bool gamepadClick = Gamepad.current != null && Gamepad.current.buttonSouth.wasReleasedThisFrame;
        bool touchClick = Input.touchCount > 0 && Input.GetTouch(0).phase == UnityEngine.TouchPhase.Ended;
        return mouseClick || gamepadClick || touchClick;
    }
    public bool IsClickUpDialogue()
    {
        bool mouseClick = Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame;
        bool enterPressUp = Keyboard.current != null && Keyboard.current.enterKey.wasReleasedThisFrame;
        bool spacePressUp = Keyboard.current != null && Keyboard.current.spaceKey.wasReleasedThisFrame;
        bool gamepadClick = Gamepad.current != null && Gamepad.current.buttonSouth.wasReleasedThisFrame;
        bool touchClick = Input.touchCount > 0 && Input.GetTouch(0).phase == UnityEngine.TouchPhase.Ended;
        return mouseClick || enterPressUp || spacePressUp || gamepadClick || touchClick;
    }

    public bool IsRightClickDown()
    {
        bool mouseClick = Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
        bool gamepadClick = Gamepad.current != null && Gamepad.current.buttonWest.wasPressedThisFrame;
        // タッチで右クリック相当は扱わない
        return mouseClick || gamepadClick;
    }

    public bool IsRightClickUp()
    {
        bool mouseClick = Mouse.current != null && Mouse.current.rightButton.wasReleasedThisFrame;
        bool gamepadClick = Gamepad.current != null && Gamepad.current.buttonWest.wasReleasedThisFrame;
        return mouseClick || gamepadClick;
    }
    /* ゲームパッドに関する情報を更新する
    private void OnGamePad()
    {
        Vector2 currentStick = inputActions.Player.Move.ReadValue<Vector2>();
        joyStickVelocity = currentStick - prevJoyStick;
        joyStickDirection = currentStick.normalized;

        prevJoyStick = currentStick;
    }*/
    // ポインターの位置をMouseに基づいて更新する
    // ====== タッチ入力更新 ======
    private void OnTouch()
    {
        if (Input.touchCount > 0)
        {
            var touch = Input.GetTouch(0);
            PointerPositionInScreen = touch.position;

            if (!lastTouchActive)
            {
                // タッチ開始
                lastTouchActive = true;
                lastTouchPosition = touch.position;
                pointerVelocity = Vector2.zero;
            }
            else
            {
                // タッチ移動
                pointerVelocity = (touch.position - lastTouchPosition) / Time.deltaTime;
                lastTouchPosition = touch.position;
            }
        }
        else
        {
            lastTouchActive = false;
        }
    }

    // ====== マウス位置反映 ======
    private void OnApplyMouse()
    {
        if (!isGamePad && Input.touchCount == 0)
        {
            PointerPositionInScreen = MousePositionInScreen;
            pointerVelocity = MouseVelocity;
        }
    }

    // ====== タッチ位置反映 ======
    private void OnApplyTouch()
    {
        if (Input.touchCount > 0)
        {
            // OnTouchで既にPointerPositionInScreen更新済み
        }
    }

    // ====== ゲームパッド位置反映 ======
    private void OnApplyGamePad()
    {
        if (isGamePad)
        {
            PointerPositionInScreen += joyStickVelocity * Time.deltaTime * 100f;
            pointerVelocity = joyStickVelocity * Time.deltaTime * 100f;
        }
    }
}