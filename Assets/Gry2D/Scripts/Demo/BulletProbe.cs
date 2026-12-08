using UnityEngine;

namespace Gry2D
{
    /// <summary>Pocisk w scenie 06: zgłasza trafienie w ścianę albo przelot przez nią (tunelowanie przy Discrete).</summary>
    public class BulletProbe : MonoBehaviour
    {
        public RigidbodyDemo owner;
        bool m_Reported;
        Rigidbody2D m_Rb;
        float m_Speed;

        void Start()
        {
            m_Rb = GetComponent<Rigidbody2D>();
            m_Speed = m_Rb.linearVelocity.magnitude;
        }

        void OnCollisionEnter2D(Collision2D c)
        {
            if (m_Reported || owner == null) return;
            m_Reported = true;
            owner.Report(true, m_Speed, m_Rb.collisionDetectionMode);
        }

        void Update()
        {
            if (m_Reported || owner == null || owner.thinWall == null) return;
            if (transform.position.x > owner.thinWall.position.x + 0.6f)
            {
                m_Reported = true;
                owner.Report(false, m_Speed, m_Rb.collisionDetectionMode);
            }
        }
    }
}
