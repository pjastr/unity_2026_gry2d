using UnityEngine;
using UnityEngine.Rendering;

namespace Gry2D
{
    /// <summary>
    /// Scena 03: kolejność rysowania sprite'ów.
    /// Lewa część – warstwy sortowania (Sorting Layer) i Order in Layer: postać przechodzi między tłem a pierwszym planem.
    /// Prawa część – ogród z widokiem z góry: sortowanie po osi Y (Transparency Sort Mode = Custom Axis (0, 1, 0))
    /// i Sprite Sort Point = Pivot (pivot u podstawy drzewa) – postać chowa się za drzewem, gdy jest „wyżej”.
    /// </summary>
    public class SortingDemo : DemoActionBase
    {
        public SpriteRenderer layeredHero;
        public Camera cam;
        public SpriteRenderer[] gardenObjects;
        public SpriteRenderer gardenPlayer;

        ParamPanel m_Params;
        int m_Layer = 3;
        int m_Order;
        bool m_SortY = true;
        bool m_Pivot = true;

        void Start()
        {
            m_Params = new ParamPanel { requireShift = true };
            m_Params.AddOptions("Sorting Layer postaci (lewo)", () => m_Layer, v => { m_Layer = v; Apply(); }, Warstwy.Sortowanie);
            m_Params.Add("Order in Layer postaci (lewo)", () => m_Order, v => { m_Order = Mathf.RoundToInt(v); Apply(); }, 1f, -5f, 5f, v => v.ToString("0"));
            m_Params.AddOptions("Sortowanie po osi Y (ogród)", () => m_SortY ? 1 : 0, v => { m_SortY = v == 1; Apply(); }, "wył. (Default)", "wł. (Custom Axis 0,1,0)");
            m_Params.AddOptions("Sprite Sort Point (ogród)", () => m_Pivot ? 1 : 0, v => { m_Pivot = v == 1; Apply(); }, "Center", "Pivot");
            Apply();
        }

        public override void OnSecondaryAction()
        {
            m_Layer = (m_Layer + 1) % Warstwy.Sortowanie.Length;
            Apply();
        }

        void Apply()
        {
            layeredHero.sortingLayerName = Warstwy.Sortowanie[m_Layer];
            layeredHero.sortingOrder = m_Order;
            // sortowanie przezroczystych obiektów w kamerze: Custom Axis – mniejsze y rysowane później (bliżej widza)
            cam.transparencySortMode = m_SortY ? TransparencySortMode.CustomAxis : TransparencySortMode.Default;
            cam.transparencySortAxis = new Vector3(0f, 1f, 0f);
            GraphicsSettings.transparencySortMode = cam.transparencySortMode;
            GraphicsSettings.transparencySortAxis = cam.transparencySortAxis;
            foreach (var r in gardenObjects)
                if (r != null) r.spriteSortPoint = m_Pivot ? SpriteSortPoint.Pivot : SpriteSortPoint.Center;
            if (gardenPlayer != null) gardenPlayer.spriteSortPoint = m_Pivot ? SpriteSortPoint.Pivot : SpriteSortPoint.Center;
        }

        void OnDestroy()
        {
            GraphicsSettings.transparencySortMode = TransparencySortMode.Default;
        }

        void Update()
        {
            m_Params.Update();
            DemoHud.SetStatus("1", m_Params.Describe() +
                "\nKolejność: <b>Sorting Layer</b> (lista w Tags and Layers) → <b>Order in Layer</b> → odległość od kamery / oś sortowania." +
                $"\nPostać (lewo): warstwa <b>{layeredHero.sortingLayerName}</b>, order <b>{layeredHero.sortingOrder}</b>" +
                "\nOgród: wszystkie obiekty w warstwie Obiekty – o kolejności decyduje pozycja Y punktu sortowania." +
                "\n<b>LPM</b> – następna warstwa postaci");
        }
    }
}
