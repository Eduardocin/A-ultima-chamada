using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UltimaChamada.Player
{
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference interactAction;
        [SerializeField] private InputActionReference cancelAction;
        public Vector2 Move { get; private set; }
        public event Action InteractPressed;
        public event Action CancelPressed;
        private bool hasFocus = true;

        private void OnEnable()
        {
            hasFocus = true;
            if (moveAction != null && moveAction.action != null)
            {
                moveAction.action.performed += OnMove;
                moveAction.action.canceled += OnMove;
                moveAction.action.Enable();
                Move = moveAction.action.ReadValue<Vector2>();
            }
            if (interactAction != null && interactAction.action != null)
            {
                interactAction.action.performed += OnInteract;
                interactAction.action.Enable();
            }
            if (cancelAction != null && cancelAction.action != null)
            {
                cancelAction.action.performed += OnCancel;
                cancelAction.action.Enable();
            }
        }

        private void OnDisable()
        {
            if (moveAction != null && moveAction.action != null)
            {
                moveAction.action.performed -= OnMove;
                moveAction.action.canceled -= OnMove;
                moveAction.action.Disable();
            }
            if (interactAction != null && interactAction.action != null)
            {
                interactAction.action.performed -= OnInteract;
                interactAction.action.Disable();
            }
            if (cancelAction != null && cancelAction.action != null)
            {
                cancelAction.action.performed -= OnCancel;
                cancelAction.action.Disable();
            }
            Move = Vector2.zero;
        }

        private void OnMove(InputAction.CallbackContext context)
            => Move = hasFocus ? context.ReadValue<Vector2>() : Vector2.zero;

        private void OnInteract(InputAction.CallbackContext context)
        {
            if (hasFocus) InteractPressed?.Invoke();
        }

        private void OnCancel(InputAction.CallbackContext context)
        {
            if (hasFocus) CancelPressed?.Invoke();
        }

        private void OnApplicationFocus(bool focused)
        {
            hasFocus = focused;
            Move = focused && isActiveAndEnabled && moveAction != null && moveAction.action != null
                ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
        }
    }
}
