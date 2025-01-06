using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    GameObject cam;
    private CharacterController controller;
    Vector2 moveInput;
    private PlayerControls inputActions;

    [SerializeField] private float speed = 5f;
    private void Awake()
    {
        inputActions = new PlayerControls();
        controller = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Player.Move.performed += OnMove;
        inputActions.Player.Move.canceled += OnMove;
    }

    private void OnDisable()
    {
        inputActions.Disable();
        inputActions.Player.Move.performed -= OnMove;
        inputActions.Player.Move.canceled -= OnMove;
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void Update()
    {
        if (ZoomCam.camOn == false)
        {
            //animator = true
            Vector3 move = new Vector3(moveInput.x, 0f, 0f);
            controller.Move(move * speed * Time.deltaTime);
        }
        else
        {
            //animator = false
        }
    }
}
