using UnityEngine;
using Gameplay.Minigames.ShotGrab.Data;

namespace Gameplay.Minigames.ShotGrab.Core
{
    [RequireComponent(typeof(Collider2D))]
    public class Shot : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float maxLifetime = 6f;

        [Header("Visual Root")]
        [SerializeField] private Transform visualRoot;

        private float speed;
        private Vector2 direction;
        private float lifeTimer;

        private GameObject currentVisual;

        public int LaneIndex { get; private set; }
        public ShotData Data { get; private set; }

        public void Init(
            ShotData data,
            float speed,
            int laneIndex,
            Vector2 direction)
        {
            Data = data;
            this.speed = speed;
            LaneIndex = laneIndex;
            this.direction = direction.normalized;
            lifeTimer = 0f;

            SetupVisual();
        }

        private void SetupVisual()
        {
            if (Data.visualPrefab == null)
                return;

            if (currentVisual != null)
                Destroy(currentVisual);

            currentVisual = Instantiate(
                Data.visualPrefab,
                visualRoot
            );

            currentVisual.transform.localPosition = Vector3.zero;
        }

        private void Update()
        {
            transform.Translate(direction * speed * Time.deltaTime);

            lifeTimer += Time.deltaTime;
            if (lifeTimer >= maxLifetime)
            {
                Destroy(gameObject);
            }
        }

        // Destroy happens at the end of the frame, and the trigger can fire more than
        // once before that, so a shot remembers it was already taken.
        public bool IsConsumed { get; private set; }

        public void Consume()
        {
            if (IsConsumed) return;

            IsConsumed = true;
            Destroy(gameObject);
        }
    }
}