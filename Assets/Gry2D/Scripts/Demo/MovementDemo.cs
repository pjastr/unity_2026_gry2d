using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Scena 09: sterowanie postacią – porównanie sposobów ruchu.
    ///  • AddForce (kod z case_2d) – siła w FixedUpdate, prędkość ograniczona tylko tłumieniem (Linear Damping),
    ///  • linearVelocity – prędkość ustawiana wprost: precyzyjnie, „arcade”,
    ///  • linearVelocity z przyspieszeniem – płynny start i hamowanie (MoveTowards).
    /// Wyłączenie sprawdzania podłoża odtwarza błąd z case_2d: skok w powietrzu bez końca.
    /// </summary>
    public class MovementDemo : MonoBehaviour
    {
        public PlayerController2D player;
        public TrailRenderer trail;

        ParamPanel m_Params;
        Rigidbody2D m_Rb;

        void Start()
        {
            m_Rb = player.GetComponent<Rigidbody2D>();
            m_Params = new ParamPanel { requireShift = true };
            m_Params.AddOptions("Sposób ruchu", () => (int)player.tryb, v => { player.tryb = (PlayerController2D.TrybRuchu)v; Apply(); },
                "AddForce (jak w case_2d)", "linearVelocity (wprost)", "linearVelocity + przyspieszenie");
            m_Params.Add("speed (prędkość)", () => player.speed, v => player.speed = v, 0.5f, 1f, 15f, v => v.ToString("0.0") + " j/s");
            m_Params.Add("moveForce (tryb AddForce)", () => player.moveForce, v => player.moveForce = v, 5f, 5f, 100f, v => v.ToString("0") + " N");
            m_Params.Add("Linear Damping (Rigidbody2D)", () => m_Rb.linearDamping, v => m_Rb.linearDamping = v, 0.5f, 0f, 10f, v => v.ToString("0.0"));
            m_Params.Add("Wysokość skoku", () => player.jumpHeight, v => player.jumpHeight = v, 0.25f, 0.5f, 6f, v => v.ToString("0.00") + " j");
            m_Params.AddOptions("Sprawdzanie podłoża", () => player.checkGround ? 1 : 0, v => player.checkGround = v == 1, "wył. (błąd z case_2d)", "wł. (OverlapBox pod stopami)");
            Apply();
        }

        void Apply()
        {
            // w trybie AddForce bez tłumienia prędkość rośnie bez końca – ustawiamy rozsądne tłumienie startowe
            if (player.tryb == PlayerController2D.TrybRuchu.SilaJakWCase && m_Rb.linearDamping < 0.5f) m_Rb.linearDamping = 2f;
            if (player.tryb != PlayerController2D.TrybRuchu.SilaJakWCase) m_Rb.linearDamping = 0f;
        }

        void Update()
        {
            m_Params.Update();
            var v = m_Rb.linearVelocity;
            string limit = player.tryb == PlayerController2D.TrybRuchu.SilaJakWCase
                ? $"\nPrędkość graniczna (siła = tłumienie): ≈ F / (m · damping) = {player.moveForce / (m_Rb.mass * Mathf.Max(0.01f, m_Rb.linearDamping)):0.0} j/s"
                : "";
            DemoHud.SetStatus("1", m_Params.Describe() +
                $"\nPrędkość: ({v.x:0.00}, {v.y:0.00}) j/s   |v| = {v.magnitude:0.00}" + limit +
                $"\nNa ziemi: <b>{(player.IsGrounded ? "tak" : "nie")}</b>   skoki od lądowania: {player.JumpsUsed}" +
                $"\nPrędkość skoku v = √(2·g·h) = √(2·{Mathf.Abs(Physics2D.gravity.y) * m_Rb.gravityScale:0.0}·{player.jumpHeight:0.00}) = {player.JumpVelocity:0.00} j/s" +
                (player.tryb == PlayerController2D.TrybRuchu.SilaJakWCase ? $"\nTryb AddForce: skok to impuls {player.jumpForce:0} N·s – wysokość zależy od masy i prędkości pionowej" : ""));
        }
    }
}
