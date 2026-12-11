using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(LevelTimer))]
public sealed class SectorSession : MonoBehaviour
{
    public enum State { Playing, Failed, Advancing, Won }
    public static SectorSession Active { get; private set; }

    public int level;
    public string location;
    public bool orbital;
    public PlayerController player;
    public EndObject exit;
    public State Status { get; private set; }
    public bool IsPlaying => Status == State.Playing;
    public float Elapsed { get; private set; }
    public string Failure { get; private set; }

    private float transition;
    private bool loading;

    private void Awake() => Active = this;

    private void OnDestroy()
    {
        if (Active == this) Active = null;
    }

    private void Update()
    {
        if (IsPlaying)
        {
            Elapsed += Time.deltaTime;
            return;
        }

        if (Status == State.Advancing)
        {
            transition -= Time.deltaTime;
            if (transition <= 0f) Load(level + 1);
            return;
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            SelectResultAction();
    }

    public void Fail(string reason)
    {
        if (!IsPlaying) return;
        Failure = reason;
        player.motionEnabled = false;
        Status = State.Failed;
    }

    public void ReachExit()
    {
        if (!IsPlaying) return;
        player.motionEnabled = false;
        Status = level < 3 ? State.Advancing : State.Won;
        transition = .35f;
    }

    public void SelectResultAction()
    {
        if (Status == State.Failed) Load(level);
        if (Status == State.Won) Load(1);
    }

    private void Load(int next)
    {
        if (loading) return;
        loading = true;
        SceneManager.LoadScene(next - 1);
    }
}
