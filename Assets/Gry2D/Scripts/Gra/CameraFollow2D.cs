using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Kamera 2D podążająca za postacią (bez dodatkowych pakietów – odpowiednik prostej konfiguracji Cinemachine):
    ///  • strefa martwa (dead zone) – kamera rusza się dopiero, gdy postać wyjdzie z prostokąta wokół środka,
    ///  • wygładzanie (SmoothDamp) – kamera dogania cel z opóźnieniem,
    ///  • wyprzedzanie (look-ahead) – kamera pokazuje więcej w kierunku ruchu,
    ///  • granice poziomu – kamera nie pokazuje obszaru poza poziomem,
    ///  • przyciąganie do siatki pikseli (pixel snap) – ostra grafika pikselowa.
    /// Ruch kamery w LateUpdate – po ruchu postaci w danej klatce.
    /// </summary>
    [DefaultExecutionOrder(500)]
    public class CameraFollow2D : MonoBehaviour
    {
        public Transform target;
        public Vector2 offset = new Vector2(0f, 1.2f);
        [Tooltip("Czas wygładzania [s]; 0 = kamera przyklejona do celu")]
        public float smoothTime = 0.18f;
        [Tooltip("Połowa szerokości i wysokości strefy martwej [j]")]
        public Vector2 deadZone = new Vector2(1.2f, 0.8f);
        [Tooltip("Wyprzedzanie w kierunku ruchu [j]")]
        public float lookAhead = 2f;
        public float lookAheadSmooth = 0.5f;
        public bool useBounds = true;
        public Rect bounds = new Rect(-10, -5, 60, 20);
        [Tooltip("Zaokrąglanie pozycji do siatki pikseli (0 = wyłączone); wartość = Pixels Per Unit")]
        public float pixelSnapPPU = 0f;

        Vector3 m_Velocity;
        Vector2 m_Focus;
        float m_LookAhead;
        float m_LookVel;
        Camera m_Cam;
        Rigidbody2D m_TargetRb;

        public Vector2 Focus => m_Focus;

        void Start()
        {
            m_Cam = GetComponent<Camera>();
            if (target != null)
            {
                m_Focus = (Vector2)target.position;
                m_TargetRb = target.GetComponent<Rigidbody2D>();
                SnapTo(m_Focus + offset);
            }
        }

        public void SnapToTarget()
        {
            if (target == null) return;
            m_Focus = target.position;
            m_LookAhead = 0f;
            m_Velocity = Vector3.zero;
            SnapTo(m_Focus + offset);
        }

        void SnapTo(Vector2 p)
        {
            var pos = Clamp(new Vector3(p.x, p.y, transform.position.z));
            transform.position = pos;
        }

        void LateUpdate()
        {
            if (target == null) return;
            Vector2 t = target.position;

            // strefa martwa: punkt skupienia przesuwa się tylko o tyle, o ile cel wyszedł poza prostokąt
            float dx = t.x - m_Focus.x;
            if (dx > deadZone.x) m_Focus.x = t.x - deadZone.x;
            else if (dx < -deadZone.x) m_Focus.x = t.x + deadZone.x;
            float dy = t.y - m_Focus.y;
            if (dy > deadZone.y) m_Focus.y = t.y - deadZone.y;
            else if (dy < -deadZone.y) m_Focus.y = t.y + deadZone.y;

            // wyprzedzanie zgodnie z kierunkiem prędkości postaci
            float vx = m_TargetRb != null ? m_TargetRb.linearVelocityX : 0f;
            float wanted = Mathf.Abs(vx) > 0.5f ? Mathf.Sign(vx) * lookAhead : m_LookAhead;
            m_LookAhead = Mathf.SmoothDamp(m_LookAhead, wanted, ref m_LookVel, lookAheadSmooth);

            Vector3 goal = new Vector3(m_Focus.x + offset.x + m_LookAhead, m_Focus.y + offset.y, transform.position.z);
            goal = Clamp(goal);
            Vector3 p = smoothTime <= 0f ? goal : Vector3.SmoothDamp(transform.position, goal, ref m_Velocity, smoothTime);
            if (pixelSnapPPU > 0f)
            {
                p.x = Mathf.Round(p.x * pixelSnapPPU) / pixelSnapPPU;
                p.y = Mathf.Round(p.y * pixelSnapPPU) / pixelSnapPPU;
            }
            transform.position = p;
        }

        Vector3 Clamp(Vector3 p)
        {
            if (!useBounds || m_Cam == null) m_Cam = GetComponent<Camera>();
            if (!useBounds || m_Cam == null || !m_Cam.orthographic) return p;
            float h = m_Cam.orthographicSize;
            float w = h * m_Cam.aspect;
            float minX = bounds.xMin + w, maxX = bounds.xMax - w;
            float minY = bounds.yMin + h, maxY = bounds.yMax - h;
            p.x = minX > maxX ? bounds.center.x : Mathf.Clamp(p.x, minX, maxX);
            p.y = minY > maxY ? bounds.center.y : Mathf.Clamp(p.y, minY, maxY);
            return p;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.2f);
            Gizmos.DrawWireCube(new Vector3(m_Focus.x, m_Focus.y, 0), new Vector3(deadZone.x * 2, deadZone.y * 2, 0));
            if (useBounds)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireCube(bounds.center, bounds.size);
            }
        }
    }
}
