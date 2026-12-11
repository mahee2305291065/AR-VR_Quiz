using UnityEngine;

[RequireComponent(typeof(SectorSession))]
public sealed class RelayDisplay : MonoBehaviour
{
    public Font typography;
    private SectorSession round;
    private LevelTimer timer;
    private GUIStyle text;
    private GUIStyle heading;
    private GUIStyle button;
    private Color panel;
    private Color ink;
    private Color accent;

    public string ResultTitle => round.Status switch
    {
        SectorSession.State.Won => "YOU WIN",
        SectorSession.State.Failed => "YOU LOSE",
        _ => string.Empty
    };

    private void Awake()
    {
        round = GetComponent<SectorSession>();
        timer = GetComponent<LevelTimer>();
        panel = round.orbital ? new Color32(16, 25, 43, 245) : new Color32(249, 230, 192, 247);
        ink = round.orbital ? new Color32(220, 246, 255, 255) : new Color32(53, 34, 26, 255);
        accent = round.orbital ? new Color32(88, 223, 216, 255) : new Color32(100, 47, 30, 255);
    }

    private void OnGUI()
    {
        if (text == null) CreateStyles();

        Matrix4x4 original = GUI.matrix;
        float scale = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
        float width = Screen.width / scale;
        float height = Screen.height / scale;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        string level = $"Level {round.level} / 3";
        if (round.orbital)
        {
            Color backdrop = new Color32(10, 16, 30, 255);
            float bottomEdge = height * (653f / 720f);
            Fill(new Rect(0f, 0f, width, height * (92f / 720f) + .5f), backdrop);
            Fill(new Rect(0f, bottomEdge - .5f, width, height - bottomEdge + .5f), backdrop);
            Badge(new Rect((width - 120f) * .5f, 14f, 120f, 36f), timer.Clock, heading);
            Badge(new Rect(18f, height - 44f, 128f, 32f), level, text);
            Badge(new Rect(width - 200f, height - 44f, 182f, 32f), "Move  WASD / Arrows", text);
        }
        else
        {
            Badge(new Rect(18f, 16f, 126f, 35f), level, text);
            Badge(new Rect(width - 122f, 16f, 104f, 35f), timer.Clock, heading);
            Badge(new Rect((width - 182f) * .5f, height - 47f, 182f, 32f), "Move  WASD / Arrows", text);
        }

        if (!string.IsNullOrEmpty(ResultTitle)) DrawResult(width, height);
        GUI.matrix = original;
    }

    private void DrawResult(float width, float height)
    {
        bool won = round.Status == SectorSession.State.Won;
        float x = (width - 330f) * .5f;
        float y = (height - 180f) * .5f;
        Fill(new Rect(0, 0, width, height), new Color(0.04f, 0.05f, 0.08f, .57f));
        Fill(new Rect(x, y, 330f, 180f), panel);
        Fill(new Rect(x, y, 330f, 3f), accent);
        GUI.Label(new Rect(x, y + 17f, 330f, 53f), ResultTitle, heading);
        GUI.Label(new Rect(x + 10f, y + 73f, 310f, 27f),
            won ? "All 3 levels cleared." : round.Failure, text);

        var action = new Rect(x + 99f, y + 118f, 132f, 40f);
        bool hovered = action.Contains(Event.current.mousePosition);
        Fill(action, hovered ? ink : accent);
        if (GUI.Button(action, won ? "Play Again" : "Retry", button))
            round.SelectResultAction();
    }

    private void Badge(Rect rect, string caption, GUIStyle style)
    {
        Fill(rect, panel);
        GUI.Label(rect, caption, style);
    }

    private void CreateStyles()
    {
        text = new GUIStyle(GUI.skin.label)
        {
            font = typography,
            fontSize = 17,
            alignment = TextAnchor.MiddleCenter,
            padding = new RectOffset()
        };
        text.normal.textColor = ink;
        heading = new GUIStyle(text) { fontSize = 30 };
        button = new GUIStyle(text) { fontSize = 19 };
        Color label = round.orbital ? new Color32(10, 20, 31, 255) : new Color32(255, 245, 224, 255);
        button.normal.textColor = label;
        button.hover.textColor = label;
        button.active.textColor = label;
        button.focused.textColor = label;
    }

    private static void Fill(Rect rect, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previous;
    }
}

