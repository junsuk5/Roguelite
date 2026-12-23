using UnityEngine;
using UnityEngine.UI;

namespace Roguelite.Prototype
{
    // A paper cut with parallel slanted edges. Clip both edges by the same
    // fraction so even a nearly empty meter stays inside its track.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class InkPanel : MaskableGraphic
    {
        public float Slant { get; set; }
        public bool Halftone { get; set; }
        private float _fraction = 1f;

        public float Fraction
        {
            get => _fraction;
            set
            {
                float next = Mathf.Clamp01(value);
                if (Mathf.Approximately(_fraction, next)) return;
                _fraction = next;
                SetVerticesDirty();
            }
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect r = rectTransform.rect;
            if (Halftone)
            {
                DrawDots(mesh, r);
                return;
            }

            float skew = Mathf.Clamp(Slant, -r.width, r.width);
            float width = (r.width - Mathf.Abs(skew)) * Fraction;
            float left = r.xMin + Mathf.Max(0f, -skew);
            Quad(mesh, new Vector2(left, r.yMin), new Vector2(left + skew, r.yMax),
                new Vector2(left + skew + width, r.yMax), new Vector2(left + width, r.yMin));
        }

        private void DrawDots(VertexHelper mesh, Rect r)
        {
            const float pitch = 14f;
            int row = 0;
            for (float y = r.yMin; y < r.yMax; y += pitch, row++)
            {
                for (float x = r.xMin + row % 2 * pitch / 2; x < r.xMax; x += pitch)
                {
                    float size = (r.xMax - x) / r.width * 5f;
                    Quad(mesh, new Vector2(x - size, y), new Vector2(x, y + size),
                        new Vector2(x + size, y), new Vector2(x, y - size));
                }
            }
        }

        private void Quad(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            int start = mesh.currentVertCount;
            mesh.AddVert(a, color, Vector2.zero);
            mesh.AddVert(b, color, Vector2.zero);
            mesh.AddVert(c, color, Vector2.zero);
            mesh.AddVert(d, color, Vector2.zero);
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start, start + 2, start + 3);
        }
    }
}
