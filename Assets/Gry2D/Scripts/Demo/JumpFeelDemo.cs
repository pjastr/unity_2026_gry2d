using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Scena 10: „wyczucie” skoku (game feel) – drobne poprawki, które sprawiają, że sterowanie jest przyjazne:
    ///  • coyote time – skok jeszcze chwilę po zejściu z krawędzi,
    ///  • bufor skoku – Spacja wciśnięta tuż przed lądowaniem nie przepada,
    ///  • zmienna wysokość – krótkie naciśnięcie = niski skok,
    ///  • szybsze opadanie – większa grawitacja przy spadaniu,
    ///  • podwójny skok.
    /// Ślad (TrailRenderer) pokazuje tor lotu.
    /// </summary>
    public class JumpFeelDemo : MonoBehaviour
    {
        public PlayerController2D player;

        ParamPanel m_Params;
        static readonly float[] k_Coyote = { 0f, 0.1f, 0.2f };
        static readonly float[] k_Buffer = { 0f, 0.12f, 0.25f };
        string m_Last = "";

        void Start()
        {
            m_Params = new ParamPanel { requireShift = true };
            m_Params.AddOptions("Coyote time", () => Index(k_Coyote, player.coyoteTime), v => player.coyoteTime = k_Coyote[v], "0 (wył.)", "0,10 s", "0,20 s");
            m_Params.AddOptions("Bufor skoku", () => Index(k_Buffer, player.jumpBuffer), v => player.jumpBuffer = k_Buffer[v], "0 (wył.)", "0,12 s", "0,25 s");
            m_Params.AddOptions("Zmienna wysokość skoku", () => player.variableJump ? 1 : 0, v => player.variableJump = v == 1, "wył.", "wł. (puść Spację – niższy skok)");
            m_Params.Add("Mnożnik grawitacji przy opadaniu", () => player.fallGravityMultiplier, v => player.fallGravityMultiplier = v, 0.1f, 1f, 3f, v => v.ToString("0.0") + "×");
            m_Params.AddOptions("Liczba skoków", () => player.maxJumps - 1, v => player.maxJumps = v + 1, "1 (zwykły)", "2 (podwójny skok)");
        }

        static int Index(float[] arr, float v)
        {
            int best = 0;
            for (int i = 1; i < arr.Length; i++) if (Mathf.Abs(arr[i] - v) < Mathf.Abs(arr[best] - v)) best = i;
            return best;
        }

        void Update()
        {
            m_Params.Update();
            if (player.LastJumpInfo != m_Last)
            {
                m_Last = player.LastJumpInfo;
                if (!string.IsNullOrEmpty(m_Last)) DemoHud.Log(m_Last);
            }
            var rb = player.Body;
            DemoHud.SetStatus("1", m_Params.Describe() +
                $"\nNa ziemi: <b>{(player.IsGrounded ? "tak" : "nie")}</b>   v_y = {rb.linearVelocityY:0.00} j/s   gravityScale = {rb.gravityScale:0.00}" +
                "\nSpróbuj: zejdź z krawędzi i skocz chwilę później; wciśnij Spację tuż przed lądowaniem; krótko stuknij Spację.");
        }
    }
}
