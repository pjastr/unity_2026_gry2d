using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Ruch w widoku z góry (top-down, np. The Legend of Zelda): postać porusza się w płaszczyźnie X–Y,
    /// grawitacja wyłączona (Rigidbody2D.gravityScale = 0), obrót zablokowany.
    /// Ruch po przekątnej ma tę samą prędkość co w osiach (wektor wejścia jest normalizowany).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class TopDownController2D : MonoBehaviour
    {
        public float speed = 4.5f;
        [Tooltip("Przyspieszenie [j/s²]; 0 = prędkość ustawiana natychmiast")]
        public float acceleration = 40f;
        public bool flipSprite = true;

        public Vector2 Velocity => m_Rb != null ? m_Rb.linearVelocity : Vector2.zero;

        Rigidbody2D m_Rb;
        SpriteRenderer m_Sprite;
        Animator m_Anim;
        Vector2 m_Input;

        void Awake()
        {
            m_Rb = GetComponent<Rigidbody2D>();
            m_Rb.gravityScale = 0f;
            m_Rb.freezeRotation = true;
            m_Sprite = GetComponentInChildren<SpriteRenderer>();
            m_Anim = GetComponentInChildren<Animator>();
        }

        void Update()
        {
            m_Input = ParamPanel.ShiftHeld ? Vector2.zero : DemoInput.ReadVector2(DemoInput.Move);
            if (m_Input.sqrMagnitude > 1f) m_Input.Normalize();
            if (flipSprite && m_Sprite != null && Mathf.Abs(m_Input.x) > 0.2f)
                m_Sprite.flipX = m_Input.x < 0f;
            if (m_Anim != null && m_Anim.runtimeAnimatorController != null && m_Anim.parameterCount > 0)
                m_Anim.SetBool("isMoving", m_Input.sqrMagnitude > 0.04f);
        }

        void FixedUpdate()
        {
            Vector2 target = m_Input * speed;
            m_Rb.linearVelocity = acceleration <= 0f ? target
                : Vector2.MoveTowards(m_Rb.linearVelocity, target, acceleration * Time.fixedDeltaTime);
        }
    }
}
