using UnityEngine;

namespace SailingOut
{
    [DisallowMultipleComponent]
    public sealed class SeabirdFlight : MonoBehaviour, IPooledSpawnable
    {
        [SerializeField] private Transform visual;
        private float phase;
        private float elapsed;

        public Transform Visual
        {
            get => visual;
            set => visual = value;
        }

        private void LateUpdate()
        {
            if (visual == null)
                return;

            elapsed += Time.deltaTime;
            ApplyPosition();
        }

        public void OnSpawned()
        {
            elapsed = 0f;
            phase = Mathf.Repeat(transform.position.x * 0.71f + transform.position.y * 0.37f,
                Mathf.PI * 2f);
            ApplyPosition();
        }

        public void OnDespawned()
        {
            elapsed = 0f;
            if (visual != null)
                visual.localPosition = Vector3.zero;
        }

        private void ApplyPosition()
        {
            if (visual == null)
                return;

            float x = Mathf.Round(Mathf.Sin(phase + elapsed * 1.5f) * 6f) / 16f;
            float y = Mathf.Round(Mathf.Sin(phase * 1.7f + elapsed * 2.1f) * 3f) / 16f;
            visual.localPosition = new Vector3(x, y, 0f);
        }
    }
}
