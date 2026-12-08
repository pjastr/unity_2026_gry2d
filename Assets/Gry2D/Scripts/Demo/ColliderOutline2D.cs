using System.Collections.Generic;
using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Rysuje kształty Collider2D w oknie Game (w edytorze widać je jako gizma tylko w oknie Scene).
    /// Kształty pobiera Collider2D.GetShapes(PhysicsShapeGroup2D) – to dokładnie te figury, które widzi silnik fizyki
    /// (np. pojedyncze kwadraty kafelków albo połączony obrys z CompositeCollider2D).
    /// Kolory: zielony – statyczne, niebieski – Dynamic, pomarańczowy – Kinematic, żółty – wyzwalacze (Is Trigger).
    /// </summary>
    [DefaultExecutionOrder(900)]
    public class ColliderOutline2D : MonoBehaviour
    {
        public bool show = true;
        [Tooltip("Pusty = wszystkie collidery w scenie")]
        public Transform root;
        public float width = 0.035f;
        [Tooltip("Odświeżaj co klatkę (obiekty ruchome); inaczej co 0,5 s")]
        public bool everyFrame = true;

        Mesh m_Mesh;
        MeshRenderer m_Mr;
        readonly List<Vector3> m_V = new List<Vector3>();
        readonly List<Color> m_C = new List<Color>();
        readonly List<int> m_I = new List<int>();
        readonly List<Vector2> m_Tmp = new List<Vector2>();
        PhysicsShapeGroup2D m_Group;
        float m_Next;

        public int ShapeCount { get; private set; }

        void Awake()
        {
            var go = new GameObject("Obrysy_colliderow");
            go.transform.SetParent(transform, false);
            go.transform.position = Vector3.zero;
            m_Mesh = new Mesh { name = "Obrysy" };
            m_Mesh.MarkDynamic();
            go.AddComponent<MeshFilter>().sharedMesh = m_Mesh;
            m_Mr = go.AddComponent<MeshRenderer>();
            m_Mr.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
            m_Mr.sortingLayerName = Warstwy.SortPierwszyPlan;
            m_Mr.sortingOrder = 100;
            m_Group = new PhysicsShapeGroup2D(64, 256);
        }

        void LateUpdate()
        {
            m_Mr.enabled = show;
            if (!show) return;
            if (!everyFrame && Time.time < m_Next) return;
            m_Next = Time.time + 0.5f;
            Rebuild();
        }

        public void Rebuild()
        {
            m_V.Clear(); m_C.Clear(); m_I.Clear();
            ShapeCount = 0;
            var cols = root != null ? root.GetComponentsInChildren<Collider2D>() : FindObjectsByType<Collider2D>(FindObjectsSortMode.None);
            foreach (var c in cols)
            {
                if (c == null || !c.enabled || !c.gameObject.activeInHierarchy) continue;
                // collider wchłonięty przez CompositeCollider2D – rysujemy tylko obrys kompozytu
                if (c.compositeOperation != Collider2D.CompositeOperation.None && c.composite != null && c.composite.enabled) continue;
                Color col = c.isTrigger ? new Color(1f, 0.9f, 0.2f) :
                    c.attachedRigidbody == null || c.attachedRigidbody.bodyType == RigidbodyType2D.Static ? new Color(0.3f, 1f, 0.4f) :
                    c.attachedRigidbody.bodyType == RigidbodyType2D.Kinematic ? new Color(1f, 0.6f, 0.2f) : new Color(0.3f, 0.75f, 1f);
                m_Group.Clear();
                if (c.GetShapes(m_Group) <= 0) continue;
                Matrix4x4 m = m_Group.localToWorldMatrix;
                for (int s = 0; s < m_Group.shapeCount; s++)
                {
                    var shape = m_Group.GetShape(s);
                    m_Group.GetShapeVertices(s, m_Tmp);
                    ShapeCount++;
                    switch (shape.shapeType)
                    {
                        case PhysicsShapeType2D.Circle:
                            Circle(m.MultiplyPoint3x4(m_Tmp[0]), shape.radius * Scale(m), col);
                            break;
                        case PhysicsShapeType2D.Capsule:
                            Capsule(m.MultiplyPoint3x4(m_Tmp[0]), m.MultiplyPoint3x4(m_Tmp[1]), shape.radius * Scale(m), col);
                            break;
                        case PhysicsShapeType2D.Polygon:
                            for (int i = 0; i < m_Tmp.Count; i++)
                                Seg(m.MultiplyPoint3x4(m_Tmp[i]), m.MultiplyPoint3x4(m_Tmp[(i + 1) % m_Tmp.Count]), col);
                            break;
                        default: // Edges
                            for (int i = 0; i + 1 < m_Tmp.Count; i++)
                                Seg(m.MultiplyPoint3x4(m_Tmp[i]), m.MultiplyPoint3x4(m_Tmp[i + 1]), col);
                            break;
                    }
                }
            }
            m_Mesh.Clear();
            m_Mesh.indexFormat = m_V.Count > 60000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            m_Mesh.SetVertices(m_V);
            m_Mesh.SetColors(m_C);
            m_Mesh.SetTriangles(m_I, 0);
            m_Mesh.RecalculateBounds();
        }

        static float Scale(Matrix4x4 m) => Mathf.Max(m.lossyScale.x, m.lossyScale.y);

        void Circle(Vector2 c, float r, Color col)
        {
            const int n = 28;
            for (int i = 0; i < n; i++)
            {
                float a0 = i * Mathf.PI * 2f / n, a1 = (i + 1) * Mathf.PI * 2f / n;
                Seg(c + r * new Vector2(Mathf.Cos(a0), Mathf.Sin(a0)), c + r * new Vector2(Mathf.Cos(a1), Mathf.Sin(a1)), col);
            }
            Seg(c, c + new Vector2(r, 0f), col);   // promień – widać obrót
        }

        void Capsule(Vector2 a, Vector2 b, float r, Color col)
        {
            Vector2 d = (b - a).sqrMagnitude > 1e-6f ? (b - a).normalized : Vector2.up;
            Vector2 n = new Vector2(-d.y, d.x) * r;
            Seg(a + n, b + n, col);
            Seg(a - n, b - n, col);
            float baseAng = Mathf.Atan2(n.y, n.x);
            const int k = 12;
            for (int i = 0; i < k; i++)
            {
                float t0 = baseAng + Mathf.PI * i / k, t1 = baseAng + Mathf.PI * (i + 1) / k;
                Seg(a + r * new Vector2(Mathf.Cos(t0), Mathf.Sin(t0)), a + r * new Vector2(Mathf.Cos(t1), Mathf.Sin(t1)), col);
                Seg(b - r * new Vector2(Mathf.Cos(t0), Mathf.Sin(t0)), b - r * new Vector2(Mathf.Cos(t1), Mathf.Sin(t1)), col);
            }
        }

        void Seg(Vector2 a, Vector2 b, Color col)
        {
            Vector2 d = b - a;
            if (d.sqrMagnitude < 1e-8f) return;
            Vector2 n = new Vector2(-d.y, d.x).normalized * (width * 0.5f);
            int i0 = m_V.Count;
            m_V.Add(a + n); m_V.Add(a - n); m_V.Add(b - n); m_V.Add(b + n);
            for (int i = 0; i < 4; i++) m_C.Add(col);
            m_I.Add(i0); m_I.Add(i0 + 1); m_I.Add(i0 + 2);
            m_I.Add(i0); m_I.Add(i0 + 2); m_I.Add(i0 + 3);
        }
    }
}
