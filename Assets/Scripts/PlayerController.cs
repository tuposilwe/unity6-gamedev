using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;

    CharacterController controller;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        Vector3 dir = Vector3.zero;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) dir += Vector3.forward;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) dir += Vector3.back;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) dir += Vector3.left;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) dir += Vector3.right;

        if (dir.sqrMagnitude > 0.001f)
        {
            dir.Normalize();
            controller.SimpleMove(dir * moveSpeed);
            transform.forward = dir;
        }
        else
        {
            controller.SimpleMove(Vector3.zero);
        }
    }
}
