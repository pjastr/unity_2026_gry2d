using System.Collections;
using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Ruchoma platforma: Rigidbody2D typu Kinematic przesuwany MovePosition między punktami A i B.
    /// Prędkość platformy (Velocity) dolicza PlayerController2D, gdy postać na niej stoi.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class MovingPlatform2D : MonoBehaviour
    {
        public Vector2 offsetB = new Vector2(4f, 0f);
        public float period = 4f;
        public Vector2 Velocity { get; private set; }

        Rigidbody2D m_Rb;
        Vector2 m_A;

        void Awake()
        {
            m_Rb = GetComponent<Rigidbody2D>();
            m_Rb.bodyType = RigidbodyType2D.Kinematic;
            m_Rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            m_A = m_Rb.position;
        }

        void FixedUpdate()
        {
            float k = 0.5f - 0.5f * Mathf.Cos(Time.time * 2f * Mathf.PI / Mathf.Max(0.1f, period));
            Vector2 p = m_A + offsetB * k;
            Velocity = (p - m_Rb.position) / Time.fixedDeltaTime;
            m_Rb.MovePosition(p);
        }
    }
}
