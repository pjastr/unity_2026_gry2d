using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Scena 13: kamera podążająca za postacią i paralaksa tła.
    /// Żółty prostokąt – strefa martwa (dead zone): dopóki postać jest w środku, kamera stoi.
    /// Warstwy tła mają różne współczynniki paralaksy (niebo 1, chmury 0,9, góry 0,7, wzgórza 0,45).
    /// </summary>
    public class CameraParallaxDemo : MonoBehaviour
    {
        public CameraFollow2D follow;
        public Parallax2D[] layers;
        public LineRenderer deadZoneLine;

        ParamPanel m_Params;
        bool m_Parallax = true;
        bool m_ShowZone = true;

        void Start()
        {
            m_Params = new ParamPanel { requireShift = true };
            m_Params.Add("Wygładzanie (smoothTime)", () => follow.smoothTime, v => follow.smoothTime = v, 0.05f, 0f, 1f, v => v.ToString("0.00") + " s");
            m_Params.Add("Strefa martwa – szerokość", () => follow.deadZone.x, v => follow.deadZone.x = v, 0.25f, 0f, 5f, v => "±" + v.ToString("0.00") + " j");
            m_Params.Add("Strefa martwa – wysokość", () => follow.deadZone.y, v => follow.deadZone.y = v, 0.25f, 0f, 4f, v => "±" + v.ToString("0.00") + " j");
            m_Params.Add("Wyprzedzanie (look-ahead)", () => follow.lookAhead, v => follow.lookAhead = v, 0.25f, 0f, 5f, v => v.ToString("0.00") + " j");
            m_Params.AddOptions("Granice poziomu", () => follow.useBounds ? 1 : 0, v => follow.useBounds = v == 1, "wył.", "wł.");
            m_Params.AddOptions("Paralaksa", () => m_Parallax ? 1 : 0, v => { m_Parallax = v == 1; foreach (var l in layers) l.parallaxEnabled = m_Parallax; }, "wył. (tło jak teren)", "wł.");
            m_Params.AddOptions("Pokaż strefę martwą", () => m_ShowZone ? 1 : 0, v => m_ShowZone = v == 1, "nie", "tak");
        }

        void LateUpdate()
        {
            deadZoneLine.enabled = m_ShowZone;
            Vector2 f = follow.Focus;
            Vector2 d = follow.deadZone;
            deadZoneLine.positionCount = 5;
            deadZoneLine.SetPosition(0, new Vector3(f.x - d.x, f.y - d.y, 0));
            deadZoneLine.SetPosition(1, new Vector3(f.x + d.x, f.y - d.y, 0));
            deadZoneLine.SetPosition(2, new Vector3(f.x + d.x, f.y + d.y, 0));
            deadZoneLine.SetPosition(3, new Vector3(f.x - d.x, f.y + d.y, 0));
            deadZoneLine.SetPosition(4, new Vector3(f.x - d.x, f.y - d.y, 0));
        }

        void Update()
        {
            m_Params.Update();
            string ls = "";
            foreach (var l in layers) ls += $"\n  {l.name}: factorX = {l.factorX:0.00}";
            var p = follow.transform.position;
            DemoHud.SetStatus("1", m_Params.Describe() +
                $"\nKamera: ({p.x:0.00}, {p.y:0.00})   ognisko strefy: ({follow.Focus.x:0.00}, {follow.Focus.y:0.00})" +
                "\n<b>Paralaksa</b>: pozycja = start + przesunięcie_kamery × factor" + ls);
        }
    }
}
