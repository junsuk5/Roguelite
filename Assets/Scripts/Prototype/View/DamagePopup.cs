using Roguelite.Prototype.Common;
using UnityEngine;

namespace Roguelite.Prototype
{
    public sealed class DamagePopup : MonoBehaviour, IPoolable
    {
        private static readonly ComponentPool<DamagePopup> Pool = new ComponentPool<DamagePopup>(
            CreatePooledInstance,
            defaultCapacity: 24,
            maxSize: 128);

        private TextMesh _textMesh;
        private float _elapsed;
        private float _lifetime = 0.55f;
        private Vector3 _velocity;
        private Color _baseColor;

        public static DamagePopup Spawn(Vector3 worldPosition, int damage, bool isCritical)
        {
            DamagePopup popup = Pool.Get();
            popup.transform.position = worldPosition + new Vector3(Random.Range(-0.2f, 0.2f), 0.45f, -0.5f);
            popup.Initialize(damage, isCritical);
            return popup;
        }

        private static DamagePopup CreatePooledInstance()
        {
            var go = new GameObject("DamagePopup");
            TextMesh tm = go.AddComponent<TextMesh>();
            tm.characterSize = 0.1f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.fontStyle = FontStyle.Bold;

            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.sortingOrder = 50;
            }

            DamagePopup popup = go.AddComponent<DamagePopup>();
            popup._textMesh = tm;
            return popup;
        }

        public void OnSpawned()
        {
            _elapsed = 0f;
        }

        public void OnDespawned()
        {
            _elapsed = 0f;
        }

        private void Initialize(int damage, bool isCritical)
        {
            _elapsed = 0f;
            _textMesh.text = isCritical ? $"{damage}!" : damage.ToString();
            _textMesh.fontSize = isCritical ? 38 : 28;

            _baseColor = isCritical
                ? new Color(1.00f, 0.85f, 0.22f, 1f)
                : new Color(1.00f, 0.97f, 0.92f, 1f);
            _textMesh.color = _baseColor;

            _velocity = new Vector3(Random.Range(-0.4f, 0.4f), isCritical ? 2.4f : 1.8f, 0f);
            _lifetime = isCritical ? 0.65f : 0.5f;
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;
            float progress = _elapsed / _lifetime;

            if (progress >= 1f)
            {
                Pool.Release(this);
                return;
            }

            transform.position += _velocity * Time.deltaTime;
            _velocity.y = Mathf.Max(0.2f, _velocity.y - 3.5f * Time.deltaTime);

            Color c = _baseColor;
            c.a = 1f - progress * progress;
            _textMesh.color = c;
        }
    }
}
