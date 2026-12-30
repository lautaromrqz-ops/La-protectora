using UnityEngine;

/// <summary>Simple touch controls for the Android prototype. Keyboard remains available in the Editor.</summary>
public class MobileControls : MonoBehaviour
{
    public static Vector2 Move;
    public static bool RunHeld;
    public static bool InteractPressed;
    public static bool FeedPressed;

    private int joystickFinger = -1;
    private Vector2 joystickStart;
    private Vector2 joystickValue;
    private const float Radius = 76f;

    void Update()
    {
        InteractPressed = false;
        FeedPressed = false;
        if (Input.touchCount == 0) { Move = Vector2.zero; joystickFinger = -1; return; }

        bool found = false;
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            if (joystickFinger == -1 && t.phase == TouchPhase.Began && t.position.x < Screen.width * .48f)
            {
                joystickFinger = t.fingerId;
                joystickStart = t.position;
            }
            if (t.fingerId == joystickFinger)
            {
                found = true;
                if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                {
                    Vector2 delta = t.position - joystickStart;
                    joystickValue = Vector2.ClampMagnitude(delta / Radius, 1f);
                }
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    joystickFinger = -1;
                    joystickValue = Vector2.zero;
                }
            }
        }
        if (!found && joystickFinger == -1) joystickValue = Vector2.zero;
        Move = joystickValue;
    }

    void OnGUI()
    {
        if (Screen.width < 700) return;
        float scale = Mathf.Clamp(Screen.width / 900f, .8f, 1.35f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        float w = Screen.width / scale, h = Screen.height / scale;
        float s = 68f;
        GUI.skin.button.fontSize = 17;
        GUI.skin.button.alignment = TextAnchor.MiddleCenter;

        Rect interact = new Rect(w - 105 - s, h - 112 - s, s, s);
        Rect feed = new Rect(w - 190 - s, h - 48 - s, s, s);
        Rect run = new Rect(w - 190 - s, h - 135 - s, s, s);
        if (GUI.Button(interact, "RESCATAR")) InteractPressed = true;
        if (GUI.Button(feed, "COMIDA")) FeedPressed = true;
        if (GUI.Button(run, "CORRER")) RunHeld = true;
        else RunHeld = false;

        if (Event.current.type == EventType.Repaint && Input.touchCount == 0)
            RunHeld = false;
        GUI.matrix = Matrix4x4.identity;
    }
}