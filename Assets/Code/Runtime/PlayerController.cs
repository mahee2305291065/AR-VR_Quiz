using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public Transform model;
    public bool motionEnabled = true;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
    public Vector3? testMovement;
#endif
    private Rigidbody body;
    private Vector3 movement;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
    }

    private void Update()
    {
        float x = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0)
                - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
        float z = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1 : 0)
                - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1 : 0);
        movement = new Vector3(x, 0, z);
#if DEVELOPMENT_BUILD || UNITY_EDITOR
        movement = testMovement ?? movement;
#endif
        movement = Vector3.ClampMagnitude(movement, 1f);
        if (motionEnabled && movement.sqrMagnitude > 0.02f && model)
        {
            Quaternion facing = Quaternion.LookRotation(movement);
            model.localRotation = Quaternion.RotateTowards(model.localRotation, facing, 880f * Time.deltaTime);
        }
    }

    private void FixedUpdate() => body.linearVelocity = motionEnabled ? movement * moveSpeed : Vector3.zero;
}
