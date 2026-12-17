using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.2f;
    public Transform cameraTransform;

    private CharacterController _cc;
    private float _yVelocity;

    void Awake()
    {
        _cc = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 forward = cameraTransform ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized : Vector3.forward;
        Vector3 right = cameraTransform ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized : Vector3.right;
        Vector3 move = (forward * v + right * h).normalized * moveSpeed;

        if (_cc.isGrounded && _yVelocity < 0) _yVelocity = -2f;
        if (Input.GetButtonDown("Jump") && _cc.isGrounded)
            _yVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        _yVelocity += gravity * Time.deltaTime;
        move.y = _yVelocity;
        _cc.Move(move * Time.deltaTime);
    }
}