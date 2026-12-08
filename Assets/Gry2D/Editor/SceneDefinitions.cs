using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Gry2D.EditorTools
{
    /// <summary>
    /// Budowa 15 scen kursu. Kolejność i nazwy plików – z Lessons.All.
    /// Widok kamery: Size 6 → 21,3 × 12 j (16:9). Panel opisu zajmuje lewy górny róg, panel stanu – prawy górny,
    /// dlatego najważniejsze obiekty stoją w dolnej części i na środku ekranu.
    /// </summary>
    public static partial class SceneBuilder
    {
        static SceneDef[] s_Scenes;

        public static SceneDef[] Scenes
        {
            get
            {
                if (s_Scenes != null) return s_Scenes;
                var builds = new System.Action[]
                {
                    S01_Views, S02_SpriteRenderer, S03_Sorting, S04_CameraPpu, S05_FrameAnimation,
                    S06_Rigidbody, S07_Colliders, S08_Triggers, S09_Movement, S10_JumpFeel,
                    S11_Animator, S12_Tilemap, S13_CameraParallax, S14_Enemies, S15_MiniGame,
                };
                s_Scenes = new SceneDef[Lessons.All.Length];
                for (int i = 0; i < s_Scenes.Length; i++)
                    s_Scenes[i] = new SceneDef(Lessons.All[i].scene, builds[i]);
                return s_Scenes;
            }
        }

        static void Walls(float xMin, float xMax, float yMin, float yMax, Transform parent, bool top = false)
        {
            var root = Group("Granice", parent);
            float h = yMax - yMin, w = xMax - xMin;
            WallBox(root, "Lewa", new Vector2(xMin - 0.5f, (yMin + yMax) * 0.5f), new Vector2(1f, h));
            WallBox(root, "Prawa", new Vector2(xMax + 0.5f, (yMin + yMax) * 0.5f), new Vector2(1f, h));
            if (top)
            {
                WallBox(root, "Gora", new Vector2((xMin + xMax) * 0.5f, yMax + 0.5f), new Vector2(w, 1f));
                WallBox(root, "Dol", new Vector2((xMin + xMax) * 0.5f, yMin - 0.5f), new Vector2(w, 1f));
            }
        }

        static void WallBox(Transform root, string n, Vector2 c, Vector2 size)
        {
            var go = new GameObject(n);
            go.transform.SetParent(root, false);
            go.transform.position = c;
            go.AddComponent<BoxCollider2D>().size = size;
            go.layer = Warstwy.Teren;
        }

        static GameObject StaticProp(string name, string sprite, Vector2 pos, Transform parent, float scale, Vector2 colSize, string layer = Warstwy.SortObiekty)
        {
            var sr = SpriteObj(name, AssetFactory.Sprite(sprite), pos, layer, 0, parent, scale);
            sr.spriteSortPoint = SpriteSortPoint.Pivot;
            var bc = sr.gameObject.AddComponent<BoxCollider2D>();
            bc.size = colSize;
            bc.offset = new Vector2(0f, colSize.y * 0.5f);
            sr.gameObject.layer = Warstwy.Teren;
            return sr.gameObject;
        }

        // =====================================================================
        // 01 – widoki 2D z boku, 2D z góry, 2,5D
        // =====================================================================
        static void S01_Views()
        {
            var cam = Begin(0);
            cam.farClipPlane = 200f;

            // --- świat z boku ---
            var side = Group("Swiat_z_boku");
            Ground("Podloze", -14f, 42f, -4f, 3f, side);
            StonePlatform("Platforma_1", 3f, 7f, -1f, side);
            StonePlatform("Platforma_2", 10f, 13f, 1f, side);
            StonePlatform("Platforma_3", 17f, 22f, -1.5f, side);
            Crate(new Vector2(-1.5f, -3.5f), side);
            Crate(new Vector2(25f, -3.5f), side);
            CoinRow(new Vector2(3.8f, 0f), 4, 0.8f, side);
            CoinRow(new Vector2(10.6f, 2f), 3, 0.9f, side);
            var player = Player(new Vector2(-7f, -4f), side);

            // tło – warstwy na różnych głębokościach Z (w 2,5D kamera perspektywiczna daje paralaksę)
            var bg = Group("Tlo", side);
            BackLayer(bg, "Chmury", "Tlo/Chmury", 3f, 24f, -50, 1.6f);
            BackLayer(bg, "Gory", "Tlo/Gory", -5.5f, 14f, -40, 1.4f);
            BackLayer(bg, "Wzgorza", "Tlo/Wzgorza", -6f, 6f, -30, 1.1f);
            var sky = SpriteObj("Niebo", AssetFactory.Sprite("Tlo/Niebo"), Vector2.zero, Warstwy.SortTlo, -100, cam.transform);
            sky.transform.localPosition = new Vector3(0f, -16f, 60f);
            sky.transform.localScale = new Vector3(300f, 2.2f, 1f);

            // --- świat z góry (y ≈ 100) ---
            var top = Group("Swiat_z_gory");
            var meadow = TiledSprite("Laka", AssetFactory.Sprite("Z_gory/Kafelek_laka"), new Vector2(0f, 100f), new Vector2(24f, 14f), Warstwy.SortTlo, 0, top);
            meadow.gameObject.name = "Laka";
            Walls(-12f, 12f, 93f, 107f, top, true);
            var props = new List<SpriteRenderer>();
            Vector2[] trees = { new Vector2(-6f, 101f), new Vector2(-2f, 97.5f), new Vector2(4f, 102f), new Vector2(7.5f, 96.5f), new Vector2(-8.5f, 96f) };
            for (int i = 0; i < trees.Length; i++)
                props.Add(StaticProp("Drzewo_" + (i + 1), "Z_gory/Drzewo", trees[i], top, 0.9f, new Vector2(0.5f, 0.35f)).GetComponent<SpriteRenderer>());
            StaticProp("Kamien_1", "Z_gory/Kamien", new Vector2(1f, 99f), top, 0.8f, new Vector2(1.3f, 0.5f));
            StaticProp("Krzak_1", "Z_gory/Krzak", new Vector2(-4f, 103.5f), top, 0.8f, new Vector2(1.2f, 0.4f));
            CoinRow(new Vector2(-1f, 104f), 4, 1f, top);
            var topPlayer = TopDownPlayer(new Vector2(0f, 100f), top);

            var follow = Follow(player.transform, new Rect(-14f, -7f, 56f, 22f));
            var demo = Manager<ViewModesDemo>();
            demo.sideWorld = side.gameObject;
            demo.topWorld = top.gameObject;
            demo.sidePlayer = player.GetComponent<PlayerController2D>();
            demo.topPlayer = topPlayer.GetComponent<TopDownController2D>();
            demo.cam = cam;
            cam.transparencySortMode = TransparencySortMode.CustomAxis;
            cam.transparencySortAxis = new Vector3(0f, 1f, 0f);
            follow.smoothTime = 0.12f;
        }

        static void BackLayer(Transform bg, string n, string sprite, float y, float z, int order, float scale)
        {
            var s = AssetFactory.Sprite(sprite);
            float w = s.bounds.size.x * scale;
            for (int i = -1; i <= 3; i++)
                SpriteObj(n + "_" + (i + 1), s, new Vector2(i * w, y), Warstwy.SortTlo, order, bg, scale, z);
        }

        // =====================================================================
        // 02 – Sprite Renderer
        // =====================================================================
        static void S02_SpriteRenderer()
        {
            Begin(1);
            Ground("Podloze", -12f, 12f, -5f, 2f);
            var heroSprites = new List<Sprite>();
            heroSprites.AddRange(AssetFactory.PlayerIdle);
            heroSprites.AddRange(AssetFactory.PlayerWalk);
            heroSprites.Add(AssetFactory.PlayerJump);
            heroSprites.Add(AssetFactory.PlayerFall);
            var hero = SpriteObj("Postac", heroSprites[0], new Vector2(-7.5f, -5f), Warstwy.SortPostacie, 0, null, 2f);
            Label(hero.gameObject, "Sprite Renderer\nSprite, Color, Flip", 3.4f);

            var panel = AssetFactory.Sprite("Ksztalty/Panel_9slice");
            var simple = SpriteObj("Panel_Simple", panel, new Vector2(-3f, -3f), Warstwy.SortObiekty);
            Label(simple.gameObject, "Draw Mode: <b>Simple</b>\n(skalowanie Transform)", 1.9f, 15);
            var sliced = SpriteObj("Panel_Sliced", panel, new Vector2(1.5f, -3f), Warstwy.SortObiekty);
            sliced.drawMode = SpriteDrawMode.Sliced;
            Label(sliced.gameObject, "Draw Mode: <b>Sliced</b>\n(9-slice, Border 30 px)", 1.9f, 15);
            var tiled = SpriteObj("Panel_Tiled", AssetFactory.Sprite("Ksztalty/Wzor_cegly"), new Vector2(6f, -3f), Warstwy.SortObiekty);
            tiled.drawMode = SpriteDrawMode.Tiled;
            tiled.tileMode = SpriteTileMode.Continuous;
            Label(tiled.gameObject, "Draw Mode: <b>Tiled</b>\n(powtarzanie wzoru)", 1.9f, 15);

            var demo = Manager<SpriteRendererDemo>();
            demo.hero = hero;
            demo.heroSprites = heroSprites.ToArray();
            demo.simplePanel = simple;
            demo.slicedPanel = sliced;
            demo.tiledPanel = tiled;
        }

        // =====================================================================
        // 03 – kolejność rysowania
        // =====================================================================
        static void S03_Sorting()
        {
            var cam = Begin(2);
            // --- lewa część: warstwy sortowania ---
            var stack = Group("Warstwy");
            var mountains = SpriteObj("Gory (Tlo)", AssetFactory.Sprite("Tlo/Gory"), new Vector2(-6.5f, -4.6f), Warstwy.SortTlo, 0, stack, 0.42f);
            SpriteObj("Trawa (Teren)", AssetFactory.Sprite("Teren/Trawa_dluga"), new Vector2(-6.5f, -4.3f), Warstwy.SortTeren, 0, stack, 1.6f);
            var crate = SpriteObj("Skrzynia (Obiekty)", AssetFactory.Sprite("Obiekty/Skrzynia"), new Vector2(-7.6f, -4.6f), Warstwy.SortObiekty, 0, stack, 1.1f);
            var hero = SpriteObj("Postac", AssetFactory.PlayerIdle[0], new Vector2(-6.8f, -5.2f), Warstwy.SortPostacie, 0, stack, 1.9f);
            var bush = SpriteObj("Krzak (Pierwszy_plan)", AssetFactory.Sprite("Z_gory/Krzak"), new Vector2(-5.6f, -5.6f), Warstwy.SortPierwszyPlan, 0, stack, 1.1f);
            Label(mountains.gameObject, "Tlo", 1.2f, 14);
            Label(crate.gameObject, "Obiekty", 0.2f, 14);
            Label(bush.gameObject, "Pierwszy_plan", -0.1f, 14);
            SectionLabel("Sorting Layer + Order in Layer", new Vector2(-6.5f, -0.6f), stack, 18);

            // --- prawa część: ogród z widokiem z góry, sortowanie po osi Y ---
            var garden = Group("Ogrod");
            TiledSprite("Laka", AssetFactory.Sprite("Z_gory/Kafelek_laka"), new Vector2(4.5f, -2.8f), new Vector2(12f, 6f), Warstwy.SortTlo, 10, garden);
            Walls(-1.5f, 10.5f, -5.8f, 0.2f, garden, true);
            var objs = new List<SpriteRenderer>();
            Vector2[] trees = { new Vector2(1.2f, -4.2f), new Vector2(4.6f, -2.2f), new Vector2(8.3f, -4.6f), new Vector2(6.8f, -0.9f) };
            for (int i = 0; i < trees.Length; i++)
                objs.Add(StaticProp("Drzewo_" + (i + 1), "Z_gory/Drzewo", trees[i], garden, 0.75f, new Vector2(0.5f, 0.35f)).GetComponent<SpriteRenderer>());
            objs.Add(StaticProp("Kamien_1", "Z_gory/Kamien", new Vector2(3f, -5f), garden, 0.7f, new Vector2(1.3f, 0.5f)).GetComponent<SpriteRenderer>());
            objs.Add(StaticProp("Krzak_1", "Z_gory/Krzak", new Vector2(2.2f, -1.2f), garden, 0.7f, new Vector2(1.2f, 0.4f)).GetComponent<SpriteRenderer>());
            objs.Add(StaticProp("Krzak_2", "Z_gory/Krzak", new Vector2(9.4f, -2.4f), garden, 0.7f, new Vector2(1.2f, 0.4f)).GetComponent<SpriteRenderer>());
            var gp = TopDownPlayer(new Vector2(4f, -3.8f), garden, "Gracz_z_gory");
            SectionLabel("Ogród: sortowanie po osi Y", new Vector2(4.5f, 0.9f), garden, 18);

            var demo = Manager<SortingDemo>();
            demo.layeredHero = hero;
            demo.cam = cam;
            demo.gardenObjects = objs.ToArray();
            demo.gardenPlayer = gp.GetComponent<SpriteRenderer>();
        }

        // =====================================================================
        // 04 – kamera ortograficzna i PPU
        // =====================================================================
        static void S04_CameraPpu()
        {
            var cam = Begin(3, 6f, null, new Color(0.16f, 0.18f, 0.22f));
            var grid = Group("Siatka_1j");
            var c = new Color(1f, 1f, 1f, 0.12f);
            for (int x = -20; x <= 20; x++)
                Line("X" + x, new[] { new Vector3(x, -20, 0), new Vector3(x, 20, 0) }, x == 0 ? new Color(1f, 0.4f, 0.4f, 0.6f) : c, 0.02f, false, grid).sortingLayerName = Warstwy.SortTlo;
            for (int y = -20; y <= 20; y++)
                Line("Y" + y, new[] { new Vector3(-20, y, 0), new Vector3(20, y, 0) }, y == 0 ? new Color(0.4f, 1f, 0.4f, 0.6f) : c, 0.02f, false, grid).sortingLayerName = Warstwy.SortTlo;

            var pix = SpriteObj("Ludek_pikselowy", AssetFactory.Sprite("Piksel/Ludek_16px"), new Vector2(-1.5f, -4f), Warstwy.SortPostacie);
            Label(pix.gameObject, "16×16 px", 2.3f, 15);
            var stick = SpriteObj("Postac", AssetFactory.PlayerIdle[0], new Vector2(1.5f, -4f), Warstwy.SortPostacie);
            Label(stick.gameObject, "200×350 px, PPU 256", 1.6f, 15);
            var unit = SpriteObj("Jednostka_1x1", AssetFactory.Sprite("Ksztalty/Kwadrat"), new Vector2(-4.5f, -3.5f), Warstwy.SortObiekty);
            unit.color = new Color(1f, 1f, 1f, 0.5f);
            Label(unit.gameObject, "1 j × 1 j\n(128 px, PPU 128)", 0.7f, 14);

            var demo = Manager<CameraPpuDemo>();
            demo.cam = cam;
            demo.pixelMan = pix;
            demo.pixelCopies = new SpriteRenderer[0];
            demo.stickman = stick;
        }

        // =====================================================================
        // 05 – animacja poklatkowa
        // =====================================================================
        static void S05_FrameAnimation()
        {
            Begin(4);
            Ground("Podloze", -12f, 12f, -4.5f, 2f);
            string[] clipNames = { "Idle", "Walk", "Jump", "Fall" };
            AnimationClip[] clips = { AssetFactory.ClipIdle, AssetFactory.ClipWalk, AssetFactory.ClipJump, AssetFactory.ClipFall };
            var animators = new List<Animator>();
            for (int i = 0; i < clips.Length; i++)
            {
                string n = clipNames[i];
                var clip = clips[i];
                var sr = SpriteObj("Animator_" + n, AssetFactory.PlayerIdle[0], new Vector2(-6f + i * 3f, -4.5f), Warstwy.SortPostacie, 0, null, 1.4f);
                var a = sr.gameObject.AddComponent<Animator>();
                a.runtimeAnimatorController = AssetFactory.SingleClipController(n, clip);
                animators.Add(a);
                Label(sr.gameObject, $"Animator\nklip Gracz_{n}", 2.3f, 15);
            }
            var code = SpriteObj("Animacja_w_kodzie", AssetFactory.PlayerWalk[0], new Vector2(7.5f, -4.5f), Warstwy.SortPostacie, 0, null, 1.4f);
            var fa = code.gameObject.AddComponent<SpriteFrameAnimator>();
            fa.frames = AssetFactory.PlayerWalk;
            fa.fps = 6f;
            fa.randomStart = false;
            Label(code.gameObject, "kod:\nSpriteFrameAnimator", 2.3f, 15);

            // pasek klatek (filmstrip) i znacznik bieżącej klatki
            var strip = Group("Pasek_klatek");
            var frames = new List<SpriteRenderer>();
            for (int i = 0; i < 3; i++)
            {
                var f = SpriteObj("Klatka_" + i, AssetFactory.PlayerWalk[i], new Vector2(0f + i * 1.4f, -1.4f), Warstwy.SortObiekty, 1, strip, 0.9f);
                frames.Add(f);
            }
            var marker = SpriteObj("Znacznik_klatki", AssetFactory.Sprite("Ksztalty/Panel_9slice"), new Vector2(0f, -1.4f), Warstwy.SortObiekty, 0, strip);
            marker.drawMode = SpriteDrawMode.Sliced;
            marker.size = new Vector2(1.2f, 1.6f);
            marker.color = new Color(1f, 0.9f, 0.3f, 0.7f);
            var mp = marker.transform;
            // znacznik ma pivot w środku, klatki – u dołu: przesuwamy go dzieckiem
            var markerRoot = Group("Znacznik", strip, new Vector3(0f, -1.4f, 0f));
            mp.SetParent(markerRoot, true);
            mp.localPosition = new Vector3(0f, 0.62f, 0f);
            SectionLabel("Gracz_Walk: 3 klatki, 10 kl./s", new Vector2(1.4f, 0.7f), strip, 17);

            var demo = Manager<FrameAnimationDemo>();
            demo.animators = animators.ToArray();
            demo.codeAnimator = fa;
            demo.filmstrip = frames.ToArray();
            demo.frameMarker = markerRoot;
        }

        // =====================================================================
        // 06 – Rigidbody 2D
        // =====================================================================
        static void S06_Rigidbody()
        {
            Begin(5);
            Ground("Podloze", -12f, 12f, -3.5f, 1f);
            Walls(-11f, 11f, -3.5f, 12f, null);

            var st = StonePlatform("Blok_Static", -5f, -2f, -0.5f);
            Label(st, "Static\n(bez Rigidbody2D)", 0.9f, 15);

            var kin = MovingPlatform(new Vector2(1f, -2.5f), 2.6f, new Vector2(0f, 2.5f), 4f, null);
            kin.name = "Platforma_Kinematic";
            Label(kin, "Kinematic\n(MovePosition)", 0.6f, 15);

            var dyn = SpriteObj("Blok_Dynamic", AssetFactory.Sprite("Obiekty/Skrzynia"), new Vector2(5.5f, -2.9f), Warstwy.SortObiekty, 0, null);
            dyn.transform.localScale = new Vector3(2.4f, 1.2f, 1f);
            var drb = dyn.gameObject.AddComponent<Rigidbody2D>();
            drb.mass = 5f;
            dyn.gameObject.AddComponent<BoxCollider2D>();   // rozmiar z obrazka (1 × 1) × skala obiektu
            Label(dyn.gameObject, "Dynamic\n(masa 5 kg)", 1.0f, 15);

            // wzorzec skrzyni (nieaktywny) i punkty zrzutu
            var crate = Crate(new Vector2(0f, 20f), null, "Wzor_skrzyni");
            crate.GetComponent<Rigidbody2D>().mass = 1f;
            crate.SetActive(false);
            var drops = new[] { Group("Zrzut_1", null, new Vector3(-3.5f, 5.5f, 0)), Group("Zrzut_2", null, new Vector3(1f, 5.5f, 0)), Group("Zrzut_3", null, new Vector3(5.5f, 5.5f, 0)) };

            // tor pocisku pod podłożem: działo i cienka ściana
            var gun = SpriteObj("Dzialo", AssetFactory.Sprite("Ksztalty/Kwadrat"), new Vector2(-10f, -5f), Warstwy.SortObiekty);
            gun.transform.localScale = new Vector3(0.8f, 0.4f, 1f);
            gun.color = new Color(0.3f, 0.3f, 0.35f);
            var wall = SpriteObj("Sciana_cienka", AssetFactory.Sprite("Ksztalty/Kwadrat"), new Vector2(8.5f, -5f), Warstwy.SortObiekty);
            wall.transform.localScale = new Vector3(0.1f, 0.9f, 1f);
            wall.color = new Color(0.9f, 0.5f, 0.3f);
            wall.gameObject.AddComponent<BoxCollider2D>();
            Label(wall.gameObject, "ściana 0,1 j", 0.55f, 14);
            var bullet = SpriteObj("Wzor_pocisku", AssetFactory.Sprite("Ksztalty/Kolo"), new Vector2(-9.4f, -5f), Warstwy.SortObiekty, 2, null, 0.25f);
            bullet.color = new Color(1f, 0.85f, 0.2f);
            var brb = bullet.gameObject.AddComponent<Rigidbody2D>();
            brb.gravityScale = 0f;
            brb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            brb.interpolation = RigidbodyInterpolation2D.Interpolate;
            bullet.gameObject.AddComponent<CircleCollider2D>();
            bullet.gameObject.SetActive(false);

            var demo = Manager<RigidbodyDemo>();
            demo.cratePrefabSource = crate;
            demo.dropPoints = drops;
            demo.bulletSource = bullet.gameObject;
            demo.gunPoint = Group("Wylot", null, new Vector3(-9.4f, -5f, 0f));
            demo.dynamicBlock = drb;
            demo.thinWall = wall.transform;
        }

        // =====================================================================
        // 07 – collidery i materiały
        // =====================================================================
        static void S07_Colliders()
        {
            Begin(6);
            // podłoże: Edge Collider 2D (łamana) + linia
            var ground = new GameObject("Podloze");
            var pts = new List<Vector2>();
            for (int i = 0; i <= 24; i++)
            {
                float x = -12f + i;
                pts.Add(new Vector2(x, -4.6f + 0.35f * Mathf.Sin(i * 0.9f)));
            }
            var edge = ground.AddComponent<EdgeCollider2D>();
            edge.SetPoints(pts);
            edge.sharedMaterial = AssetFactory.Normal;
            ground.layer = Warstwy.Teren;
            var lp = new Vector3[pts.Count];
            for (int i = 0; i < pts.Count; i++) lp[i] = pts[i];
            var lr = Line("Podloze_linia", lp, new Color(0.45f, 0.32f, 0.2f), 0.12f, false, ground.transform);
            lr.sortingLayerName = Warstwy.SortTeren;
            Walls(-11f, 11f, -5f, 12f, null);

            var mats = new[] { AssetFactory.Ice, AssetFactory.Normal, AssetFactory.Rubber };
            string[] names = { "Pochylnia_Lod", "Pochylnia_Zwykly", "Pochylnia_Guma" };
            string[] labels = { "Lód\nFriction 0,02", "Zwykły\nFriction 0,4", "Guma\nBounciness 0,85" };
            Color[] colors = { new Color(0.65f, 0.88f, 1f), new Color(0.7f, 0.7f, 0.72f), new Color(1f, 0.55f, 0.65f) };
            var ramps = new List<Collider2D>();
            var drops = new List<Transform>();
            for (int i = 0; i < 3; i++)
            {
                float x = -5.5f + i * 5.5f;
                var r = SpriteObj(names[i], AssetFactory.Sprite("Ksztalty/Kwadrat"), new Vector2(x, -1.2f), Warstwy.SortTeren, 0);
                r.transform.rotation = Quaternion.Euler(0, 0, -22f);
                r.transform.localScale = new Vector3(4.2f, 0.3f, 1f);
                r.color = colors[i];
                var bc = r.gameObject.AddComponent<BoxCollider2D>();
                bc.sharedMaterial = mats[i];
                r.gameObject.layer = Warstwy.Teren;
                ramps.Add(bc);
                var lab = Group("Opis_" + names[i], null, new Vector3(x + 1.6f, 0.4f, 0f));
                Label(lab.gameObject, labels[i], 0f, 15);
                drops.Add(Group("Zrzut_" + (i + 1), null, new Vector3(x - 1.4f, 2.2f, 0f)));
            }

            // wzorce brył – różne collidery
            var src = Group("Wzorce");
            var box = Shape(src, "Kwadrat (Box Collider 2D)", "Ksztalty/Kwadrat", 0.6f, new Color(1f, 0.85f, 0.4f));
            box.AddComponent<BoxCollider2D>().size = new Vector2(0.92f, 0.92f);
            var circle = Shape(src, "Wzor_kolo", "Ksztalty/Kolo", 0.6f, new Color(0.5f, 0.85f, 1f));
            circle.AddComponent<CircleCollider2D>().radius = 0.46f;
            var capsule = Shape(src, "Kapsula (Capsule Collider 2D)", "Ksztalty/Kapsula", 0.7f, new Color(0.6f, 1f, 0.6f));
            var cc = capsule.AddComponent<CapsuleCollider2D>();
            cc.size = new Vector2(0.42f, 0.92f);
            var tri = Shape(src, "Trojkat (Polygon Collider 2D)", "Ksztalty/Trojkat", 0.6f, new Color(1f, 0.6f, 0.9f));
            tri.AddComponent<PolygonCollider2D>();   // kształt z obrysu sprite'a (Physics Shape)
            foreach (var g in new[] { box, circle, capsule, tri }) g.SetActive(false);

            var demo = Manager<CollidersDemo>();
            demo.shapeSources = new[] { box, circle, capsule, tri };
            demo.dropPoints = drops.ToArray();
            demo.normalMaterial = AssetFactory.Normal;
            demo.rubberMaterial = AssetFactory.Rubber;
            demo.iceMaterial = AssetFactory.Ice;
            demo.rampColliders = ramps.ToArray();
            demo.outline = Outline(true);
        }

        static GameObject Shape(Transform src, string n, string sprite, float scale, Color col)
        {
            var s = SpriteObj(n, AssetFactory.Sprite(sprite), new Vector2(0f, 30f), Warstwy.SortObiekty, 0, src, scale);
            s.color = col;
            var rb = s.gameObject.AddComponent<Rigidbody2D>();
            rb.sharedMaterial = AssetFactory.Normal;
            return s.gameObject;
        }

        // =====================================================================
        // 08 – wyzwalacze, kolizje, warstwy
        // =====================================================================
        static void S08_Triggers()
        {
            Begin(7);
            Ground("Podloze", -12f, 12f, -4f, 2f);
            Walls(-10.7f, 10.7f, -4f, 10f, null);
            StonePlatform("Platforma", -6f, -3f, -1.2f);
            var coins = Group("Monety");
            CoinRow(new Vector2(-2.5f, -2.8f), 5, 0.8f, coins);
            CoinRow(new Vector2(-5.5f, -0.2f), 3, 1f, coins);

            var zone = SpriteObj("Strefa (Is Trigger)", AssetFactory.Sprite("Ksztalty/Kwadrat"), new Vector2(4f, -2.5f), Warstwy.SortObiekty, -5);
            zone.transform.localScale = new Vector3(2.6f, 3f, 1f);
            zone.gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
            zone.gameObject.AddComponent<TriggerZone2D>();
            Label(zone.gameObject, "Strefa – Is Trigger", 1.8f, 15);

            for (int i = 0; i < 2; i++)
            {
                var cr = Crate(new Vector2(6.6f, -3.5f + i), null, "Skrzynia_" + (i + 1));
                cr.AddComponent<CollisionLogger2D>();
            }
            var ghosts = Group("Duchy");
            for (int i = 0; i < 3; i++)
            {
                var g = SpriteObj("Duch_" + (i + 1), AssetFactory.Sprite("Ksztalty/Kwadrat"), new Vector2(8.8f, -3.5f + i), Warstwy.SortObiekty, 0, ghosts);
                g.color = new Color(0.75f, 0.6f, 1f, 0.55f);
                g.gameObject.AddComponent<BoxCollider2D>();
                g.gameObject.layer = Warstwy.Duchy;
            }
            Label(ghosts.GetChild(2).gameObject, "warstwa Duchy", 0.8f, 15);

            var player = Player(new Vector2(-8.5f, -4f));
            var demo = Manager<TriggersDemo>();
            demo.player = player.GetComponent<PlayerController2D>();
            demo.rayLine = Line("Raycast", new[] { Vector3.zero, Vector3.right }, Color.white, 0.05f);
            demo.circleLine = Line("OverlapCircle", new[] { Vector3.zero, Vector3.right }, new Color(0.5f, 1f, 0.6f, 0.7f), 0.04f, true);
        }

        // =====================================================================
        // 09 – ruch postaci
        // =====================================================================
        static void S09_Movement()
        {
            Begin(8);
            Ground("Podloze", -12f, 12f, -4f, 2f);
            Walls(-10.7f, 10.7f, -4f, 12f, null);
            StonePlatform("Platforma", -1.5f, 2.5f, -1.4f);
            Ground("Sciana", 7f, 8f, -2f, 2f, null, true);
            StonePlatform("Stopien_1", 3.5f, 5f, -3f);
            Crate(new Vector2(-3.5f, -3.5f), null);
            var player = Player(new Vector2(-7f, -4f));
            var tr = player.AddComponent<TrailRenderer>();
            tr.time = 1.2f;
            tr.widthMultiplier = 0.06f;
            tr.sharedMaterial = AssetFactory.SpriteMaterial;
            tr.startColor = new Color(1f, 0.85f, 0.3f, 0.9f);
            tr.endColor = new Color(1f, 0.85f, 0.3f, 0f);
            tr.sortingLayerName = Warstwy.SortObiekty;
            var demo = Manager<MovementDemo>();
            demo.player = player.GetComponent<PlayerController2D>();
            demo.trail = tr;
            player.GetComponent<PlayerController2D>().coyoteTime = 0f;
            player.GetComponent<PlayerController2D>().jumpBuffer = 0f;
            player.GetComponent<PlayerController2D>().variableJump = false;
            player.GetComponent<PlayerController2D>().fallGravityMultiplier = 1f;
        }

        // =====================================================================
        // 10 – wyczucie skoku
        // =====================================================================
        static void S10_JumpFeel()
        {
            Begin(9);
            Ground("Podloze_1", -12f, -5f, -4f, 3f);
            Ground("Dol_1", -5f, -2f, -6f, 1f);
            Ground("Podloze_2", -2f, 2f, -4f, 3f);
            Ground("Dol_2", 2f, 5.5f, -6f, 1f);
            Ground("Podloze_3", 5.5f, 12f, -4f, 3f);
            StonePlatform("Polka_1", -9f, -6.5f, -1.2f);
            StonePlatform("Polka_2", -3.6f, -1.2f, -0.6f);
            StonePlatform("Polka_3", 3f, 5f, 1f);
            StonePlatform("Polka_4", 7.5f, 10f, -1.6f);
            Walls(-10.7f, 10.7f, -7f, 12f, null);
            var player = Player(new Vector2(-8f, -4f));
            var tr = player.AddComponent<TrailRenderer>();
            tr.time = 1.6f;
            tr.widthMultiplier = 0.07f;
            tr.sharedMaterial = AssetFactory.SpriteMaterial;
            tr.startColor = new Color(0.4f, 0.9f, 1f, 0.9f);
            tr.endColor = new Color(0.4f, 0.9f, 1f, 0f);
            tr.sortingLayerName = Warstwy.SortObiekty;
            var demo = Manager<JumpFeelDemo>();
            demo.player = player.GetComponent<PlayerController2D>();
        }

        // =====================================================================
        // 11 – Animator postaci
        // =====================================================================
        static void S11_Animator()
        {
            Begin(10);
            Ground("Podloze", -12f, 12f, -4f, 2f);
            Walls(-10.7f, 10.7f, -4f, 12f, null);
            StonePlatform("Platforma_1", -2f, 1.5f, -1.5f);
            StonePlatform("Platforma_2", 4f, 7f, 0.5f);
            StonePlatform("Stopien", 2.5f, 4f, -3f);
            var player = Player(new Vector2(-7f, -4f));
            var demo = Manager<AnimatorDemo>();
            demo.animator = player.GetComponent<Animator>();
        }

        // =====================================================================
        // 12 – Tilemap
        // =====================================================================
        static readonly string[] k_Map12 =
        {
            "                      ",
            "                      ",
            "                      ",
            "              ====    ",
            "                      ",
            "        -----         ",
            "  ===            ##   ",
            "                 ##   ",
            "      ~~~~   #   ##   ",
            "######~~~~#####  #####",
            "################ #####",
            "######################",
        };

        static void S12_Tilemap()
        {
            var cam = Begin(11);
            var grid = MakeGrid();
            var terrain = MakeTilemap(grid, "Teren", Warstwy.SortTeren, 0, true);
            var planks = MakeTilemap(grid, "Kladki", Warstwy.SortTeren, 1, true, null, true, true);
            var ice = MakeTilemap(grid, "Lod", Warstwy.SortTeren, 0, true, AssetFactory.Ice);
            var origin = new Vector2Int(-11, -7);
            FillAscii(k_Map12, origin, terrain, planks, ice);
            BakeTilemapColliders(terrain, planks, ice);
            var player = Player(CellBase(k_Map12, origin, 2, 8) + Vector2.up * 0.05f);
            var cursor = SpriteObj("Kursor_komorki", AssetFactory.Sprite("Ksztalty/Kwadrat"), Vector2.zero, Warstwy.SortPierwszyPlan, 10);
            cursor.color = new Color(1f, 0.9f, 0.2f, 0.35f);

            var demo = Manager<TilemapDemo>();
            demo.cam = cam;
            demo.grid = grid;
            demo.terrain = terrain;
            demo.planks = planks;
            demo.ice = ice;
            demo.terrainTiles = new TileBase[] { AssetFactory.TileGrass, AssetFactory.TileDirt, AssetFactory.TileStone };
            demo.plankTile = AssetFactory.TilePlank;
            demo.iceTile = AssetFactory.TileIce;
            demo.terrainCollider = terrain.GetComponent<TilemapCollider2D>();
            demo.terrainComposite = terrain.GetComponent<CompositeCollider2D>();
            demo.outline = Outline(true);
            demo.outline.everyFrame = false;
            demo.outline.root = grid.transform;   // tylko collidery Tilemap
            demo.cursor = cursor.transform;
            player.GetComponent<PlayerController2D>().groundMask = Warstwy.MaskaPodloza;
        }

        // =====================================================================
        // 13 – kamera i paralaksa
        // =====================================================================
        static void S13_CameraParallax()
        {
            Begin(12);
            var level = Group("Poziom");
            Ground("Podloze_1", -12f, 14f, -4f, 3f, level);
            Ground("Podloze_2", 17f, 40f, -4f, 3f, level);
            Ground("Dol", 14f, 17f, -6.5f, 1f, level);
            Ground("Wzniesienie", 26f, 34f, -2f, 2f, level);
            Ground("Podloze_3", 40f, 72f, -4f, 3f, level);
            StonePlatform("Platforma_1", 5f, 8f, -1.2f, level);
            StonePlatform("Platforma_2", 10f, 13f, 1f, level);
            StonePlatform("Platforma_3", 44f, 47f, -1f, level);
            StonePlatform("Platforma_4", 50f, 53f, 1.5f, level);
            StonePlatform("Platforma_5", 56f, 60f, 4f, level);
            Walls(-12f, 72f, -7f, 15f, level);
            var coins = Group("Monety", level);
            CoinRow(new Vector2(5.5f, 0f), 3, 1f, coins);
            CoinRow(new Vector2(10.5f, 2.2f), 3, 1f, coins);
            CoinRow(new Vector2(27f, -0.8f), 6, 1.2f, coins, 1f);
            CoinRow(new Vector2(56.5f, 5.2f), 4, 1f, coins);
            var player = Player(new Vector2(-8f, -4f));
            var layers = ParallaxBackground(null, 0f, -4f);
            var follow = Follow(player.transform, new Rect(-12f, -7f, 84f, 22f));
            var demo = Manager<CameraParallaxDemo>();
            demo.follow = follow;
            var named = new List<Parallax2D>();
            foreach (var l in layers) if (l.name != "Niebo") named.Add(l);
            demo.layers = named.ToArray();
            demo.deadZoneLine = Line("Strefa_martwa", new[] { Vector3.zero, Vector3.right }, new Color(1f, 0.85f, 0.2f, 0.8f), 0.04f);
        }

        // =====================================================================
        // 14 – przeciwnicy i pułapki
        // =====================================================================
        static void S14_Enemies()
        {
            Begin(13);
            var level = Group("Poziom");
            Ground("Podloze_1", -12f, 6f, -4f, 3f, level);
            Ground("Podloze_2", 12f, 30f, -4f, 3f, level);
            Ground("Podloze_3", 34f, 52f, -4f, 3f, level);
            StonePlatform("Platforma_1", -3f, 3f, -0.5f, level);
            StonePlatform("Platforma_2", 15f, 22f, 0f, level);
            StonePlatform("Platforma_wysoka", 24f, 29f, 3.5f, level);
            Walls(-12f, 52f, -9f, 15f, level);
            var enemies = Group("Przeciwnicy");
            Enemy(new Vector2(-6f, -4f), enemies, 1.6f, true);
            Enemy(new Vector2(0f, -0.5f), enemies, 1.4f, true);
            Enemy(new Vector2(18f, 0f), enemies, 1.6f, true);
            Enemy(new Vector2(22f, -4f), enemies, 2f, true);
            Enemy(new Vector2(42f, -4f), enemies, 1.8f, true);
            var traps = Group("Pulapki");
            Spikes(new Vector2(3f, -4f), 2f, traps);
            Spikes(new Vector2(38f, -4f), 3f, traps, "Kolce_2");
            JumpPad(new Vector2(23f, -4f), traps, 22f).name = "Trampolina";
            MovingPlatform(new Vector2(7.5f, -3f), 2.5f, new Vector2(3f, 0f), 4f, traps);
            MovingPlatform(new Vector2(31f, -2f), 2f, new Vector2(0f, 3f), 3.5f, traps).name = "Platforma_ruchoma_2";
            var cps = Group("Punkty_kontrolne");
            Checkpoint(new Vector2(-9f, -4f), cps);
            Checkpoint(new Vector2(13f, -4f), cps);
            Checkpoint(new Vector2(35f, -4f), cps);
            var coins = Group("Monety");
            CoinRow(new Vector2(-2f, 0.8f), 5, 1f, coins);
            CoinRow(new Vector2(24.5f, 4.8f), 4, 1f, coins);
            Goal(new Vector2(49f, -4f), null);

            var player = Player(new Vector2(-8f, -4f));
            var hp = AddHealth(player, -8f);
            ParallaxBackground(null, 0f, -4f);
            Follow(player.transform, new Rect(-12f, -9f, 64f, 24f));
            var gs = GameUI(false);
            var demo = Manager<EnemiesDemo>();
            demo.player = hp;
            _ = gs;
        }

        // =====================================================================
        // 15 – mini-gra
        // =====================================================================
        static readonly string[] k_Map15 =
        {
            //         1         2         3         4         5         6         7         8         9
            //123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890
            "                                                                                          ",
            "                                                                         ====             ",
            "                                                    ===                                   ",
            "                                ====                                                      ",
            "                      ----                    ----       ----                ----         ",
            "             ===                                                   ===                    ",
            "                                                                                      ##  ",
            "         ----        ~~~~~               ##                                          ###  ",
            "####################~~~~~~~####   ##########    ######~~~~~~#####   ######    ############",
            "###############################   ##########    #################   ######    ############",
            "###############################   ##########    #################   ######    ############",
        };

        static void S15_MiniGame()
        {
            Begin(14);
            var grid = MakeGrid();
            var terrain = MakeTilemap(grid, "Teren", Warstwy.SortTeren, 0, true);
            var planks = MakeTilemap(grid, "Kladki", Warstwy.SortTeren, 1, true, null, true, true);
            var ice = MakeTilemap(grid, "Lod", Warstwy.SortTeren, 0, true, AssetFactory.Ice);
            var o = new Vector2Int(-12, -7);
            var m = k_Map15;
            FillAscii(m, o, terrain, planks, ice);
            BakeTilemapColliders(terrain, planks, ice);
            System.Func<int, int, Vector2> At = (col, row) => CellBase(m, o, col, row);

            var coins = Group("Monety");
            CoinRow(At(9, 6) + Vector2.up * 0.6f, 4, 1f, coins);
            CoinRow(At(13, 4) + Vector2.up * 0.6f, 3, 1f, coins);
            CoinRow(At(22, 3) + Vector2.up * 0.6f, 4, 1f, coins);
            CoinRow(At(32, 2) + Vector2.up * 0.6f, 4, 1f, coins);
            CoinRow(At(46, 3) + Vector2.up * 0.6f, 4, 1f, coins);
            CoinRow(At(52, 1) + Vector2.up * 0.6f, 3, 1f, coins);
            CoinRow(At(68, 4) + Vector2.up * 0.6f, 3, 1f, coins);
            CoinRow(At(73, 0) + Vector2.up * 0.6f, 4, 1f, coins);
            CoinRow(At(33, 8) + Vector2.up * 1.5f, 2, 1f, coins);

            var enemies = Group("Przeciwnicy");
            Enemy(At(26, 7) + Vector2.up * 0.1f, enemies);
            Enemy(At(40, 7) + Vector2.up * 0.1f, enemies);
            Enemy(At(51, 7) + Vector2.up * 0.1f, enemies, 2f);
            Enemy(At(63, 7) + Vector2.up * 0.1f, enemies);
            Enemy(At(83, 7) + Vector2.up * 0.1f, enemies, 2.2f);

            var traps = Group("Pulapki");
            Spikes(At(15, 7), 3f, traps);
            Spikes(At(38, 7), 2f, traps, "Kolce_2");
            Spikes(At(72, 7), 2f, traps, "Kolce_3");
            JumpPad(At(30, 7), traps, 19f);
            JumpPad(At(70, 7), traps, 22f).name = "Trampolina_2";
            MovingPlatform(At(33, 8) + new Vector2(0.5f, 0.3f), 2f, new Vector2(0f, 2.5f), 4f, traps);
            MovingPlatform(At(45, 8) + new Vector2(0f, 0.3f), 2f, new Vector2(2.5f, 0f), 3.5f, traps).name = "Platforma_ruchoma_2";
            MovingPlatform(At(76, 8) + new Vector2(0.5f, 0.3f), 2f, new Vector2(2.5f, 0f), 3f, traps).name = "Platforma_ruchoma_3";

            var cps = Group("Punkty_kontrolne");
            Checkpoint(At(2, 7), cps);
            Checkpoint(At(36, 7), cps);
            Checkpoint(At(68, 7), cps);
            Goal(At(86, 5), null);

            var player = Player(At(3, 7) + Vector2.up * 0.05f);
            AddHealth(player, -9f);
            ParallaxBackground(null, 0f, -4f);
            int width = m[0].Length;
            Follow(player.transform, new Rect(o.x, o.y - 2f, width, 22f));
            Walls(o.x, o.x + width, -10f, 16f, null);
            GameUI(true);
        }
    }
}
