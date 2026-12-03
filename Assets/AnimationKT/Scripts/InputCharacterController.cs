using UnityEngine;
using UnityEngine.InputSystem;

public class InputCharacterController : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    void Update()
    {
        bool isRightButtonPressing = Mouse.current != null && Mouse.current.leftButton.isPressed;
        bool didEkeyButtonPressed = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;

        _animator.SetBool("isShoting", isRightButtonPressing);
        if (didEkeyButtonPressed) _animator.SetTrigger("HavingFun");
    }

    public void LogWrite(string message) // для ивента
    {
        Debug.Log(message);
    }
}
