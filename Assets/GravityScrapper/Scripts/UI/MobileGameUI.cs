using UnityEngine;

namespace GravityScrapper
{
    public class MobileGameUI : MonoBehaviour
    {
        public MechController mech;
        public ThirdPersonCamera orbitCamera;
        public PlasmaDrill drill;
        public OreMagnet magnet;
        int lookFinger = -1;
        Vector2 joystick;
        int moveFinger = -1;
        Vector2 joystickOrigin;

        void Update()
        {
#if UNITY_ANDROID || UNITY_IOS
            HandleTouches();
#endif
        }

        void HandleTouches()
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                if (t.phase == TouchPhase.Began)
                {
                    if (t.position.x < Screen.width * 0.48f && t.position.y < Screen.height * 0.55f)
                    { moveFinger = t.fingerId; joystickOrigin = t.position; }
                    else if (t.position.x > Screen.width * 0.48f && t.position.y > Screen.height * 0.25f)
                    { lookFinger = t.fingerId; }
                }
                if (t.fingerId == moveFinger)
                {
                    Vector2 d = (t.position - joystickOrigin) / 85f;
                    joystick = Vector2.ClampMagnitude(d, 1f);
                    if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) { moveFinger = -1; joystick = Vector2.zero; }
                }
                if (t.fingerId == lookFinger)
                {
                    if (t.phase == TouchPhase.Moved && orbitCamera) orbitCamera.AddLook(t.deltaPosition * 0.025f);
                    if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) lookFinger = -1;
                }
            }
            if (mech) mech.SetMoveInput(joystick);
        }

        void OnGUI()
        {
            if (!mech) return;
            if (Application.isMobilePlatform)
            {
                float s = Mathf.Clamp(Screen.width / 8f, 75f, 125f);
                GUI.Box(new Rect(24, Screen.height - s - 25, s, s), "DRIFT");
                GUI.Label(new Rect(30, Screen.height - s + 5, s - 10, s - 10), "◉");
                if (GUI.Button(new Rect(Screen.width - s - 24, Screen.height - s - 25, s, s), "DRILL") && drill) drill.Fire();
                if (GUI.Button(new Rect(Screen.width - s * 2 - 38, Screen.height - s - 25, s, s), "MAGNET") && magnet) magnet.Toggle();
                if (GUI.Button(new Rect(Screen.width - s - 24, Screen.height - s * 2 - 38, s, s), "BOOST")) mech.RequestBoost();
            }
            if (GameSession.Instance)
            {
                var g = GameSession.Instance;
                GUI.Box(new Rect(12, 12, 230, 76), $"GRAVITY SCRAPPER\nORE {g.ore}/{g.bagCapacity}   CREDITS {g.credits}");
            }
        }
    }
}
