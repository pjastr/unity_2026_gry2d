using System.Collections;
using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Przeciwnik patrolujący platformę:
    ///  • idzie w jedną stronę ze stałą prędkością (Rigidbody2D, Dynamic),
    ///  • zawraca, gdy promień (Raycast) przed nim nie trafia w podłoże (krawędź) albo trafia w ścianę,
    ///  • skok postaci na głowę (kontakt od góry) – przeciwnik ginie, postać odbija się w górę,
    ///  • zderzenie z boku – postać traci życie (PlayerHealth2D).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PatrolEnemy2D : MonoBehaviour
    {
        public float speed = 1.6f;
        public int direction = -1;
        [Tooltip("Odległość promienia przed przeciwnikiem")]
        public float probeAhead = 0.6f;
        public float probeDown = 0.5f;
        public LayerMask groundMask = ~0;
        public float stompBounce = 11f;
        [Tooltip("Rysuj promienie w oknie Game (LineRenderer)")]
        public bool showRays = false;

        Rigidbody2D m_Rb;
        SpriteRenderer m_Sr;
        Collider2D m_Col;
        bool m_Dead;
        LineRenderer m_Ray;

        void Awake()
        {
            m_Rb = GetComponent<Rigidbody2D>();
            m_Rb.freezeRotation = true;
            m_Sr = GetComponent<SpriteRenderer>();
            m_Col = GetComponent<Collider2D>();
        }

        void Start()
        {
            if (showRays)
            {
                var go = new GameObject("Promienie");
                go.transform.SetParent(transform, false);
                m_Ray = go.AddComponent<LineRenderer>();
                m_Ray.positionCount = 4;
                m_Ray.widthMultiplier = 0.04f;
                m_Ray.useWorldSpace = true;
                m_Ray.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
                m_Ray.startColor = m_Ray.endColor = new Color(1f, 0.9f, 0.2f);
                m_Ray.sortingLayerName = Warstwy.SortPierwszyPlan;
            }
        }

        void FixedUpdate()
        {
            if (m_Dead) return;
            Bounds b = m_Col.bounds;
            Vector2 front = new Vector2(direction > 0 ? b.max.x : b.min.x, b.min.y + 0.1f);
            Vector2 downOrigin = front + new Vector2(direction * 0.1f, 0f);
            var groundHit = Physics2D.Raycast(downOrigin, Vector2.down, probeDown, groundMask);
            var wallHit = Physics2D.Raycast(new Vector2(front.x, b.center.y), Vector2.right * direction, probeAhead * 0.5f, groundMask);
            bool wall = wallHit.collider != null && wallHit.collider != m_Col && !wallHit.collider.isTrigger
                        && wallHit.collider.GetComponentInParent<PlayerController2D>() == null;
            bool edge = groundHit.collider == null;
            if (m_Ray != null)
            {
                m_Ray.SetPosition(0, downOrigin);
                m_Ray.SetPosition(1, downOrigin + Vector2.down * probeDown);
                m_Ray.SetPosition(2, new Vector2(front.x, b.center.y));
                m_Ray.SetPosition(3, new Vector2(front.x + direction * probeAhead * 0.5f, b.center.y));
                m_Ray.startColor = m_Ray.endColor = edge || wall ? Color.red : new Color(1f, 0.9f, 0.2f);
            }
            if ((edge || wall) && IsOnGround())
                direction = -direction;
            m_Rb.linearVelocityX = direction * speed;
            if (m_Sr != null) m_Sr.flipX = direction > 0;
        }

        bool IsOnGround()
        {
            Bounds b = m_Col.bounds;
            return Physics2D.Raycast(new Vector2(b.center.x, b.min.y + 0.05f), Vector2.down, 0.15f, groundMask).collider != null;
        }

        void OnCollisionEnter2D(Collision2D c)
        {
            if (m_Dead) return;
            var pc = c.collider.GetComponentInParent<PlayerController2D>();
            if (pc == null) return;
            // kontakt od góry: spód postaci powyżej środka przeciwnika (sprawdzenie położenia jest odporne
            // na różne kąty zderzenia; można też badać normalną kontaktu c.GetContact(0).normal)
            bool fromAbove = c.collider.bounds.min.y > m_Col.bounds.center.y;
            if (fromAbove)
            {
                pc.Bounce(stompBounce);
                StartCoroutine(Die());
            }
            else
            {
                var hp = pc.GetComponent<PlayerHealth2D>();
                if (hp != null) hp.Damage(1, transform.position);
            }
        }

        IEnumerator Die()
        {
            m_Dead = true;
            DemoHud.Log($"<b>{name}</b> pokonany (skok na głowę)");
            GameSession2D.AddScore(5);
            m_Col.enabled = false;
            m_Rb.bodyType = RigidbodyType2D.Kinematic;
            m_Rb.linearVelocity = Vector2.zero;
            var anim = GetComponent<SpriteFrameAnimator>();
            if (anim != null) anim.Playing = false;
            Vector3 s = transform.localScale;
            for (float t = 0; t < 0.3f; t += Time.deltaTime)
            {
                transform.localScale = new Vector3(s.x * (1f + t), s.y * (1f - t / 0.35f), s.z);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
