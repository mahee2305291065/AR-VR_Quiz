using UnityEngine;

public sealed class DisappearingWall : MazeHazard
{
    public Renderer[] wallRenderers;
    public float minVisibleTime = 1f;
    public float maxVisibleTime = 3f;
    public float minInvisibleTime = 1.65f;
    public float maxInvisibleTime = 3f;
    public float NextChange { get; private set; }
    private bool isVisible = true;
    private Collider hitbox;

    private void Start()
    {
        hitbox = Hitbox;
        NextChange = Random.Range(minVisibleTime, maxVisibleTime);
    }

    private void FixedUpdate()
    {
        if (!Running || SectorSession.Active.Elapsed < NextChange) return;

        isVisible = !isVisible;
        hitbox.enabled = isVisible;
        foreach (Renderer piece in wallRenderers) piece.enabled = isVisible;
        float duration = isVisible ? Random.Range(minVisibleTime, maxVisibleTime)
            : Random.Range(minInvisibleTime, maxInvisibleTime);
        NextChange = SectorSession.Active.Elapsed + duration;
    }
}
