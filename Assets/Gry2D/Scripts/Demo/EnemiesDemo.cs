using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Scena 14: przeciwnicy i pułapki – patrol z wykrywaniem krawędzi (Raycast), skok na głowę,
    /// kolce, trampolina, ruchoma platforma (Kinematic), punkty kontrolne, życia i nietykalność.
    /// </summary>
    public class EnemiesDemo : MonoBehaviour
    {
        public PlayerHealth2D player;

        ParamPanel m_Params;
        float m_Speed = 1.6f;
        bool m_Rays = true;

        void Start()
        {
            m_Params = new ParamPanel { requireShift = true };
            m_Params.Add("Prędkość przeciwników", () => m_Speed, v => { m_Speed = v; Apply(); }, 0.2f, 0f, 5f, v => v.ToString("0.0") + " j/s");
            m_Params.AddOptions("Promienie przeciwników", () => m_Rays ? 1 : 0, v => { m_Rays = v == 1; Apply(); }, "ukryte", "widoczne");
            m_Params.Add("Nietykalność po trafieniu", () => player.invulnerableTime, v => player.invulnerableTime = v, 0.2f, 0f, 3f, v => v.ToString("0.0") + " s");
            Apply();
        }

        void Apply()
        {
            foreach (var e in FindObjectsByType<PatrolEnemy2D>(FindObjectsSortMode.None))
            {
                e.speed = m_Speed;
                var lr = e.GetComponentInChildren<LineRenderer>();
                if (lr != null) lr.enabled = m_Rays;
            }
        }

        void Update()
        {
            m_Params.Update();
            int enemies = FindObjectsByType<PatrolEnemy2D>(FindObjectsSortMode.None).Length;
            DemoHud.SetStatus("1", m_Params.Describe() +
                $"\nŻycia: <b>{player.Lives}/{player.maxLives}</b>{(player.Invulnerable ? " (nietykalny)" : "")}   przeciwnicy: {enemies}" +
                "\nPromienie przeciwnika: w dół przed nim (krawędź) i w przód (ściana) – czerwone = zawraca" +
                "\nSkocz przeciwnikowi na głowę; z boku – tracisz życie i odbijasz się." +
                "\nFlagi – punkty kontrolne (odrodzenie po upadku w przepaść).");
        }
    }
}
