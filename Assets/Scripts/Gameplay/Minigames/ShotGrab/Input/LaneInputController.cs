using Gameplay.Minigames.ShotGrab.Player;
using Rules.Lanes;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gameplay.Minigames.ShotGrab.Input
{
    /// <summary>
    /// The finger on a lane moves the hand to that lane. When the finger lifts or
    /// leaves the lanes, the hand stays on the last selected lane.
    /// </summary>
    public class LaneInputController : MonoBehaviour
    {
        [SerializeField] private HandController hand;

        private Camera mainCamera;
        private LaneSelector selector;

        private void Start()
        {
            mainCamera = Camera.main;
            selector = new LaneSelector(hand.Layout, hand.CurrentLane);
        }

        private void Update()
        {
            int lane = selector.Update(ReadPointerWorldY());

            if (lane != hand.CurrentLane)
                hand.SetLane(lane);
        }

        private float? ReadPointerWorldY()
        {
            Vector2? screenPosition = null;

            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
                screenPosition = Touchscreen.current.primaryTouch.position.ReadValue();
            // Mouse for the editor and desktop builds; phones use touch only.
#if UNITY_EDITOR || UNITY_STANDALONE
            else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
                screenPosition = Mouse.current.position.ReadValue();
#endif

            if (!screenPosition.HasValue)
                return null;

            // World units, so the same gesture works on every screen size.
            Vector3 world = mainCamera.ScreenToWorldPoint(new Vector3(
                screenPosition.Value.x,
                screenPosition.Value.y,
                Mathf.Abs(mainCamera.transform.position.z)));

            return world.y;
        }
    }
}
