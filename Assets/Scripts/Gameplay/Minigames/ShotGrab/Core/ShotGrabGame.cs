using System;
using UnityEngine;
using Gameplay.Minigames.ShotGrab.Data;

namespace Gameplay.Minigames.ShotGrab.Core
{
    public class ShotGrabGame : MonoBehaviour
    {
        public event Action<ShotData> OnShotGrabbed;

        [SerializeField] private ShotSpawner spawner;

        public bool IsRunning { get; private set; }

        public void StartGame()
        {
            // Shots left over from a previous round must never reach the new one.
            spawner.ClearShots();
            IsRunning = true;
            spawner.StartSpawning();
        }

        public void StopGame()
        {
            IsRunning = false;
            spawner.StopSpawning();
            spawner.ClearShots();
        }

        private void OnDisable()
        {
            IsRunning = false;

            // During scene teardown the spawner can already be gone.
            if (spawner == null) return;

            spawner.StopSpawning();
            spawner.ClearShots();
        }

        public bool UsesLanes(Transform[] lanes) => spawner.UsesLanes(lanes);

        public void NotifyShotGrabbed(ShotData data)
        {
            if (!IsRunning) return;

            OnShotGrabbed?.Invoke(data);
        }
    }
}
