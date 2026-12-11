using UnityEngine;

[ExecuteAlways, RequireComponent(typeof(Camera))]
public sealed class OverheadSectorView : MonoBehaviour
{
    public bool orbital;
    public Vector2 boardSize;
    private Camera view;

    private void OnEnable() => Frame();

    private void LateUpdate()
    {
        if (!Application.isPlaying) return;
        Frame();
    }

    public void Frame()
    {
        if (!view) view = GetComponent<Camera>();

        if (orbital)
        {
            view.rect = new Rect(0, 67f / 720f, 1, 561f / 720f);
            view.orthographic = false;
            view.fieldOfView = 36f;
            float halfFrame = Mathf.Max((boardSize.y + 3.1f) / 2f, (boardSize.x + 4f) / (2f * view.aspect));
            transform.SetPositionAndRotation(new Vector3(0, halfFrame / Mathf.Tan(18f * Mathf.Deg2Rad), 0),
                Quaternion.Euler(90, 0, 0));
        }
        else
        {
            view.rect = new Rect(302f / 1280f, 0, 978f / 1280f, 1);
            view.orthographic = true;
            view.orthographicSize = Mathf.Max((boardSize.y + 4.6f) * 0.43f, (boardSize.x + 4.4f) / (2f * view.aspect));
            transform.SetPositionAndRotation(new Vector3(0, 27f, -20.5f), Quaternion.Euler(53, 0, 0));
        }
    }
}
