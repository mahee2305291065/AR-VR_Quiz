using UnityEngine;

public sealed class LevelTimer : MonoBehaviour
{
    public int timeLimit = 30;
    public float Remaining { get; private set; }
    private SectorSession round;

    private void Awake()
    {
        round = GetComponent<SectorSession>();
        Remaining = timeLimit;
    }

    private void Update()
    {
        if (!round.IsPlaying) return;
        Remaining = Mathf.Max(0f, Remaining - Time.deltaTime);
        if (Remaining <= 0f) round.Fail("Time expired");
    }

    public string Clock
    {
        get
        {
            int seconds = Mathf.CeilToInt(Remaining);
            return $"{seconds / 60:00}:{seconds % 60:00}";
        }
    }
}
