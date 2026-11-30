using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private AirlockController airlockController;
    [SerializeField] private float forwardSpeed = 4f;
    [SerializeField] private float reverseSpeed = 2f;
    [SerializeField] private float turnSpeed = 120f;
    [SerializeField] private float linearDrag = 8f;

    private Rigidbody body;
    private InputAction moveAction;
    private bool stopped;

    public Rigidbody Rigidbody => body;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.linearDamping = linearDrag;
        body.angularDamping = 8f;
        body.constraints = RigidbodyConstraints.FreezePositionY |
                           RigidbodyConstraints.FreezeRotationX |
                           RigidbodyConstraints.FreezeRotationZ;

        if (inputActions != null)
        {
            moveAction = inputActions.FindAction("Move", true);
            moveAction.Enable();
        }
    }

    private void OnEnable()
    {
        if (airlockController != null)
        {
            airlockController.AirlockReached += StopAtAirlock;
        }
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        if (airlockController != null)
        {
            airlockController.AirlockReached -= StopAtAirlock;
        }
    }

    private void FixedUpdate()
    {
        if (stopped)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            return;
        }

        Vector2 move = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        float forward = move.y > 0f
            ? forwardSpeed * move.y
            : reverseSpeed * move.y;

        body.linearVelocity = transform.forward * forward;
        float turn = move.x * turnSpeed * Time.fixedDeltaTime;
        body.MoveRotation(body.rotation * Quaternion.Euler(0f, turn, 0f));
    }

    private void StopAtAirlock()
    {
        stopped = true;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
    }
}
