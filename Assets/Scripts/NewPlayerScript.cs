using UnityEngine;
using UnityEngine.InputSystem;

public class NewPlayerScript : MonoBehaviour
{
    private float Horizontal;
    private float Vertical;
    public Rigidbody rb;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jump =5f;
    public float castDistance =10f;
    public LayerMask GroundLayer;

    [SerializeField]
    private InputActionAsset inputActions;
    private InputAction moveAction;
    private InputAction jumpAction;

// Variables
    void Start()
    {
        moveAction = inputActions.FindAction("Player/Move");
        moveAction.Enable();
        jumpAction = inputActions.FindAction("Jump");
        jumpAction.Enable();
    }

    void Update()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        Vector3 movement = new Vector3(moveInput.x, 0.0f, moveInput.y) * speed;
        transform.Translate(movement * speed * Time.deltaTime);

        // Horizontal Movement

        if(isGrounded() && jumpAction.IsPressed())
        {
            rb.AddForce(Vector3.up * jump, ForceMode.Impulse);
        }
    }
         // Jumping

    public bool isGrounded()
    {
        if(Physics.Raycast(transform.position, Vector3.down, castDistance, GroundLayer))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void OawGizmos()
    {
        Gizmos.color = new Color(0f, 1f, 0f);

        Gizmos.DrawRay(transform.position, Vector3.down);
    }

}
// Horizontal Movement Taken from: https://youtube.com/shorts/fmguXe2n4bk?si=JQLRkXFfxF_e-bz2
// Jump Taken from: https://youtube.com/shorts/fmguXe2n4bk?si=tF5c2PPciJM5oEHG