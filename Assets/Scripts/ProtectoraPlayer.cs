using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class ProtectoraPlayer : MonoBehaviour
{
    public float walkSpeed = 3.2f, runSpeed = 5.4f, gravity = -22f;
    private CharacterController controller;
    private Vector3 velocity;

    void Awake() { controller = GetComponent<CharacterController>(); }

    void Update()
    {
        Vector2 axis = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (MobileControls.Move.sqrMagnitude > .01f) axis = MobileControls.Move;
        Vector3 input = Vector3.ClampMagnitude(new Vector3(axis.x, 0, axis.y), 1);
        bool run = Input.GetKey(KeyCode.LeftShift) || MobileControls.RunHeld;
        Transform cam = Camera.main ? Camera.main.transform : null;
        Vector3 forward = cam ? Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized : Vector3.forward;
        Vector3 right = cam ? Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized : Vector3.right;
        Vector3 move = forward * input.z + right * input.x;
        if (move.sqrMagnitude > .01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 12 * Time.deltaTime);
        controller.Move(move * (run ? runSpeed : walkSpeed) * Time.deltaTime);
        if (controller.isGrounded && velocity.y < 0) velocity.y = -2;
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}