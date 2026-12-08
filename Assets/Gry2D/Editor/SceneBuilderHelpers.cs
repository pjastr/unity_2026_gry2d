using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace Gry2D.EditorTools
{
    /// <summary>Elementy scen 2D: sprite'y, podłoże, postać, monety, przeciwnicy, Tilemapy, tło z paralaksą, UI gry.</summary>
    public static partial class SceneBuilder
    {
        // =====================================================================
        //  PODSTAWOWE
        // =====================================================================

        public static Transform Group(string name, Transform parent = null, Vector3? pos = null)
        {
            var t = new GameObject(name).transform;
            if (parent != null) t.SetParent(parent, false);
            if (pos.HasValue) t.position = pos.Value;
            return t;
        }

        public static void SetLayer(GameObject go, int layer)
        {
            foreach (var t in go.GetComponentsInChildren<Transform>(true))
                t.gameObject.layer = layer;
        }

        /// <summary>Obiekt ze Sprite Renderer (materiał Sprites-Default, warstwa sortowania, kolejność).</summary>
        public static SpriteRenderer SpriteObj(string name, Sprite sprite, Vector2 pos, string sortingLayer = Warstwy.SortObiekty,
            int order = 0, Transform parent = null, float scale = 1f, float z = 0f)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(pos.x, pos.y, z);
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sharedMaterial = AssetFactory.SpriteMaterial;
            sr.sortingLayerName = sortingLayer;
            sr.sortingOrder = order;
            return sr;
        }

        /// <summary>Sprite w trybie Tiled o zadanym rozmiarze (jednostki świata).</summary>
        public static SpriteRenderer TiledSprite(string name, Sprite sprite, Vector2 center, Vector2 size, string sortingLayer, int order, Transform parent)
        {
            var sr = SpriteObj(name, sprite, center, sortingLayer, order, parent);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = size;
            return sr;
        }

        /// <summary>
        /// Podłoże z kafelków narysowanych jako sprite'y Tiled: górny rząd trawy + ziemia pod spodem,
        /// jeden Box Collider 2D (statyczny – bez Rigidbody 2D), warstwa Teren.
        /// </summary>
        public static GameObject Ground(string name, float xMin, float xMax, float yTop, float depth = 3f, Transform parent = null, bool stone = false)
        {
            var root = new GameObject(name);
            if (parent != null) root.transform.SetParent(parent, false);
            float w = xMax - xMin;
            float cx = (xMin + xMax) * 0.5f;
            root.transform.position = new Vector3(cx, yTop - depth * 0.5f, 0f);
            var top = stone ? AssetFactory.Sprite("Teren/Kafelek_kamien") : AssetFactory.Sprite("Teren/Kafelek_trawa");
            TiledSprite("Wierzch", top, new Vector2(cx, yTop - 0.5f), new Vector2(w, 1f), Warstwy.SortTeren, 1, root.transform);
            if (depth > 1f)
                TiledSprite("Spod", stone ? top : AssetFactory.Sprite("Teren/Kafelek_ziemia"), new Vector2(cx, yTop - 1f - (depth - 1f) * 0.5f),
                    new Vector2(w, depth - 1f), Warstwy.SortTeren, 0, root.transform);
            var bc = root.AddComponent<BoxCollider2D>();
            bc.size = new Vector2(w, depth);
            SetLayer(root, Warstwy.Teren);
            return root;
        }

        /// <summary>Kładka jednokierunkowa: kafelki deski + Box Collider 2D (Used By Effector) + Platform Effector 2D.</summary>
        public static GameObject OneWayPlank(string name, float xMin, float xMax, float y, Transform parent = null)
        {
            float w = xMax - xMin;
            var sr = TiledSprite(name, AssetFactory.Sprite("Teren/Kafelek_kladka"), new Vector2((xMin + xMax) * 0.5f, y - 0.5f), new Vector2(w, 1f), Warstwy.SortTeren, 1, parent);
            var bc = sr.gameObject.AddComponent<BoxCollider2D>();
            bc.size = new Vector2(w, 0.25f);
            bc.offset = new Vector2(0f, 0.5f - 0.125f);
            bc.usedByEffector = true;
            var pe = sr.gameObject.AddComponent<PlatformEffector2D>();
            pe.useOneWay = true;
            pe.surfaceArc = 170f;
            SetLayer(sr.gameObject, Warstwy.Teren);
            return sr.gameObject;
        }

        /// <summary>Platforma z kafelków kamienia (1 j wysokości) z Box Collider 2D.</summary>
        public static GameObject StonePlatform(string name, float xMin, float xMax, float yTop, Transform parent = null)
            => Ground(name, xMin, xMax, yTop, 1f, parent, true);

        // =====================================================================
        //  POSTAĆ
        // =====================================================================

        /// <summary>
        /// Postać gracza: Sprite Renderer (warstwa Postacie) + Rigidbody 2D (Dynamic, Freeze Rotation Z, Continuous, Interpolate)
        /// + Capsule Collider 2D (materiał bez tarcia) + PlayerController2D + Animator (kontroler Gracz).
        /// Pivot sprite'a u stóp: pozycja obiektu = punkt styku z podłożem.
        /// </summary>
        public static GameObject Player(Vector2 pos, Transform parent = null, bool animator = true, string name = "Gracz")
        {
            var sr = SpriteObj(name, AssetFactory.PlayerIdle[0], pos, Warstwy.SortPostacie, 0, parent);
            var go = sr.gameObject;
            go.tag = "Player";
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 3f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
            var col = go.AddComponent<CapsuleCollider2D>();
            col.size = new Vector2(0.45f, 1.15f);
            col.offset = new Vector2(0f, 0.6f);
            col.sharedMaterial = AssetFactory.NoFriction;
            var pc = go.AddComponent<PlayerController2D>();
            pc.groundMask = Warstwy.MaskaPodloza;
            if (animator)
            {
                var anim = go.AddComponent<Animator>();
                anim.runtimeAnimatorController = AssetFactory.PlayerController();
            }
            SetLayer(go, Warstwy.Gracz);
            return go;
        }

        /// <summary>Postać do widoku z góry: bez grawitacji, TopDownController2D.</summary>
        public static GameObject TopDownPlayer(Vector2 pos, Transform parent, string name = "Gracz_z_gory", string sortingLayer = Warstwy.SortObiekty)
        {
            var sr = SpriteObj(name, AssetFactory.PlayerIdle[0], pos, sortingLayer, 0, parent, 0.8f);
            var go = sr.gameObject;
            go.tag = "Player";
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            var col = go.AddComponent<CapsuleCollider2D>();
            col.direction = CapsuleDirection2D.Horizontal;
            col.size = new Vector2(0.55f, 0.3f);
            col.offset = new Vector2(0f, 0.15f);   // tylko stopy – postać może wejść „za” obiekt
            go.AddComponent<TopDownController2D>();
            var anim = go.AddComponent<Animator>();
            anim.runtimeAnimatorController = AssetFactory.PlayerController();
            SetLayer(go, Warstwy.Gracz);
            return go;
        }

        public static PlayerHealth2D AddHealth(GameObject player, float killY = -8f)
        {
            var hp = player.AddComponent<PlayerHealth2D>();
            hp.killY = killY;
            return hp;
        }

        // =====================================================================
        //  ELEMENTY GRY
        // =====================================================================

        static int s_CoinCount;

        public static GameObject Coin(Vector2 pos, Transform parent)
        {
            s_CoinCount++;
            var sr = SpriteObj("Moneta_" + s_CoinCount, AssetFactory.Coin[0], pos, Warstwy.SortObiekty, 0, parent, 0.6f);
            var c = sr.gameObject.AddComponent<CircleCollider2D>();
            c.isTrigger = true;
            c.radius = 0.42f;
            var anim = sr.gameObject.AddComponent<SpriteFrameAnimator>();
            anim.frames = AssetFactory.Coin;
            anim.fps = 8f;
            sr.gameObject.AddComponent<Coin2D>();
            SetLayer(sr.gameObject, Warstwy.Znajdzki);
            return sr.gameObject;
        }

        public static void CoinRow(Vector2 start, int count, float dx, Transform parent, float arc = 0f)
        {
            for (int i = 0; i < count; i++)
            {
                float t = count > 1 ? (float)i / (count - 1) : 0f;
                Coin(start + new Vector2(i * dx, arc * 4f * t * (1f - t)), parent);
            }
        }

        static int s_EnemyCount;

        public static GameObject Enemy(Vector2 pos, Transform parent, float speed = 1.6f, bool rays = false)
        {
            s_EnemyCount++;
            var sr = SpriteObj("Przeciwnik_" + s_EnemyCount, AssetFactory.Slime[0], pos, Warstwy.SortPostacie, -1, parent, 0.75f);
            var go = sr.gameObject;
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 3f;
            rb.freezeRotation = true;
            var col = go.AddComponent<CapsuleCollider2D>();
            col.direction = CapsuleDirection2D.Horizontal;
            col.size = new Vector2(1.3f, 0.95f);
            col.offset = new Vector2(0f, 0.5f);
            col.sharedMaterial = AssetFactory.NoFriction;
            var e = go.AddComponent<PatrolEnemy2D>();
            e.speed = speed;
            e.groundMask = (1 << Warstwy.Teren) | 1;
            e.showRays = rays;
            var anim = go.AddComponent<SpriteFrameAnimator>();
            anim.frames = AssetFactory.Slime;
            anim.fps = 4f;
            SetLayer(go, Warstwy.Przeciwnicy);
            return go;
        }

        public static GameObject Spikes(Vector2 basePos, float width, Transform parent, string name = "Kolce")
        {
            var sr = SpriteObj(name, AssetFactory.Sprite("Obiekty/Kolce"), basePos, Warstwy.SortObiekty, 0, parent);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(width, 1f);
            var bc = sr.gameObject.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            bc.size = new Vector2(width - 0.15f, 0.42f);
            bc.offset = new Vector2(0f, 0.21f);
            sr.gameObject.AddComponent<Hazard2D>();
            return sr.gameObject;
        }

        public static GameObject JumpPad(Vector2 basePos, Transform parent, float speed = 17f)
        {
            var idle = AssetFactory.Sprite("Obiekty/Sprezyna_0");
            var sr = SpriteObj("Trampolina", idle, basePos, Warstwy.SortObiekty, 0, parent);
            var bc = sr.gameObject.AddComponent<BoxCollider2D>();
            bc.size = new Vector2(0.9f, 0.55f);
            bc.offset = new Vector2(0f, 0.275f);
            var jp = sr.gameObject.AddComponent<JumpPad2D>();
            jp.launchSpeed = speed;
            jp.idleSprite = idle;
            jp.pressedSprite = AssetFactory.Sprite("Obiekty/Sprezyna_1");
            SetLayer(sr.gameObject, Warstwy.Teren);
            return sr.gameObject;
        }

        static int s_CheckpointCount;

        public static GameObject Checkpoint(Vector2 basePos, Transform parent)
        {
            s_CheckpointCount++;
            var off = AssetFactory.Sprite("Obiekty/Checkpoint_wyl");
            var sr = SpriteObj("Checkpoint_" + s_CheckpointCount, off, basePos, Warstwy.SortObiekty, -1, parent);
            var bc = sr.gameObject.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            bc.size = new Vector2(0.8f, 2f);
            bc.offset = new Vector2(0f, 1f);
            var cp = sr.gameObject.AddComponent<Checkpoint2D>();
            cp.offSprite = off;
            cp.onSprite = AssetFactory.Sprite("Obiekty/Checkpoint_wl");
            return sr.gameObject;
        }

        public static GameObject Goal(Vector2 basePos, Transform parent)
        {
            var sr = SpriteObj("Meta", AssetFactory.Flag[0], basePos, Warstwy.SortObiekty, 0, parent, 1.3f);
            var bc = sr.gameObject.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            bc.size = new Vector2(0.9f, 2f);
            bc.offset = new Vector2(0f, 1f);
            var anim = sr.gameObject.AddComponent<SpriteFrameAnimator>();
            anim.frames = AssetFactory.Flag;
            anim.fps = 3f;
            sr.gameObject.AddComponent<GoalFlag2D>();
            return sr.gameObject;
        }

        public static GameObject MovingPlatform(Vector2 center, float width, Vector2 offsetB, float period, Transform parent)
        {
            var sr = TiledSprite("Platforma_ruchoma", AssetFactory.Sprite("Teren/Kafelek_kamien"), center, new Vector2(width, 0.5f), Warstwy.SortTeren, 2, parent);
            var rb = sr.gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            var bc = sr.gameObject.AddComponent<BoxCollider2D>();
            bc.size = new Vector2(width, 0.5f);
            var mp = sr.gameObject.AddComponent<MovingPlatform2D>();
            mp.offsetB = offsetB;
            mp.period = period;
            SetLayer(sr.gameObject, Warstwy.Teren);
            return sr.gameObject;
        }

        public static GameObject Crate(Vector2 pos, Transform parent, string name = "Skrzynia")
        {
            var sr = SpriteObj(name, AssetFactory.Sprite("Obiekty/Skrzynia"), pos, Warstwy.SortObiekty, 0, parent);
            sr.gameObject.AddComponent<Rigidbody2D>().mass = 2f;
            var bc = sr.gameObject.AddComponent<BoxCollider2D>();
            bc.size = new Vector2(0.94f, 0.94f);
            bc.sharedMaterial = AssetFactory.Normal;
            return sr.gameObject;
        }

        // =====================================================================
        //  ETYKIETY, LINIE, KAMERA
        // =====================================================================

        public static WorldLabel Label(GameObject go, string header, float offsetY = 1f, int fontSize = 16)
        {
            var l = go.AddComponent<WorldLabel>();
            l.header = header;
            l.worldOffset = new Vector3(0, offsetY, 0);
            l.fontSize = fontSize;
            return l;
        }

        public static GameObject SectionLabel(string text, Vector2 pos, Transform parent = null, int fontSize = 20)
        {
            var go = new GameObject("Napis_" + text.Split('\n')[0]);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var l = Label(go, text, 0f, fontSize);
            l.color = ColTitle;
            return go;
        }

        public static LineRenderer Line(string name, Vector3[] points, Color color, float width, bool loop = false, Transform parent = null)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.loop = loop;
            lr.positionCount = points.Length;
            lr.SetPositions(points);
            lr.widthMultiplier = width;
            lr.sharedMaterial = AssetFactory.SpriteMaterial;
            lr.startColor = lr.endColor = color;
            lr.sortingLayerName = Warstwy.SortPierwszyPlan;
            lr.sortingOrder = 50;
            lr.numCapVertices = 2;
            return lr;
        }

        public static CameraFollow2D Follow(Transform target, Rect bounds, bool useBounds = true)
        {
            var f = s_Camera.gameObject.AddComponent<CameraFollow2D>();
            f.target = target;
            f.bounds = bounds;
            f.useBounds = useBounds;
            Vector3 p = target.position + (Vector3)f.offset;
            s_Camera.transform.position = new Vector3(p.x, p.y, -10f);
            return f;
        }

        public static ColliderOutline2D Outline(bool show = true)
        {
            var o = Manager<ColliderOutline2D>();
            o.show = show;
            return o;
        }

        // =====================================================================
        //  TŁO Z PARALAKSĄ
        // =====================================================================

        public static List<Parallax2D> ParallaxBackground(Transform parent, float x0, float groundY, bool clouds = true)
        {
            var list = new List<Parallax2D>();
            var root = Group("Tlo", parent);
            // niebo – przyklejone do kamery (factor 1)
            var sky = SpriteObj("Niebo", AssetFactory.Sprite("Tlo/Niebo"), new Vector2(x0, groundY - 4f), Warstwy.SortTlo, -100, root);
            sky.transform.localScale = new Vector3(120f, 1.6f, 1f);
            var ps = sky.gameObject.AddComponent<Parallax2D>();
            ps.factorX = 1f; ps.factorY = 1f;
            list.Add(ps);
            if (clouds) list.Add(Layer(root, "Chmury", "Tlo/Chmury", x0, groundY + 4.5f, -50, 0.9f, 0.8f));
            list.Add(Layer(root, "Gory", "Tlo/Gory", x0, groundY - 1.2f, -40, 0.7f, 0.5f));
            list.Add(Layer(root, "Wzgorza", "Tlo/Wzgorza", x0, groundY - 1.6f, -30, 0.45f, 0.3f));
            return list;
        }

        static Parallax2D Layer(Transform root, string name, string sprite, float x0, float y, int order, float fx, float fy)
        {
            var layer = Group(name, root, new Vector3(x0, y, 0f));
            var s = AssetFactory.Sprite(sprite);
            float w = s.bounds.size.x;
            for (int i = -1; i <= 1; i++)
                SpriteObj(name + "_" + (i + 1), s, new Vector2(x0 + i * w, y), Warstwy.SortTlo, order, layer);
            var p = layer.gameObject.AddComponent<Parallax2D>();
            p.factorX = fx;
            p.factorY = fy;
            p.repeatWidth = w;
            return p;
        }

        // =====================================================================
        //  TILEMAP
        // =====================================================================

        public static Grid MakeGrid(Transform parent = null)
        {
            var go = new GameObject("Grid");
            if (parent != null) go.transform.SetParent(parent, false);
            var g = go.AddComponent<Grid>();
            g.cellSize = new Vector3(1f, 1f, 0f);
            return g;
        }

        public static Tilemap MakeTilemap(Grid grid, string name, string sortingLayer, int order, bool collider, PhysicsMaterial2D material = null,
            bool composite = true, bool oneWay = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(grid.transform, false);
            var tm = go.AddComponent<Tilemap>();
            var tr = go.AddComponent<TilemapRenderer>();
            tr.sharedMaterial = AssetFactory.SpriteMaterial;
            tr.sortingLayerName = sortingLayer;
            tr.sortingOrder = order;
            if (collider)
            {
                var tc = go.AddComponent<TilemapCollider2D>();
                if (composite)
                {
                    var rb = go.AddComponent<Rigidbody2D>();
                    rb.bodyType = RigidbodyType2D.Static;
                    var cc = go.AddComponent<CompositeCollider2D>();
                    cc.geometryType = CompositeCollider2D.GeometryType.Outlines;   // obrys (krawędzie) – typowe dla terenu z kafelków
                    tc.compositeOperation = Collider2D.CompositeOperation.Merge;
                    if (material != null) cc.sharedMaterial = material;
                    if (oneWay) cc.usedByEffector = true;
                }
                else if (material != null) tc.sharedMaterial = material;
                if (oneWay)
                {
                    if (!composite) tc.usedByEffector = true;
                    var pe = go.AddComponent<PlatformEffector2D>();
                    pe.useOneWay = true;
                    pe.surfaceArc = 170f;
                }
                SetLayer(go, Warstwy.Teren);
            }
            return tm;
        }

        /// <summary>
        /// Wypełnia Tilemapy według mapy znaków. Wiersz 0 to góra mapy; komórka (0,0) = lewy dolny róg mapy + origin.
        /// Znaki: # trawa (lub ziemia, gdy nad nią jest kafelek), = kamień, - kładka, ~ lód, inne – puste.
        /// </summary>
        public static void FillAscii(string[] rows, Vector2Int origin, Tilemap terrain, Tilemap planks, Tilemap ice)
        {
            int h = rows.Length;
            for (int r = 0; r < h; r++)
            {
                string row = rows[r];
                for (int c = 0; c < row.Length; c++)
                {
                    char ch = row[c];
                    var cell = new Vector3Int(origin.x + c, origin.y + (h - 1 - r), 0);
                    bool solidAbove = r > 0 && c < rows[r - 1].Length && (rows[r - 1][c] == '#' || rows[r - 1][c] == '=');
                    switch (ch)
                    {
                        case '#': terrain.SetTile(cell, solidAbove ? AssetFactory.TileDirt : AssetFactory.TileGrass); break;
                        case '=': terrain.SetTile(cell, AssetFactory.TileStone); break;
                        case '-': if (planks != null) planks.SetTile(cell, AssetFactory.TilePlank); break;
                        case '~': if (ice != null) ice.SetTile(cell, AssetFactory.TileIce); break;
                    }
                }
            }
        }

        /// <summary>
        /// Po wypełnieniu Tilemap w edytorze: przetwórz kafelki w Tilemap Collider 2D i wygeneruj obrys
        /// Composite Collider 2D, żeby scena zapisała się z gotową geometrią kolizji.
        /// </summary>
        public static void BakeTilemapColliders(params Tilemap[] maps)
        {
            foreach (var tm in maps)
            {
                if (tm == null) continue;
                tm.RefreshAllTiles();
                var tc = tm.GetComponent<TilemapCollider2D>();
                if (tc != null) tc.ProcessTilemapChanges();
                var cc = tm.GetComponent<CompositeCollider2D>();
                if (cc != null) cc.GenerateGeometry();
            }
        }

        /// <summary>Pozycja świata środka dolnej krawędzi komórki mapy znaków (do ustawiania obiektów).</summary>
        public static Vector2 CellBase(string[] rows, Vector2Int origin, int col, int row)
            => new Vector2(origin.x + col + 0.5f, origin.y + (rows.Length - 1 - row));

        // =====================================================================
        //  UI GRY (monety, życia, czas, koniec gry)
        // =====================================================================

        public static GameSession2D GameUI(bool timer = true)
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var canvasGo = new GameObject("UI_Gra", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            var top = NewRect("Wynik", canvasGo.transform);
            top.anchorMin = top.anchorMax = new Vector2(0.5f, 1f);
            top.pivot = new Vector2(0.5f, 1f);
            top.anchoredPosition = new Vector2(0, -12);
            top.sizeDelta = new Vector2(760, 46);
            top.gameObject.AddComponent<Image>().color = new Color(0.04f, 0.06f, 0.09f, 0.7f);
            var hudText = NewText("Tekst", top, font, 24, FontStyle.Normal, Color.white, TextAnchor.MiddleCenter);
            var tr = (RectTransform)hudText.transform;
            tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.sizeDelta = Vector2.zero;

            var end = NewRect("Koniec_gry", canvasGo.transform);
            end.anchorMin = end.anchorMax = new Vector2(0.5f, 0.5f);
            end.sizeDelta = new Vector2(900, 260);
            end.gameObject.AddComponent<Image>().color = new Color(0.04f, 0.06f, 0.09f, 0.88f);
            var endText = NewText("Tekst", end, font, 34, FontStyle.Normal, ColTitle, TextAnchor.MiddleCenter);
            var er = (RectTransform)endText.transform;
            er.anchorMin = Vector2.zero; er.anchorMax = Vector2.one; er.sizeDelta = new Vector2(-40, -20);

            var gs = new GameObject("GameSession").AddComponent<GameSession2D>();
            gs.hudText = hudText;
            gs.endPanel = end.gameObject;
            gs.endText = endText;
            gs.showTimer = timer;
            end.gameObject.SetActive(false);
            return gs;
        }

        public static void ResetCounters()
        {
            s_CoinCount = 0;
            s_EnemyCount = 0;
            s_CheckpointCount = 0;
        }
    }
}
