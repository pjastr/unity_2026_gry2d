using System.Collections;
using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Życia postaci: obrażenia z odrzutem, chwilowa nietykalność (miganie sprite'a),
    /// odrodzenie w ostatnim punkcie kontrolnym po upadku w przepaść lub utracie życia.
    /// </summary>
    [RequireComponent(typeof(PlayerController2D))]
    public class PlayerHealth2D : MonoBehaviour
    {
        public int maxLives = 3;
        public float invulnerableTime = 1.2f;
        public Vector2 knockback = new Vector2(6f, 7f);
        [Tooltip("Poniżej tej wysokości postać traci życie i wraca do punktu kontrolnego")]
        public float killY = -8f;
        public Vector3 respawnPoint;

        public int Lives { get; private set; }
        public bool Invulnerable => Time.time < m_InvUntil;

        PlayerController2D m_Pc;
        SpriteRenderer m_Sr;
        float m_InvUntil;

        void Awake()
        {
            m_Pc = GetComponent<PlayerController2D>();
            m_Sr = GetComponentInChildren<SpriteRenderer>();
            Lives = maxLives;
            respawnPoint = transform.position;
        }

        void Update()
        {
            if (transform.position.y < killY)
            {
                DemoHud.Log("Upadek w przepaść – powrót do punktu kontrolnego");
                LoseLife();
                Respawn();
            }
            if (m_Sr != null)
                m_Sr.enabled = !Invulnerable || Mathf.Repeat(Time.time * 12f, 1f) > 0.35f;
        }

        public void Damage(int amount, Vector3 from)
        {
            if (Invulnerable || Lives <= 0) return;
            float dir = Mathf.Sign(transform.position.x - from.x);
            if (dir == 0f) dir = 1f;
            m_Pc.Knockback(new Vector2(dir * knockback.x, knockback.y));
            DemoHud.Log($"Obrażenia: -{amount}");
            LoseLife(amount);
        }

        void LoseLife(int amount = 1)
        {
            Lives = Mathf.Max(0, Lives - amount);
            m_InvUntil = Time.time + invulnerableTime;
            GameSession2D.LivesChanged(Lives, maxLives);
            if (Lives <= 0)
                GameSession2D.Lose();
        }

        public void Respawn()
        {
            var rb = GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;
            rb.position = respawnPoint;
            transform.position = respawnPoint;
            var cam = Camera.main != null ? Camera.main.GetComponent<CameraFollow2D>() : null;
            if (cam != null) cam.SnapToTarget();
        }

        public void RestoreAll()
        {
            Lives = maxLives;
            GameSession2D.LivesChanged(Lives, maxLives);
        }
    }
}
