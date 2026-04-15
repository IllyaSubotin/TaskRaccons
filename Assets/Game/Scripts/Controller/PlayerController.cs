using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float _moveLimit = 6f;
    [SerializeField] private float _moveSpeed = 1f;
    [SerializeField] private float _sensitivity = 0.01f;
    
    
    private LaunchService _launch = new LaunchService();
    private bool _isDragging = false;
    private Vector2 _lastPointerPos;

    private GameController _gameController;
    private CubePresenter _cube;

    public void SetGameController(GameController gameController)
    {
        _gameController = gameController;
    }
    public void SetCube(CubePresenter cube)
    {
        _cube = cube;
    }

    private void Update()
    {
        if (_cube == null) return;

        HandleInput();
    }

    private void HandleInput()
    {
        if (Application.isMobilePlatform)
        {
            HandleTouch();
        }
        else
        {
            HandleMouse();
        }
    }

    private void HandleTouch()
    {
        if (Touchscreen.current == null || _gameController.isBoosterActive) return;

        var touch = Touchscreen.current.primaryTouch;

        if (touch.press.wasPressedThisFrame)
        {
            _isDragging = true;
            _lastPointerPos = touch.position.ReadValue();
        }

        if (_isDragging && touch.press.isPressed)
        {
            Vector2 current = touch.position.ReadValue();
            float deltaX = current.x - _lastPointerPos.x;

            MoveCube(deltaX);

            _lastPointerPos = current;
        }

        if (_isDragging && touch.press.wasReleasedThisFrame)
        {
            _isDragging = false;
            Launch();
        }
    }

    private void HandleMouse()
    {
        if (Mouse.current == null || _gameController.isBoosterActive) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            _isDragging = true;
            _lastPointerPos = Mouse.current.position.ReadValue();
        }

        if (_isDragging && Mouse.current.leftButton.isPressed)
        {
            Vector2 current = Mouse.current.position.ReadValue();
            float deltaX = current.x - _lastPointerPos.x;

            MoveCube(deltaX);

            _lastPointerPos = current;
        }

        if (_isDragging && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            _isDragging = false;
            Launch();
        }
    }

    private void MoveCube(float deltaX)
    {
       deltaX /= Screen.width;

        var pos = _cube.getTransform.position;

        pos.x += deltaX * _moveLimit * 2f;
        pos.x = Mathf.Clamp(pos.x, -_moveLimit, _moveLimit);

        _cube.SetPosition(pos);
    }

    private void Launch()
    {
        Vector3 dir = Vector3.forward;

        _launch.Launch(_cube, dir, 50f);

        _gameController.OnCubeLaunched();

        _cube = null;
    }
}
