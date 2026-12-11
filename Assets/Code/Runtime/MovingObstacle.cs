using UnityEngine;

public sealed class MovingObstacle : MazeHazard
{
    public enum MovementDirection { LeftRight, FrontBack }
    public MovementDirection movementDirection;
    public float moveDistance = 1.06f;
    public float moveSpeed = 1.8f;
    public float rotationSpeed = 180f;
    public float initialPhase;
    private Rigidbody body;
    private Vector3 startPosition;
    public Vector3 Axis => movementDirection == MovementDirection.LeftRight ? Vector3.right : Vector3.forward;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        startPosition = body.position;
    }

    private void FixedUpdate()
    {
        if (!Running) return;
        float time = SectorSession.Active.Elapsed + initialPhase;
        float offset = Mathf.PingPong(time * moveSpeed, moveDistance * 2f) - moveDistance;
        body.MovePosition(startPosition + Axis * offset);
        body.MoveRotation(Quaternion.Euler(0, time * rotationSpeed, 0));
    }
}
