using UnityEngine;

#if DEVELOPMENT_BUILD || UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
#endif

public sealed class MazeVerification : MonoBehaviour
{
    [HideInInspector] public Vector3[] route;
    [HideInInspector] public MazeHazard[] hazards;

#if DEVELOPMENT_BUILD || UNITY_EDITOR
    private static int currentLevel;
    private static int check;
    private SectorSession round;
    private string captures;

    private IEnumerator Start()
    {
        if (!Array.Exists(Environment.GetCommandLineArgs(), arg => arg == "-verify-maze")) yield break;
        captures = Environment.GetEnvironmentVariable("MAZE_CAPTURES");
        round = GetComponent<SectorSession>();
        if (currentLevel != round.level)
        {
            currentLevel = round.level;
            check = 0;
        }
        if (check == 0)
        {
            round.player.testMovement = Vector3.zero;
            yield return Capture($"{round.level}-play");
            yield return CheckWall();
            check++;
        }

        if (check <= 3)
        {
            MazeHazard trap = Array.Find(hazards, hazard => check switch
            {
                1 => hazard is DisappearingWall,
                2 => hazard is MovingObstacle,
                _ => hazard is MovingSpikes
            });
            if (!trap)
            {
                Abort("Missing hazard type " + check);
                yield break;
            }

            float deadline = round.Elapsed + 5f;
            while (round.IsPlaying && round.Elapsed < deadline)
            {
                if (trap.Hitbox.enabled && trap.Hitbox.bounds.max.y > .36f)
                {
                    Vector3 center = trap.Hitbox.bounds.center;
                    round.player.GetComponent<Rigidbody>().position = new Vector3(center.x, 0, center.z);
                }
                yield return new WaitForFixedUpdate();
            }
            if (round.Status != SectorSession.State.Failed || round.Failure != trap.hazardName)
            {
                Abort("Incorrect failure for " + trap.name);
                yield break;
            }
            Debug.Log($"MAZE_HAZARD_OK {round.level} {trap.name}");
            if (GetComponent<RelayDisplay>().ResultTitle != "YOU LOSE")
            {
                Abort("A hazard did not show the loss screen.");
                yield break;
            }
            if (check == 2 && round.level == 1)
            {
                yield return Capture("1-loss");
                yield return new WaitForSeconds(5.25f);
                if (round.Status != SectorSession.State.Failed)
                {
                    Abort("The loss screen closed before Retry.");
                    yield break;
                }
                Debug.Log("MAZE_LOSS_SCREEN_OK Patrol contact shows YOU LOSE until Retry");
            }
            check++;
            round.SelectResultAction();
            yield break;
        }

        if (check == 4)
        {
            Time.timeScale = 7f;
            round.player.testMovement = Vector3.zero;
            while (round.IsPlaying) yield return null;
            Time.timeScale = 1f;
            if (round.Status != SectorSession.State.Failed || round.Failure != "Time expired")
            {
                Abort("Timer did not produce a timeout.");
                yield break;
            }
            Debug.Log($"MAZE_TIMEOUT_OK {round.level}");
            check++;
            round.SelectResultAction();
            yield break;
        }

        if (round.level == 1)
            Debug.Log("MAZE_RETRY_OK Same level and reset clock");
        yield return Solve();
    }

    private IEnumerator CheckWall()
    {
        var start = round.player.transform.position;
        Vector3 cameraStart = Camera.main.transform.position;
        Quaternion angleStart = Camera.main.transform.rotation;
        foreach (var direction in new[] { Vector3.left, Vector3.right, Vector3.forward, Vector3.back })
        {
            if (!Physics.Raycast(start + Vector3.up * .42f, direction, out RaycastHit hit, 1.4f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) continue;
            round.player.testMovement = direction;
            yield return new WaitForSeconds(.47f);
            round.player.testMovement = Vector3.zero;
            float advanced = Vector3.Dot(round.player.transform.position - start, direction);
            if (advanced < .5f || advanced >= hit.distance) Abort($"Wall was ineffective at {advanced:F2}m");
            else Debug.Log($"MAZE_WALL_OK {round.level} stopped at {advanced:F2}m");
            bool cameraMoved = Vector3.Distance(cameraStart, Camera.main.transform.position) > .06f
                && Quaternion.Angle(angleStart, Camera.main.transform.rotation) > .06f;
            if (!round.orbital && !cameraMoved) Abort("The Citadel camera did not track player movement.");
            else Debug.Log($"MAZE_CAMERA_OK {round.level} {(round.orbital ? "fixed" : "tracking")}");
            yield break;
        }
        Abort("No wall adjacent to spawn.");
    }

    private IEnumerator Solve()
    {
        round.player.testMovement = Vector3.zero;
        for (int step = 1; step < route.Length && round.IsPlaying; step++)
        {
            Vector3 direction = (route[step] - route[step - 1]).normalized;
            Vector3 middle = (route[step] + route[step - 1]) * .5f;
            MazeHazard hazard = Array.Find(hazards, trap =>
            {
                Vector3 position = trap.transform.position;
                position.y = 0;
                Vector3 gap = position - middle;
                return Mathf.Abs(Vector3.Dot(gap, direction)) < .05f && gap.sqrMagnitude < 1.3f;
            });
            if (hazard)
            {
                yield return MoveTo(middle - direction * .86f);
                while (round.IsPlaying && !SafeToCross(hazard)) yield return null;
            }
            yield return MoveTo(route[step]);
            if (round.Status == SectorSession.State.Failed)
            {
                Abort($"Route failed at step {step}: {round.Failure}");
                yield break;
            }
        }

        bool final = round.level == 3;
        if (round.Status != (final ? SectorSession.State.Won : SectorSession.State.Advancing))
        {
            Abort("Exit did not advance the level.");
            yield break;
        }

        Debug.Log($"MAZE_SOLVED {round.level} {round.location} {round.Elapsed:F2}s / {GetComponent<LevelTimer>().timeLimit}s");
        if (!final) yield break;

        if (GetComponent<RelayDisplay>().ResultTitle != "YOU WIN")
        {
            Abort("Completing the third level did not show the win screen.");
            yield break;
        }

        yield return Capture("3-win");
        yield return new WaitForSeconds(1f);
        Debug.Log("MAZE_WIN_SCREEN_OK Third exit shows YOU WIN");
        round.SelectResultAction();
        yield return null;
    }

    private IEnumerator MoveTo(Vector3 point)
    {
        while (round.IsPlaying)
        {
            Vector3 gap = point - round.player.transform.position;
            if (gap.sqrMagnitude < .0025f) break;
            round.player.testMovement = Vector3.ClampMagnitude(gap * 11f, 1f);
            yield return null;
        }
        round.player.testMovement = Vector3.zero;
    }

    private bool SafeToCross(MazeHazard hazard)
    {
        float elapsed = round.Elapsed;
        if (hazard is DisappearingWall wall)
            return !wall.Hitbox.enabled && wall.NextChange - elapsed > .36f;

        // Predict clearance through the hitbox, accounting for acceleration near the waiting point.
        for (float past = 0f; past < .40f; past += .01f)
        {
            if (hazard is MovingSpikes spikes)
            {
                float offset = Mathf.PingPong((elapsed + past + spikes.initialPhase) * spikes.moveSpeed, spikes.moveDistance);
                if (past > .035f && past < .30f && offset < 1.045f) return false;
            }
            else if (hazard is MovingObstacle patrol)
            {
                float offset = Mathf.PingPong((elapsed + past + patrol.initialPhase) * patrol.moveSpeed,
                    patrol.moveDistance * 2f) - patrol.moveDistance;
                float forward = Mathf.Max(0f, Mathf.Abs(past * round.player.moveSpeed - .90f) - .20f);
                if (forward * forward + offset * offset < .77f * .77f) return false;
            }
        }
        return true;
    }

    private IEnumerator Capture(string name)
    {
        if (string.IsNullOrEmpty(captures) || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
            yield break;
        Directory.CreateDirectory(captures);
        yield return new WaitForEndOfFrame();
        ScreenCapture.CaptureScreenshot(Path.Combine(captures, name + ".png"));
        yield return new WaitForSeconds(.23f);
    }

    private static void Abort(string message)
    {
        Debug.LogError("MAZE_VERIFY_FAILED " + message);
        Application.Quit(2);
    }

    private void Awake()
    {
        if (currentLevel != 3 || GetComponent<SectorSession>().level != 1) return;
        Debug.Log("MAZE_VERIFY_OK Final restart reached the first level.");
        Application.Quit(0);
    }
#endif
}


