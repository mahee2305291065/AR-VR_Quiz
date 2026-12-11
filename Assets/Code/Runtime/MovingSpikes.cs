using UnityEngine;

public sealed class MovingSpikes : MazeHazard
{
    public float moveDistance = 1.26f;
    public float moveSpeed = 1.18f;
    public bool startMovingUp;
    public float initialPhase;
    private Vector3 startPosition;
    private Rigidbody body;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        startPosition = body.position;
    }

    private void FixedUpdate()
    {
        if (!Running) return;
        float direction = startMovingUp ? 1f : -1f;
        float phase = SectorSession.Active.Elapsed + initialPhase;
        float offset = Mathf.PingPong(phase * moveSpeed, moveDistance) * direction;
        body.MovePosition(startPosition + Vector3.up * offset);
    }
}
