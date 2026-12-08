using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Scena 04: kamera ortograficzna i Pixels Per Unit (PPU).
    ///  • Orthographic Size = połowa wysokości widoku w jednostkach świata,
    ///  • PPU – ile pikseli tekstury przypada na 1 jednostkę (1 j = 1 m w fizyce),
    ///  • piksele ekranu na 1 jednostkę = wysokość_ekranu / (2 · Size),
    ///  • grafika pikselowa jest ostra i równa, gdy piksele_ekranu_na_jednostkę / PPU jest liczbą całkowitą
    ///    i tekstura ma Filter Mode = Point (bez wygładzania).
    /// </summary>
    public class CameraPpuDemo : DemoActionBase
    {
        public Camera cam;
        public SpriteRenderer pixelMan;
        public SpriteRenderer[] pixelCopies;
        public SpriteRenderer stickman;

        static readonly int[] k_Ppu = { 4, 8, 16, 32 };
        ParamPanel m_Params;
        int m_PpuIndex = 2;
        FilterMode m_Filter = FilterMode.Point;
        FilterMode m_OrigPixelFilter, m_OrigStickFilter;
        Texture2D m_PixelTex;

        void Start()
        {
            m_PixelTex = pixelMan.sprite.texture;
            m_OrigPixelFilter = m_PixelTex.filterMode;
            m_OrigStickFilter = stickman.sprite.texture.filterMode;
            m_Params = new ParamPanel();
            m_Params.Add("Orthographic Size", () => cam.orthographicSize, v => cam.orthographicSize = v, 0.25f, 1f, 12f, v => v.ToString("0.00"));
            m_Params.AddOptions("Pixels Per Unit (ludek 16 px)", () => m_PpuIndex, v => { m_PpuIndex = v; ApplyPpu(); }, "4", "8", "16", "32");
            m_Params.AddOptions("Filter Mode tekstur", () => m_Filter == FilterMode.Point ? 0 : 1, v => { m_Filter = v == 0 ? FilterMode.Point : FilterMode.Bilinear; ApplyFilter(); }, "Point (bez filtru)", "Bilinear (wygładzanie)");
            ApplyPpu();
            ApplyFilter();
        }

        /// <summary>Spacja – Size dobrany tak, by jeden piksel tekstury był całkowitą liczbą pikseli ekranu.</summary>
        public override void OnMainAction()
        {
            int ppu = k_Ppu[m_PpuIndex];
            float target = cam.orthographicSize;
            // skala całkowita k: piksele_ekranu_na_jednostkę = k · PPU  →  Size = H / (2 · k · PPU)
            int k = Mathf.Max(1, Mathf.RoundToInt(Screen.height / (2f * target * ppu)));
            cam.orthographicSize = Screen.height / (2f * k * ppu);
            DemoHud.Log($"Pixel perfect: Size = {Screen.height} / (2 · {k} · {ppu}) = {cam.orthographicSize:0.000}");
        }

        void ApplyPpu()
        {
            int ppu = k_Ppu[m_PpuIndex];
            // ten sam obrazek, inny PPU → inny rozmiar w świecie (sprite tworzony w kodzie: Sprite.Create)
            var s = Sprite.Create(m_PixelTex, new Rect(0, 0, m_PixelTex.width, m_PixelTex.height), new Vector2(0.5f, 0f), ppu);
            s.name = "Ludek_16px (PPU " + ppu + ")";
            pixelMan.sprite = s;
        }

        void ApplyFilter()
        {
            m_PixelTex.filterMode = m_Filter;
            stickman.sprite.texture.filterMode = m_Filter;
        }

        void OnDestroy()
        {
            if (m_PixelTex != null) m_PixelTex.filterMode = m_OrigPixelFilter;
            if (stickman != null && stickman.sprite != null) stickman.sprite.texture.filterMode = m_OrigStickFilter;
        }

        void Update()
        {
            m_Params.Update();
            int ppu = k_Ppu[m_PpuIndex];
            float pxPerUnit = Screen.height / (2f * cam.orthographicSize);
            float pxPerTexel = pxPerUnit / ppu;
            bool integer = Mathf.Abs(pxPerTexel - Mathf.Round(pxPerTexel)) < 0.02f && pxPerTexel >= 0.98f;
            DemoHud.SetStatus("1", m_Params.Describe() +
                $"\nEkran: {Screen.width}×{Screen.height} px, aspect {cam.aspect:0.000}" +
                $"\nWidok: {2f * cam.orthographicSize * cam.aspect:0.0} × {2f * cam.orthographicSize:0.0} j (Size = połowa wysokości)" +
                $"\nPiksele ekranu na 1 j: {Screen.height} / (2·{cam.orthographicSize:0.00}) = <b>{pxPerUnit:0.0}</b>" +
                $"\nPiksele ekranu na 1 piksel tekstury: {pxPerUnit:0.0} / {ppu} = <b>{pxPerTexel:0.00}</b> " +
                (integer ? "<color=#7CFC7C>– całkowita, piksele równe</color>" : "<color=#ffb060>– ułamkowa, piksele nierówne</color>") +
                $"\nLudek 16 px przy PPU {ppu}: {16f / ppu:0.00} j wysokości" +
                "\n<b>Spacja</b> – dobierz Size „pixel perfect” dla bieżącego PPU");
        }
    }
}
