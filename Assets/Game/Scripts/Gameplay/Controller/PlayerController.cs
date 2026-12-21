using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private const float SpeedScale = 0.02f;

    [SerializeField] private float _speed = 350f;
    [SerializeField] private float _minX = -10f;
    [SerializeField] private float _maxX = 10f;
    [SerializeField] private Food _foodPrefab;
    [SerializeField] private Transform _throwPoint;

    private void Update()
    {
        float moveDirection = ReadMoveInput();
        Move(moveDirection);

        bool isThrowPressed = IsThrowPressed();
        if (isThrowPressed)
        {
            ThrowFood();
        }
    }

    private float ReadMoveInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return 0f;
        }

        bool isLeftPressed = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
        bool isRightPressed = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;
        float direction = 0f;
        if (isLeftPressed)
        {
            direction -= 1f;
        }
        if (isRightPressed)
        {
            direction += 1f;
        }
        return direction;
    }

    private bool IsThrowPressed()
    {
        bool isClicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool isSpacePressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        return isClicked || isSpacePressed;
    }
    
    private void Move (float direction)
    {
        Vector3 position = transform.position;
        position.x += direction * _speed * SpeedScale * Time.deltaTime;
        position.x = Mathf.Clamp(position.x, _minX, _maxX);
        transform.position = position;
    }

    private void ThrowFood()
    {
        if (_foodPrefab == null || _throwPoint == null)
        {
            Debug.LogWarning("[PlayerController] Inspector belum diisi");
            return;
        }
        
        Instantiate(_foodPrefab, _throwPoint.position, _throwPoint.rotation);
    }
}
