using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Scena 08: wyzwalacze, kolizje, warstwy i zapytania fizyki.
    ///  • monety i strefa – Collider2D z Is Trigger (OnTriggerEnter2D / Exit2D),
    ///  • skrzynie – zwykłe kolizje (OnCollisionEnter2D),
    ///  • bloki „Duchy” leżą na warstwie Duchy; Physics2D.IgnoreLayerCollision wyłącza kolizje Gracz ↔ Duchy
    ///    (to samo ustawia macierz Layer Collision Matrix w Project Settings > Physics 2D),
    ///  • Physics2D.Raycast – promień przed postacią, Physics2D.OverlapCircle – monety w promieniu.
    /// </summary>
    public class TriggersDemo : MonoBehaviour
    {
        public PlayerController2D player;
        public LineRenderer rayLine;
        public LineRenderer circleLine;

        ParamPanel m_Params;
        bool m_GhostCollide = false;
        float m_Radius = 2.5f, m_RayLength = 6f;
        readonly Collider2D[] m_Overlap = new Collider2D[32];
        string m_RayInfo = "", m_OverlapInfo = "";

        void Start()
        {
            m_Params = new ParamPanel { requireShift = true };
            m_Params.AddOptions("Kolizja Gracz ↔ Duchy", () => m_GhostCollide ? 1 : 0, v => { m_GhostCollide = v == 1; ApplyLayers(); }, "wyłączona (przenika)", "włączona (blokuje)");
            m_Params.Add("Promień OverlapCircle", () => m_Radius, v => m_Radius = v, 0.25f, 0.5f, 6f, v => v.ToString("0.00") + " j");
            m_Params.Add("Długość Raycast", () => m_RayLength, v => m_RayLength = v, 0.5f, 1f, 15f, v => v.ToString("0.0") + " j");
            ApplyLayers();
        }

        void ApplyLayers()
        {
            Physics2D.IgnoreLayerCollision(Warstwy.Gracz, Warstwy.Duchy, !m_GhostCollide);
        }

        void OnDestroy() => Physics2D.IgnoreLayerCollision(Warstwy.Gracz, Warstwy.Duchy, false);

        void FixedUpdate()
        {
            if (player == null) return;
            Vector2 origin = (Vector2)player.transform.position + Vector2.up * 0.6f;
            var sr = player.GetComponentInChildren<SpriteRenderer>();
            Vector2 dir = sr != null && sr.flipX ? Vector2.left : Vector2.right;
            // maska: wszystko oprócz warstwy gracza i znajdźek
            int mask = ~((1 << Warstwy.Gracz) | (1 << Warstwy.Znajdzki));
            if (!m_GhostCollide) mask &= ~(1 << Warstwy.Duchy);
            var hit = Physics2D.Raycast(origin, dir, m_RayLength, mask);
            Vector2 end = hit.collider != null ? hit.point : origin + dir * m_RayLength;
            rayLine.SetPosition(0, origin);
            rayLine.SetPosition(1, end);
            rayLine.startColor = rayLine.endColor = hit.collider != null ? new Color(1f, 0.4f, 0.3f) : new Color(1f, 1f, 1f, 0.6f);
            m_RayInfo = hit.collider != null
                ? $"Raycast trafił: <b>{hit.collider.name}</b>, odległość {hit.distance:0.00} j, normalna ({hit.normal.x:0.0}, {hit.normal.y:0.0})"
                : "Raycast: brak trafienia";

            var filter = new ContactFilter2D();
            filter.SetLayerMask(1 << Warstwy.Znajdzki);
            filter.useTriggers = true;
            int n = Physics2D.OverlapCircle(player.transform.position + Vector3.up * 0.6f, m_Radius, filter, m_Overlap);
            m_OverlapInfo = $"OverlapCircle (warstwa Znajdzki): {n} w zasięgu";
            const int seg = 40;
            circleLine.positionCount = seg;
            for (int i = 0; i < seg; i++)
            {
                float a = i * Mathf.PI * 2f / seg;
                circleLine.SetPosition(i, player.transform.position + Vector3.up * 0.6f + new Vector3(Mathf.Cos(a), Mathf.Sin(a)) * m_Radius);
            }
        }

        void Update()
        {
            m_Params.Update();
            DemoHud.SetStatus("1", m_Params.Describe() + "\n" + m_RayInfo + "\n" + m_OverlapInfo +
                "\nWarstwy: Gracz (6), Teren (7), Przeciwnicy (8), Znajdzki (9), Duchy (10)" +
                "\nMonety i strefa: Is Trigger = wł. – nie blokują ruchu, tylko zgłaszają zdarzenia");
        }
    }
}
