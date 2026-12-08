using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Scena 02: komponent Sprite Renderer – Sprite, Color, Flip, Draw Mode (Simple / Sliced / Tiled).
    /// Trzy panele z tym samym obrazkiem zmieniają rozmiar: Simple – skalowanie (rogi się rozciągają),
    /// Sliced – 9-slice (rogi zostają, środek się rozciąga), Tiled – powtarzanie wzoru.
    /// </summary>
    public class SpriteRendererDemo : DemoActionBase
    {
        public SpriteRenderer hero;
        public Sprite[] heroSprites;
        public SpriteRenderer simplePanel;
        public SpriteRenderer slicedPanel;
        public SpriteRenderer tiledPanel;
        public SpriteRenderer tiledBricks;

        static readonly string[] k_Colors = { "biały (bez zmian)", "czerwony", "zielony", "niebieski", "półprzezroczysty (alfa 0,4)" };
        static readonly Color[] k_ColorValues = { Color.white, new Color(1f, 0.45f, 0.45f), new Color(0.45f, 1f, 0.5f), new Color(0.45f, 0.6f, 1f), new Color(1f, 1f, 1f, 0.4f) };
        int m_Sprite, m_Color;
        float m_W = 2f, m_H = 2f;
        ParamPanel m_Params;
        Vector2 m_SimpleBase;

        void Start()
        {
            m_SimpleBase = simplePanel.sprite.bounds.size;
            m_Params = new ParamPanel();
            m_Params.AddOptions("Flip X", () => hero.flipX ? 1 : 0, v => hero.flipX = v == 1, "nie", "tak");
            m_Params.AddOptions("Flip Y", () => hero.flipY ? 1 : 0, v => hero.flipY = v == 1, "nie", "tak");
            m_Params.AddOptions("Color", () => m_Color, v => { m_Color = v; hero.color = k_ColorValues[v]; }, k_Colors);
            m_Params.AddOptions("Sprite", () => m_Sprite, v => { m_Sprite = v; hero.sprite = heroSprites[v]; }, Names());
            m_Params.Add("Szerokość paneli", () => m_W, v => { m_W = v; Apply(); }, 0.25f, 1f, 6f, v => v.ToString("0.00") + " j");
            m_Params.Add("Wysokość paneli", () => m_H, v => { m_H = v; Apply(); }, 0.25f, 1f, 4f, v => v.ToString("0.00") + " j");
            Apply();
        }

        string[] Names()
        {
            var n = new string[heroSprites.Length];
            for (int i = 0; i < n.Length; i++) n[i] = heroSprites[i].name;
            return n;
        }

        public override void OnMainAction()
        {
            m_Sprite = (m_Sprite + 1) % heroSprites.Length;
            hero.sprite = heroSprites[m_Sprite];
        }

        void Apply()
        {
            simplePanel.transform.localScale = new Vector3(m_W / m_SimpleBase.x, m_H / m_SimpleBase.y, 1f);
            slicedPanel.size = new Vector2(m_W, m_H);
            tiledPanel.size = new Vector2(m_W, m_H);
            if (tiledBricks != null) tiledBricks.size = new Vector2(m_W, m_H);
        }

        void Update()
        {
            m_Params.Update();
            var s = hero.sprite;
            DemoHud.SetStatus("1", m_Params.Describe() +
                $"\n<b>Sprite</b> {s.name}: {s.rect.width:0}×{s.rect.height:0} px, Pixels Per Unit = {s.pixelsPerUnit:0}" +
                $"\n→ rozmiar w świecie {s.bounds.size.x:0.00}×{s.bounds.size.y:0.00} j, pivot ({s.pivot.x / s.rect.width:0.00}, {s.pivot.y / s.rect.height:0.00})" +
                $"\n<b>Sliced</b> – ramka (Border) {slicedPanel.sprite.border.x:0} px nie jest rozciągana" +
                $"\n<b>Tiled</b> – wzór powtarzany (Tile Mode: Continuous)");
        }
    }
}
