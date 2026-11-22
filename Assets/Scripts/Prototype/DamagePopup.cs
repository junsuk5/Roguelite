using UnityEngine;

namespace Roguelite.Prototype
{
    public sealed class DamagePopup : MonoBehaviour
    {
        private TextMesh _textMesh;
        private float _elapsed;
        private float _lifetime = 0.55f;
        private Vector3 _velocity;
        private Color _baseColor;

        public static void Spawn(Vector3 worldPosition, int damage, bool isCritical)
        {
            var go = new GameObject("DamagePopup");
            go.transform.position = worldPosition + new Vector3(Random.Range(-0.2f, 0.2f), 0.45f, -0.5f);

            var popup = go.AddComponent<DamagePopup>();
            popup.Initialize(damage, isCritical);
        }

        private void Initialize(int damage, bool isCritical)
        {
            _textMesh = gameObject.AddComponent<TextMesh>();
            _textMesh.text = isCritical ? $"{damage}!" : damage.ToString();
            _textMesh.fontSize = isCritical ? 38 : 28;
            _textMesh.characterSize = 0.1f;
            _textMesh.anchor = TextAnchor.MiddleCenter;
            _textMesh.alignment = TextAlignment.Center;
            _textMesh.fontStyle = FontStyle.Bold;

            _baseColor = isCritical
                ? new Color(1.00f, 0.85f, 0.22f, 1f)
                : new Color(1.00f, 0.97f, 0.92f, 1f);
            _textMesh.color = _baseColor;

            MeshRenderer renderer = GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.sortingOrder = 50;
            }

            _velocity = new Vector3(Random.Range(-0.4f, 0.4f), isCritical ? 2.4f : 1.8f, 0f);
            _lifetime = isCritical ? 0.65f : 0.5f;
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;
            float progress = _elapsed / _lifetime;

            if (progress >= 1f)
            {
                Destroy(gameObject);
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
