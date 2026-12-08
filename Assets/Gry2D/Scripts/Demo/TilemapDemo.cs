using UnityEngine;
using UnityEngine.Tilemaps;

namespace Gry2D
{
    /// <summary>
    /// Scena 12: Tilemap – poziom z kafelków.
    ///  • Grid (siatka) → Tilemap (kafelki) + Tilemap Renderer (rysowanie) + Tilemap Collider 2D (kształty kolizji),
    ///  • Composite Collider 2D łączy kwadraty kafelków w jeden obrys (mniej kształtów, brak „zaczepiania” na łączeniach),
    ///  • kładki: osobna Tilemapa z Platform Effector 2D – kolizja jednokierunkowa (od dołu można przeskoczyć),
    ///  • lód: osobna Tilemapa z materiałem o małym tarciu.
    /// LPM – postaw kafelek pod kursorem (Tilemap.SetTile), PPM – usuń.
    /// </summary>
    public class TilemapDemo : DemoActionBase
    {
        public Camera cam;
        public Grid grid;
        public Tilemap terrain;
        public Tilemap planks;
        public Tilemap ice;
        public TileBase[] terrainTiles;   // trawa, ziemia, kamień
        public TileBase plankTile;
        public TileBase iceTile;
        public TilemapCollider2D terrainCollider;
        public CompositeCollider2D terrainComposite;
        public ColliderOutline2D outline;
        public Transform cursor;

        static readonly string[] k_Brushes = { "Trawa", "Ziemia", "Kamień", "Kładka (jednokierunkowa)", "Lód" };
        int m_Brush;
        bool m_Composite = true;
        ParamPanel m_Params;
        Vector3Int m_Cell;

        void Start()
        {
            m_Params = new ParamPanel { requireShift = true };
            m_Params.AddOptions("Pędzel (LPM)", () => m_Brush, v => m_Brush = v, k_Brushes);
            m_Params.AddOptions("Kolizje terenu", () => m_Composite ? 1 : 0, v => { m_Composite = v == 1; ApplyComposite(); },
                "osobne kafelki (Composite Operation = None)", "Composite Collider 2D (Merge)");
            m_Params.AddOptions("Obrysy colliderów", () => outline.show ? 1 : 0, v => outline.show = v == 1, "ukryte", "widoczne");
            ApplyComposite();
        }

        void ApplyComposite()
        {
            terrainCollider.compositeOperation = m_Composite ? Collider2D.CompositeOperation.Merge : Collider2D.CompositeOperation.None;
            terrainComposite.enabled = m_Composite;
            outline.Rebuild();
        }

        Vector3 MouseWorld()
        {
            Vector3 sp = DemoInput.PointerPosition;
            sp.z = -cam.transform.position.z;
            return cam.ScreenToWorldPoint(sp);
        }

        public override void OnSecondaryAction()
        {
            Tilemap target = m_Brush <= 2 ? terrain : m_Brush == 3 ? planks : ice;
            TileBase tile = m_Brush <= 2 ? terrainTiles[m_Brush] : m_Brush == 3 ? plankTile : iceTile;
            ClearCell(m_Cell);
            target.SetTile(m_Cell, tile);
            DemoHud.Log($"SetTile({m_Cell.x}, {m_Cell.y}) ← {tile.name}");
        }

        public override void OnTertiaryAction()
        {
            ClearCell(m_Cell);
            DemoHud.Log($"SetTile({m_Cell.x}, {m_Cell.y}) ← null (usunięty)");
        }

        void ClearCell(Vector3Int c)
        {
            terrain.SetTile(c, null);
            planks.SetTile(c, null);
            ice.SetTile(c, null);
        }

        void Update()
        {
            m_Params.Update();
            m_Cell = grid.WorldToCell(MouseWorld());
            if (cursor != null) cursor.position = grid.GetCellCenterWorld(m_Cell);
            TileBase under = terrain.GetTile(m_Cell) ?? planks.GetTile(m_Cell) ?? ice.GetTile(m_Cell);
            DemoHud.SetStatus("1", m_Params.Describe() +
                $"\nKursor: komórka ({m_Cell.x}, {m_Cell.y}) – {(under != null ? under.name : "pusta")}   (Grid.WorldToCell)" +
                $"\nKafelki: teren {terrain.GetUsedTilesCount()} rodzaje, granice {terrain.cellBounds.size.x}×{terrain.cellBounds.size.y}" +
                $"\nKształty kolizji w scenie: <b>{outline.ShapeCount}</b> {(m_Composite ? "(teren – połączony obrys)" : "(każdy kafelek osobno)")}" +
                "\nKładki: <b>strzałka w dół + Spacja</b> – zeskok przez kładkę" +
                "\n<b>LPM</b> – postaw kafelek   <b>PPM</b> – usuń kafelek");
        }
    }
}
