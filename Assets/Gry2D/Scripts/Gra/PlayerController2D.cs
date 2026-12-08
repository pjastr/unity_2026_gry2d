using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Sterowanie postacią w platformówce 2D (widok z boku).
    ///
    /// Wejście: Input System, akcje Player/Move (A/D, strzałki) i Player/Jump (Spacja).
    /// Fizyka: Rigidbody2D (Dynamic, Freeze Rotation Z) + Collider2D z materiałem bez tarcia.
    /// Odczyt wejścia w Update, zmiana prędkości w FixedUpdate (krok fizyki).
    ///
    /// Tryby ruchu (pole "tryb"):
    ///  • SilaJakWCase – AddForce w poziomie i impuls przy skoku (kod z case_2d): postać się „rozpędza” i ślizga,
    ///  • Predkosc     – prędkość ustawiana wprost (linearVelocityX = kierunek × speed): natychmiastowa reakcja,
    ///  • Przyspieszenie – prędkość zmierza do docelowej z przyspieszeniem / hamowaniem (MoveTowards).
    ///
    /// „Wyczucie” skoku: coyote time, bufor skoku, zmienna wysokość skoku, szybsze opadanie.
    /// Parametry Animatora: isMoving (bool), vspeed (float), grounded (bool), jump (trigger).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController2D : MonoBehaviour
    {
        public enum TrybRuchu { SilaJakWCase, Predkosc, Przyspieszenie }

        [Header("Ruch poziomy")]
        public TrybRuchu tryb = TrybRuchu.Przyspieszenie;
        [Tooltip("Maksymalna prędkość pozioma [j/s]")]
        public float speed = 7f;
        [Tooltip("Przyspieszenie na ziemi [j/s²] (tryb Przyspieszenie)")]
        public float acceleration = 70f;
        [Tooltip("Hamowanie na ziemi [j/s²] (tryb Przyspieszenie)")]
        public float deceleration = 90f;
        [Range(0f, 1f), Tooltip("Mnożnik przyspieszenia w powietrzu")]
        public float airControl = 0.65f;
        [Tooltip("Siła pozioma w trybie SilaJakWCase (AddForce w każdym kroku fizyki)")]
        public float moveForce = 25f;

        [Header("Skok")]
        [Tooltip("Wysokość skoku [j]. Prędkość startowa v = √(2·g·h)")]
        public float jumpHeight = 2.6f;
        [Tooltip("Siła impulsu w trybie SilaJakWCase (ForceMode2D.Impulse)")]
        public float jumpForce = 10f;
        [Tooltip("Ile razy można skoczyć bez dotykania ziemi (1 = zwykły skok, 2 = podwójny)")]
        public int maxJumps = 1;
        [Tooltip("Sprawdzanie, czy postać stoi (bez tego – skok w powietrzu bez ograniczeń, jak w case_2d)")]
        public bool checkGround = true;

        [Header("Wyczucie skoku")]
        [Tooltip("Coyote time – skok jest możliwy jeszcze przez chwilę po zejściu z krawędzi [s]")]
        public float coyoteTime = 0.1f;
        [Tooltip("Bufor skoku – Spacja wciśnięta tuż przed lądowaniem zostaje zapamiętana [s]")]
        public float jumpBuffer = 0.12f;
        [Tooltip("Puszczenie Spacji w trakcie wznoszenia skraca skok")]
        public bool variableJump = true;
        [Range(0.1f, 1f)] public float jumpCutMultiplier = 0.45f;
        [Tooltip("Mnożnik grawitacji przy opadaniu (szybsze, „cięższe” lądowanie)")]
        public float fallGravityMultiplier = 1.7f;
        public float maxFallSpeed = 18f;

        [Header("Podłoże")]
        public Vector2 groundCheckOffset = new Vector2(0f, -0.02f);
        public Vector2 groundCheckSize = new Vector2(0.45f, 0.12f);
        public LayerMask groundMask = ~0;

        [Header("Inne")]
        [Tooltip("Odbijanie sprite'a (flipX) zależnie od kierunku ruchu")]
        public bool flipSprite = true;
        [Tooltip("Wejście z klawiatury (wyłączane np. na chwilę po trafieniu)")]
        public bool inputEnabled = true;

        // ---- stan (do odczytu przez dema i HUD) ----
        public bool IsGrounded { get; private set; }
        public Collider2D GroundCollider { get; private set; }
        public float MoveInput { get; private set; }
        public string LastJumpInfo { get; private set; } = "";
        public int JumpsUsed => m_JumpsUsed;
        public Rigidbody2D Body => m_Rb;

        Rigidbody2D m_Rb;
        Animator m_Anim;
        SpriteRenderer m_Sprite;
        Collider2D m_Collider;
        float m_BaseGravity;
        float m_LastGroundedTime = -10f;
        float m_LastJumpPressedTime = -10f;
        bool m_JumpHeld;
        bool m_JumpRequested;
        bool m_IsJumping;
        int m_JumpsUsed;
        float m_ControlLockUntil;
        float m_DropUntil;
        Collider2D m_DropCollider;
        readonly Collider2D[] m_Hits = new Collider2D[8];
        readonly System.Collections.Generic.HashSet<string> m_AnimParams = new System.Collections.Generic.HashSet<string>();

        void Awake()
        {
            m_Rb = GetComponent<Rigidbody2D>();
            m_Anim = GetComponentInChildren<Animator>();
            m_Sprite = GetComponentInChildren<SpriteRenderer>();
            m_Collider = GetComponent<Collider2D>();
            m_BaseGravity = m_Rb.gravityScale;
            if (m_Anim != null)
                foreach (var p in m_Anim.parameters) m_AnimParams.Add(p.name);
        }

        // ustawiamy tylko parametry, które istnieją w kontrolerze (inaczej Unity zgłasza ostrzeżenie w każdej klatce)
        void AnimBool(string n, bool v) { if (m_AnimParams.Contains(n)) m_Anim.SetBool(n, v); }
        void AnimFloat(string n, float v) { if (m_AnimParams.Contains(n)) m_Anim.SetFloat(n, v); }
        void AnimTrigger(string n) { if (m_Anim != null && m_AnimParams.Contains(n)) m_Anim.SetTrigger(n); }

        /// <summary>Prędkość startowa skoku na wysokość h: v = √(2·g·h), g = |Physics2D.gravity.y| · gravityScale.</summary>
        public float JumpVelocity => Mathf.Sqrt(2f * Mathf.Abs(Physics2D.gravity.y) * m_BaseGravity * Mathf.Max(0.05f, jumpHeight));

        void Update()
        {
            bool shift = ParamPanel.ShiftHeld;   // Shift + WASD zmienia parametry sceny, nie rusza postacią
            Vector2 move = inputEnabled && !shift && Time.time >= m_ControlLockUntil ? DemoInput.ReadVector2(DemoInput.Move) : Vector2.zero;
            MoveInput = Mathf.Abs(move.x) > 0.2f ? Mathf.Sign(move.x) : 0f;

            if (inputEnabled && DemoInput.PressedThisFrame(DemoInput.Jump))
            {
                if (move.y < -0.5f && TryDropThrough())
                    m_LastJumpPressedTime = -10f;
                else
                {
                    m_LastJumpPressedTime = Time.time;
                    m_JumpRequested = true;
                }
            }
            m_JumpHeld = inputEnabled && DemoInput.IsPressed(DemoInput.Jump);

            if (flipSprite && m_Sprite != null && MoveInput != 0f)
                m_Sprite.flipX = MoveInput < 0f;

            if (m_Anim != null && m_Anim.runtimeAnimatorController != null)
            {
                AnimBool("isMoving", MoveInput != 0f);
                AnimFloat("vspeed", m_Rb.linearVelocityY);
                AnimBool("grounded", IsGrounded);
            }
        }

        void FixedUpdate()
        {
            UpdateGround();
            if (m_DropCollider != null && Time.time > m_DropUntil)
            {
                Physics2D.IgnoreCollision(m_Collider, m_DropCollider, false);
                m_DropCollider = null;
            }

            // ---- ruch poziomy ----
            float target = MoveInput * speed;
            switch (tryb)
            {
                case TrybRuchu.SilaJakWCase:
                    // kod z case_2d: siła w każdym kroku – prędkość rośnie, dopóki nie zrównoważy jej tłumienie (Linear Damping)
                    if (MoveInput != 0f)
                        m_Rb.AddForce(Vector2.right * moveForce * MoveInput);
                    break;
                case TrybRuchu.Predkosc:
                    m_Rb.linearVelocityX = target + PlatformVelocityX();
                    break;
                default:
                    float accel = (Mathf.Abs(target) > 0.01f ? acceleration : deceleration) * (IsGrounded ? 1f : airControl);
                    // śliskie podłoże (materiał o małym tarciu, np. lód) – słabe przyspieszanie i hamowanie
                    var mat = GroundCollider != null ? GroundCollider.sharedMaterial : null;
                    if (IsGrounded && mat != null && mat.friction < 0.1f) accel *= 0.12f;
                    float vx = m_Rb.linearVelocityX - PlatformVelocityX();
                    vx = Mathf.MoveTowards(vx, target, accel * Time.fixedDeltaTime);
                    m_Rb.linearVelocityX = vx + PlatformVelocityX();
                    break;
            }

            // ---- skok ----
            bool buffered = jumpBuffer > 0f ? Time.time - m_LastJumpPressedTime <= jumpBuffer : m_JumpRequested;
            if (buffered)
            {
                float sinceGround = Time.time - m_LastGroundedTime;
                bool canGroundJump = !checkGround || IsGrounded || (coyoteTime > 0f && sinceGround <= coyoteTime && m_JumpsUsed == 0);
                bool canAirJump = checkGround && !canGroundJump && m_JumpsUsed < maxJumps && m_JumpsUsed > 0;
                if (canGroundJump || canAirJump)
                {
                    string info = !checkGround ? "skok bez sprawdzania podłoża" :
                        IsGrounded ? "skok z ziemi" :
                        canGroundJump ? $"skok w coyote time ({sinceGround:0.00} s po zejściu z krawędzi)" : $"skok w powietrzu nr {m_JumpsUsed + 1}";
                    if (Time.time - m_LastJumpPressedTime > 0.02f && IsGrounded)
                        info += $" – z bufora ({Time.time - m_LastJumpPressedTime:0.00} s przed lądowaniem)";
                    DoJump();
                    LastJumpInfo = info;
                    if (canGroundJump) m_JumpsUsed = 1; else m_JumpsUsed++;
                }
            }
            m_JumpRequested = false;

            // ---- zmienna wysokość skoku i szybsze opadanie ----
            float g = m_BaseGravity;
            if (m_Rb.linearVelocityY < -0.01f)
            {
                g *= fallGravityMultiplier;
                m_IsJumping = false;
            }
            else if (m_IsJumping && variableJump && !m_JumpHeld && m_Rb.linearVelocityY > 0f)
            {
                m_Rb.linearVelocityY *= jumpCutMultiplier;   // puszczona Spacja – ucinamy wznoszenie
                m_IsJumping = false;
            }
            m_Rb.gravityScale = g;
            if (m_Rb.linearVelocityY < -maxFallSpeed)
                m_Rb.linearVelocityY = -maxFallSpeed;
        }

        void DoJump()
        {
            m_LastJumpPressedTime = -10f;
            m_IsJumping = true;
            IsGrounded = false;
            GroundCollider = null;
            if (tryb == TrybRuchu.SilaJakWCase)
            {
                // case_2d: playerRb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse) – zależy od masy i bieżącej prędkości
                m_Rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
            else
            {
                m_Rb.linearVelocityY = JumpVelocity;   // ta sama wysokość niezależnie od masy i prędkości przed skokiem
            }
            AnimTrigger("jump");
        }

        void UpdateGround()
        {
            Vector2 c = (Vector2)transform.position + groundCheckOffset;
            int n = Physics2D.OverlapBox(c, groundCheckSize, 0f, ContactFilter(), m_Hits);
            Collider2D found = null;
            for (int i = 0; i < n; i++)
            {
                var h = m_Hits[i];
                if (h == null || h == m_Collider || h.isTrigger || h.transform.IsChildOf(transform) || h == m_DropCollider)
                    continue;
                found = h;
                break;
            }
            // na ziemi tylko, gdy nie lecimy w górę (inaczej skok „odbijałby się” od krawędzi platformy)
            bool grounded = found != null && m_Rb.linearVelocityY <= 0.05f + PlatformVelocityY(found);
            IsGrounded = grounded;
            GroundCollider = grounded ? found : null;
            if (grounded)
            {
                m_LastGroundedTime = Time.time;
                m_JumpsUsed = 0;
                m_IsJumping = false;
            }
        }

        ContactFilter2D ContactFilter()
        {
            var f = new ContactFilter2D();
            f.SetLayerMask(groundMask);
            f.useTriggers = false;
            return f;
        }

        float PlatformVelocityX()
        {
            var mp = GroundCollider != null ? GroundCollider.GetComponentInParent<MovingPlatform2D>() : null;
            return mp != null ? mp.Velocity.x : 0f;
        }

        static float PlatformVelocityY(Collider2D c)
        {
            var mp = c != null ? c.GetComponentInParent<MovingPlatform2D>() : null;
            return mp != null ? Mathf.Max(0f, mp.Velocity.y) : 0f;
        }

        /// <summary>Strzałka w dół + Spacja na kładce jednokierunkowej (PlatformEffector2D) – zeskok przez kładkę.</summary>
        bool TryDropThrough()
        {
            if (GroundCollider == null || m_Collider == null)
                return false;
            if (GroundCollider.GetComponent<PlatformEffector2D>() == null)
                return false;
            m_DropCollider = GroundCollider;
            m_DropUntil = Time.time + 0.35f;
            Physics2D.IgnoreCollision(m_Collider, m_DropCollider, true);
            return true;
        }

        /// <summary>Odrzut (np. po trafieniu przez przeciwnika); na chwilę blokuje sterowanie.</summary>
        public void Knockback(Vector2 velocity, float lockTime = 0.25f)
        {
            m_Rb.linearVelocity = velocity;
            m_ControlLockUntil = Time.time + lockTime;
            m_IsJumping = false;
        }

        /// <summary>Odbicie w górę (skok na przeciwnika, trampolina).</summary>
        public void Bounce(float velocityY)
        {
            m_Rb.linearVelocityY = velocityY;
            m_IsJumping = false;
            m_JumpsUsed = 1;
            IsGrounded = false;
            AnimTrigger("jump");
        }

        public void ResetGravity()
        {
            if (m_Rb != null) m_Rb.gravityScale = m_BaseGravity;
        }

        public void SetBaseGravity(float g)
        {
            m_BaseGravity = g;
            if (m_Rb != null) m_Rb.gravityScale = g;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = IsGrounded ? Color.green : Color.yellow;
            Gizmos.DrawWireCube((Vector2)transform.position + groundCheckOffset, groundCheckSize);
        }
    }
}
