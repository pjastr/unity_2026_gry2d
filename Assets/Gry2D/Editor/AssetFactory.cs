using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Gry2D.EditorTools
{
    /// <summary>
    /// Zasoby projektu tworzone przez generator: ustawienia importu grafik (Sprite, PPU, pivot, Filter Mode),
    /// kafelki (Tile), materiały fizyczne (Physics Material 2D), klipy animacji i Animator Controller postaci.
    /// Istniejące zasoby są aktualizowane w miejscu (nie zmienia się ich GUID), więc odwołania w scenach zostają.
    /// </summary>
    public static class AssetFactory
    {
        public const string Art = SceneBuilder.Root + "/Grafika";
        public const string AnimDir = SceneBuilder.Root + "/Animacje";
        public const string TileDir = SceneBuilder.DataDir + "/Kafelki";
        public const string PhysDir = SceneBuilder.DataDir + "/Materialy_fizyczne";

        // ------------------------------------------------------------------ import grafik

        struct ImportRule
        {
            public float ppu;
            public Vector2 pivot;
            public bool fullRect;
            public FilterMode filter;
            public Vector4 border;
            public SpriteImportMode mode;
            public TextureWrapMode wrap;
        }

        static ImportRule RuleFor(string path)
        {
            string file = Path.GetFileNameWithoutExtension(path);
            string dir = Path.GetFileName(Path.GetDirectoryName(path));
            var r = new ImportRule { ppu = 64, pivot = new Vector2(0.5f, 0.5f), filter = FilterMode.Bilinear, mode = SpriteImportMode.Single, wrap = TextureWrapMode.Clamp };
            switch (dir)
            {
                case "Postac": r.ppu = 256; r.pivot = new Vector2(0.5f, 0.03f); break;
                case "Arkusze": r.ppu = 256; r.mode = SpriteImportMode.Multiple; break;   // do pocięcia w Sprite Editor (ćwiczenie)
                case "Teren":
                    if (file.StartsWith("Trawa")) { r.ppu = 200; r.pivot = new Vector2(0.5f, 1f); }
                    else { r.ppu = 64; r.fullRect = file != "Kafelek_kladka"; }
                    break;
                case "Ksztalty":
                    r.ppu = file == "Panel_9slice" ? 96 : file == "Wzor_cegly" ? 64 : 128;
                    if (file == "Panel_9slice") { r.fullRect = true; r.border = new Vector4(30, 30, 30, 30); }
                    if (file == "Wzor_cegly") { r.fullRect = true; r.wrap = TextureWrapMode.Repeat; }
                    break;
                case "Obiekty":
                    if (file.StartsWith("Meta") || file.StartsWith("Checkpoint") || file.StartsWith("Sprezyna") || file.StartsWith("Przeciwnik") || file == "Kolce")
                        r.pivot = new Vector2(0.5f, 0f);
                    if (file == "Kolce" || file == "Skrzynia") r.fullRect = true;   // rysowane w trybie Tiled
                    break;
                case "Z_gory":
                    if (file == "Kafelek_laka") r.fullRect = true;
                    else r.pivot = new Vector2(0.5f, file == "Drzewo" ? 0.04f : 0.08f);
                    break;
                case "Tlo":
                    r.fullRect = true;
                    r.ppu = file == "Niebo" ? 16 : 64;
                    r.pivot = new Vector2(0.5f, 0f);
                    r.wrap = TextureWrapMode.Repeat;
                    break;
                case "Piksel": r.ppu = 16; r.pivot = new Vector2(0.5f, 0f); r.filter = FilterMode.Point; break;
            }
            return r;
        }

        /// <summary>Ustawia import wszystkich PNG w Assets/Gry2D/Grafika (reimport tylko przy zmianie ustawień).</summary>
        public static void ConfigureSprites()
        {
            var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { Art });
            int changed = 0;
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var g in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(g);
                    if (!path.EndsWith(".png")) continue;
                    var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                    if (imp == null) continue;
                    if (Apply(imp, RuleFor(path)))
                    {
                        imp.SaveAndReimport();
                        changed++;
                    }
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
            if (changed > 0)
                Debug.Log($"[Gry2D] Ustawiono import {changed} grafik (Texture Type = Sprite).");
        }

        static bool Apply(TextureImporter imp, ImportRule r)
        {
            bool dirty = false;
            Set(ref dirty, imp.textureType, TextureImporterType.Sprite, v => imp.textureType = v);
            Set(ref dirty, imp.spriteImportMode, r.mode, v => imp.spriteImportMode = v);
            Set(ref dirty, imp.spritePixelsPerUnit, r.ppu, v => imp.spritePixelsPerUnit = v);
            Set(ref dirty, imp.filterMode, r.filter, v => imp.filterMode = v);
            Set(ref dirty, imp.mipmapEnabled, false, v => imp.mipmapEnabled = v);
            Set(ref dirty, imp.alphaIsTransparency, true, v => imp.alphaIsTransparency = v);
            Set(ref dirty, imp.textureCompression, TextureImporterCompression.Uncompressed, v => imp.textureCompression = v);
            Set(ref dirty, imp.wrapMode, r.wrap, v => imp.wrapMode = v);
            Set(ref dirty, imp.spriteBorder, r.border, v => imp.spriteBorder = v);

            var s = new TextureImporterSettings();
            imp.ReadTextureSettings(s);
            bool sDirty = false;
            if (r.mode == SpriteImportMode.Single)
            {
                if (s.spriteAlignment != (int)SpriteAlignment.Custom || s.spritePivot != r.pivot)
                {
                    s.spriteAlignment = (int)SpriteAlignment.Custom;
                    s.spritePivot = r.pivot;
                    sDirty = true;
                }
            }
            var mesh = r.fullRect ? SpriteMeshType.FullRect : SpriteMeshType.Tight;
            if (s.spriteMeshType != mesh) { s.spriteMeshType = mesh; sDirty = true; }
            if (sDirty) { imp.SetTextureSettings(s); dirty = true; }
            return dirty;
        }

        static void Set<T>(ref bool dirty, T cur, T val, System.Action<T> setter)
        {
            if (!EqualityComparer<T>.Default.Equals(cur, val)) { setter(val); dirty = true; }
        }

        public static Sprite Sprite(string relPath)
        {
            string p = $"{Art}/{relPath}.png";
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(p);
            if (s == null)
                Debug.LogError("[Gry2D] Brak sprite'a: " + p + " (sprawdź import: Texture Type = Sprite)");
            return s;
        }

        public static Sprite[] Sprites(params string[] relPaths)
        {
            var list = new Sprite[relPaths.Length];
            for (int i = 0; i < relPaths.Length; i++) list[i] = Sprite(relPaths[i]);
            return list;
        }

        public static Sprite[] PlayerIdle => Sprites("Postac/Gracz_stoi_0", "Postac/Gracz_stoi_1", "Postac/Gracz_stoi_2");
        public static Sprite[] PlayerWalk => Sprites("Postac/Gracz_idzie_0", "Postac/Gracz_idzie_1", "Postac/Gracz_idzie_2");
        public static Sprite PlayerJump => Sprite("Postac/Gracz_skok");
        public static Sprite PlayerFall => Sprite("Postac/Gracz_spadanie");
        public static Sprite[] Coin => Sprites("Obiekty/Moneta_0", "Obiekty/Moneta_1", "Obiekty/Moneta_2", "Obiekty/Moneta_3");
        public static Sprite[] Slime => Sprites("Obiekty/Przeciwnik_0", "Obiekty/Przeciwnik_1");
        public static Sprite[] Flag => Sprites("Obiekty/Meta_0", "Obiekty/Meta_1");

        /// <summary>Materiał sprite'ów: wbudowany Sprites-Default (nieoświetlony, działa w URP z Universal Renderer).</summary>
        public static Material SpriteMaterial => AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");

        // ------------------------------------------------------------------ zasoby pomocnicze

        static T LoadOrCreate<T>(string path, System.Func<T> create) where T : Object
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a != null) return a;
            SceneBuilder.EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
            a = create();
            AssetDatabase.CreateAsset(a, path);
            return a;
        }

        // ------------------------------------------------------------------ materiały fizyczne

        public static PhysicsMaterial2D PhysMat(string name, float friction, float bounciness)
        {
            var m = LoadOrCreate($"{PhysDir}/{name}.physicsMaterial2D", () => new PhysicsMaterial2D(name));
            m.friction = friction;
            m.bounciness = bounciness;
            EditorUtility.SetDirty(m);
            return m;
        }

        public static PhysicsMaterial2D NoFriction => PhysMat("Bez_tarcia", 0f, 0f);
        public static PhysicsMaterial2D Ice => PhysMat("Lod", 0.02f, 0f);
        public static PhysicsMaterial2D Normal => PhysMat("Zwykly", 0.4f, 0f);
        public static PhysicsMaterial2D Rubber => PhysMat("Guma", 0.4f, 0.85f);

        // ------------------------------------------------------------------ kafelki

        public static Tile TileAsset(string name, Sprite sprite, Tile.ColliderType collider)
        {
            var t = LoadOrCreate($"{TileDir}/{name}.asset", () => ScriptableObject.CreateInstance<Tile>());
            t.sprite = sprite;
            t.colliderType = collider;
            t.color = Color.white;
            EditorUtility.SetDirty(t);
            return t;
        }

        public static Tile TileGrass => TileAsset("Trawa", Sprite("Teren/Kafelek_trawa"), Tile.ColliderType.Grid);
        public static Tile TileDirt => TileAsset("Ziemia", Sprite("Teren/Kafelek_ziemia"), Tile.ColliderType.Grid);
        public static Tile TileStone => TileAsset("Kamien", Sprite("Teren/Kafelek_kamien"), Tile.ColliderType.Grid);
        public static Tile TilePlank => TileAsset("Kladka", Sprite("Teren/Kafelek_kladka"), Tile.ColliderType.Sprite);
        public static Tile TileIce => TileAsset("Lod", Sprite("Teren/Kafelek_lod"), Tile.ColliderType.Grid);
        public static Tile TileMeadow => TileAsset("Laka", Sprite("Z_gory/Kafelek_laka"), Tile.ColliderType.None);

        // ------------------------------------------------------------------ animacje

        /// <summary>Klip animacji poklatkowej: krzywa SpriteRenderer.m_Sprite z kluczem co 1/fps s.</summary>
        public static AnimationClip SpriteClip(string name, Sprite[] frames, float fps, bool loop)
        {
            var clip = LoadOrCreate($"{AnimDir}/{name}.anim", () => new AnimationClip());
            clip.frameRate = fps;
            var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            // ostatni klucz powtarza ostatnią klatkę – długość klipu = liczba klatek / fps
            var keys = new ObjectReferenceKeyframe[frames.Length + (frames.Length > 1 ? 1 : 0)];
            for (int i = 0; i < frames.Length; i++)
                keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = frames[i] };
            if (frames.Length > 1)
                keys[frames.Length] = new ObjectReferenceKeyframe { time = frames.Length / fps, value = frames[frames.Length - 1] };
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);
            return clip;
        }

        public static AnimationClip ClipIdle => SpriteClip("Gracz_Idle", PlayerIdle, 5f, true);
        public static AnimationClip ClipWalk => SpriteClip("Gracz_Walk", PlayerWalk, 10f, true);
        public static AnimationClip ClipJump => SpriteClip("Gracz_Jump", new[] { PlayerJump }, 10f, false);
        public static AnimationClip ClipFall => SpriteClip("Gracz_Fall", new[] { PlayerFall }, 10f, false);

        /// <summary>
        /// Animator Controller postaci (jak w case_2d): stany Idle, Walk, Jump, Fall;
        /// parametry isMoving (Bool), vspeed (Float), grounded (Bool), jump (Trigger).
        /// Tworzony raz – istniejący nie jest nadpisywany (można go modyfikować w oknie Animator).
        /// </summary>
        public static RuntimeAnimatorController PlayerController()
        {
            string path = $"{AnimDir}/Gracz.controller";
            var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            var idle = ClipIdle; var walk = ClipWalk; var jump = ClipJump; var fall = ClipFall;
            if (existing != null) return existing;

            var c = AnimatorController.CreateAnimatorControllerAtPath(path);
            c.AddParameter("isMoving", AnimatorControllerParameterType.Bool);
            c.AddParameter("vspeed", AnimatorControllerParameterType.Float);
            c.AddParameter("grounded", AnimatorControllerParameterType.Bool);
            c.AddParameter("jump", AnimatorControllerParameterType.Trigger);
            var sm = c.layers[0].stateMachine;
            var sIdle = sm.AddState("Idle", new Vector3(300, 0, 0));
            var sWalk = sm.AddState("Walk", new Vector3(560, 0, 0));
            var sJump = sm.AddState("Jump", new Vector3(300, 160, 0));
            var sFall = sm.AddState("Fall", new Vector3(560, 160, 0));
            sIdle.motion = idle; sWalk.motion = walk; sJump.motion = jump; sFall.motion = fall;
            sm.defaultState = sIdle;
            sm.anyStatePosition = new Vector3(40, 160, 0);

            Tr(sIdle.AddTransition(sWalk)).AddCondition(AnimatorConditionMode.If, 0, "isMoving");
            Tr(sWalk.AddTransition(sIdle)).AddCondition(AnimatorConditionMode.IfNot, 0, "isMoving");
            var any = Tr(sm.AddAnyStateTransition(sJump));
            any.canTransitionToSelf = false;
            any.AddCondition(AnimatorConditionMode.If, 0, "jump");
            Tr(sJump.AddTransition(sFall)).AddCondition(AnimatorConditionMode.Less, 0f, "vspeed");
            var land = Tr(sFall.AddTransition(sIdle));
            land.AddCondition(AnimatorConditionMode.If, 0, "grounded");
            // lądowanie na wyższej platformie jeszcze w fazie wznoszenia (bez stanu Fall)
            var landJump = Tr(sJump.AddTransition(sIdle));
            landJump.AddCondition(AnimatorConditionMode.If, 0, "grounded");
            landJump.AddCondition(AnimatorConditionMode.Less, 0.5f, "vspeed");
            foreach (var from in new[] { sIdle, sWalk })
            {
                var t = Tr(from.AddTransition(sFall));
                t.AddCondition(AnimatorConditionMode.IfNot, 0, "grounded");
                t.AddCondition(AnimatorConditionMode.Less, -1f, "vspeed");
            }
            EditorUtility.SetDirty(c);
            return c;
        }

        static AnimatorStateTransition Tr(AnimatorStateTransition t)
        {
            t.hasExitTime = false;
            t.duration = 0f;
            t.hasFixedDuration = true;
            return t;
        }

        /// <summary>Kontroler z jednym stanem odtwarzającym klip (scena 05).</summary>
        public static RuntimeAnimatorController SingleClipController(string name, AnimationClip clip)
        {
            string path = $"{AnimDir}/Klip_{name}.controller";
            var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (existing != null) return existing;
            var c = AnimatorController.CreateAnimatorControllerAtPath(path);
            var st = c.layers[0].stateMachine.AddState(name);
            st.motion = clip;
            c.layers[0].stateMachine.defaultState = st;
            EditorUtility.SetDirty(c);
            return c;
        }

        public static void CreateAll()
        {
            ConfigureSprites();
            SceneBuilder.EnsureFolder(AnimDir);
            SceneBuilder.EnsureFolder(TileDir);
            SceneBuilder.EnsureFolder(PhysDir);
            _ = NoFriction; _ = Ice; _ = Normal; _ = Rubber;
            _ = TileGrass; _ = TileDirt; _ = TileStone; _ = TilePlank; _ = TileIce; _ = TileMeadow;
            PlayerController();
            SpriteClip("Moneta_obrot", Coin, 8f, true);
            SpriteClip("Przeciwnik_ruch", Slime, 4f, true);
            AssetDatabase.SaveAssets();
        }
    }
}
