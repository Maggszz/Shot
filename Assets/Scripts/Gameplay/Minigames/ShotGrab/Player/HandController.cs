using System.Linq;
using Gameplay.Minigames.ShotGrab.Core;
using Rules.Lanes;
using UnityEngine;

namespace Gameplay.Minigames.ShotGrab.Player
{
    [RequireComponent(typeof(Collider2D))]
    public class HandController : MonoBehaviour
    {
        [Header("Lanes")]
        [Tooltip("Same lanes, in the same order, as ShotSpawner.laneSpawnPoints.")]
        [SerializeField] private Transform[] lanes;

        [Header("Movement")]
        [Tooltip("World units per second while the hand moves to the selected lane.")]
        [SerializeField] private float moveSpeed = 20f;

        [Header("Game Flow")]
        [SerializeField] private ShotGrabGame shotGrabGame;

        public LaneLayout Layout { get; private set; }
        public int CurrentLane { get; private set; }

        private void Awake()
        {
            Layout = new LaneLayout(lanes.Select(lane => lane.position.y).ToArray());
            CurrentLane = Layout.NearestLane(transform.position.y);
        }

        private void Start()
        {
            if (!shotGrabGame.UsesLanes(lanes))
            {
                Debug.LogError(
                    "[HandController] Its lanes do not match ShotSpawner.laneSpawnPoints " +
                    "(same transforms, same order). Grabs would be checked against the wrong lane.",
                    this);
                enabled = false;
            }
        }

        public void SetLane(int lane)
        {
            CurrentLane = Mathf.Clamp(lane, 0, Layout.Count - 1);
        }

        private void Update()
        {
            Vector3 position = transform.position;
            position.y = Mathf.MoveTowards(position.y, Layout.YOf(CurrentLane), moveSpeed * Time.deltaTime);
            transform.position = position;
        }

        // Enter and Stay: a shot already touching the hand is grabbed as soon as the
        // hand reaches its lane, not only on the frame it first touched.
        private void OnTriggerEnter2D(Collider2D other) => TryGrab(other);

        private void OnTriggerStay2D(Collider2D other) => TryGrab(other);

        private void TryGrab(Collider2D other)
        {
            if (!enabled || !shotGrabGame.IsRunning)
                return;

            Shot shot = other.GetComponent<Shot>();
            if (shot == null || shot.IsConsumed || shot.LaneIndex != CurrentLane)
                return;

            shot.Consume();
            shotGrabGame.NotifyShotGrabbed(shot.Data);
        }
    }
}
