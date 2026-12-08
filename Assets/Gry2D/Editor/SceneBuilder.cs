using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Gry2D.EditorTools
{
    /// <summary>
    /// Generator scen demonstracyjnych + polecenia w górnym menu "Gry 2D".
    /// Sceny są tworzone kodem, więc zawsze można je odtworzyć (Gry 2D > Generuj wszystkie sceny).
    /// Treść lekcji: Scripts/Core/Lessons.cs, budowa scen: SceneDefinitions.cs, zasoby: AssetFactory.cs.
    /// </summary>
    public static partial class SceneBuilder
    {
        public const string Root = "Assets/Gry2D";
        public const string ScenesDir = Root + "/Scenes";
        public const string DataDir = Root + "/Data";
        public const string MyDir = Root + "/Moje";
        const string ActionsPath = "Assets/InputSystem_Actions.inputactions";
        public const string BuildPath = "Builds/Windows/Gry2DDemo.exe";

        public struct SceneDef
        {
            public string file;
            public Action build;
            public SceneDef(string file, Action build) { this.file = file; this.build = build; }
        }

        public static string ScenePath(string file) => $"{ScenesDir}/{file}.unity";

        // =====================================================================
        //  MENU
        // =====================================================================

        [MenuItem("Gry 2D/Generuj wszystkie sceny", priority = 0)]
        public static void GenerateAllMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            GenerateAll();
            EditorSceneManager.OpenScene(ScenePath(Scenes[0].file));
            EditorUtility.DisplayDialog("Gry 2D",
                $"Wygenerowano {Scenes.Length} scen w {ScenesDir} i dodano je do Build Settings.\n\n" +
                "Naciśnij Play. Klawisze 1/2 przełączają sceny. Okno Przewodnik: menu Gry 2D.", "OK");
        }

        [MenuItem("Gry 2D/Panel scen (otwieranie i generowanie)", priority = 1)]
        public static void OpenBrowser() => SceneBrowserWindow.ShowWindow();

        [MenuItem("Gry 2D/Otwórz pierwszą scenę i uruchom Play", priority = 2)]
        public static void OpenFirstAndPlay()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            if (!File.Exists(ScenePath(Scenes[0].file)))
                GenerateAll();
            EditorSceneManager.OpenScene(ScenePath(Scenes[0].file));
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Gry 2D/Zbuduj wersję Windows (x64)", priority = 20)]
        public static void BuildWindowsMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            var report = BuildWindows();
            bool ok = report != null && report.summary.result == BuildResult.Succeeded;
            if (ok)
            {
                EditorUtility.DisplayDialog("Gry 2D", $"Build zakończony powodzeniem:\n{Path.GetFullPath(BuildPath)}", "OK");
                EditorUtility.RevealInFinder(BuildPath);
            }
            else
                EditorUtility.DisplayDialog("Gry 2D", "Build nie powiódł się – szczegóły w oknie Console.", "OK");
        }

        [MenuItem("Gry 2D/Napraw ustawienia projektu (Input System, warstwy, Build Settings)", priority = 21)]
        public static void FixProjectSettingsMenu()
        {
            FixProjectSettings();
            UpdateBuildSettings();
            EditorUtility.DisplayDialog("Gry 2D",
                "Ustawiono:\n• Active Input Handling = Input System Package (New)\n" +
                "• Project-wide Actions = Assets/InputSystem_Actions.inputactions\n" +
                "• warstwy 6–10 (Gracz, Teren, Przeciwnicy, Znajdzki, Duchy) i Sorting Layers\n" +
                "• Default Behaviour Mode = 2D, Asset Serialization = Force Text\n" +
                $"• sceny 01–{Scenes.Length:00} w Build Settings", "OK");
        }

        [MenuItem("Gry 2D/Otwórz instrukcję (README.md)", priority = 40)]
        public static void OpenReadme()
        {
            string p = Path.GetFullPath("README.md");
            if (File.Exists(p)) EditorUtility.OpenWithDefaultApp(p);
            else Debug.LogWarning("Nie znaleziono README.md w katalogu projektu.");
        }

        // =====================================================================
        //  BATCH MODE (-executeMethod Gry2D.EditorTools.SceneBuilder.BatchGenerate)
        // =====================================================================

        public static void BatchGenerate()
        {
            int code = 0;
            try { GenerateAll(); Debug.Log("[Gry2D] BatchGenerate: OK"); }
            catch (Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }

        public static void BatchGenerateAndBuildWindows()
        {
            int code = 0;
            try
            {
                GenerateAll();
                var report = BuildWindows();
                if (report == null || report.summary.result != BuildResult.Succeeded)
                {
                    Debug.LogError("[Gry2D] Build Windows: NIEPOWODZENIE " + (report != null ? report.summary.result.ToString() : "brak raportu"));
                    code = 2;
                }
                else Debug.Log($"[Gry2D] Build Windows: OK – {report.summary.totalSize / (1024 * 1024)} MB");
            }
            catch (Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }

        // =====================================================================
        //  GENEROWANIE
        // =====================================================================

        public static void GenerateAll()
        {
            FixProjectSettings();
            EnsureFolders();
            try
            {
                EditorUtility.DisplayProgressBar("Gry 2D", "Import grafik i tworzenie zasobów", 0f);
                AssetFactory.CreateAll();
                for (int i = 0; i < Scenes.Length; i++)
                {
                    EditorUtility.DisplayProgressBar("Gry 2D", "Generowanie " + Scenes[i].file, (float)i / Scenes.Length);
                    GenerateScene(Scenes[i], false);
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
            UpdateBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        public static void GenerateScene(SceneDef def) => GenerateScene(def, true);

        static void GenerateScene(SceneDef def, bool createAssets)
        {
            EnsureFolders();
            if (createAssets) AssetFactory.CreateAll();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            s_Hud = null;
            s_Camera = null;
            ResetCounters();
            def.build();
            string path = ScenePath(def.file);
            EditorSceneManager.SaveScene(scene, path);
            Debug.Log("[Gry2D] Zapisano scenę: " + path);
        }

        public static void UpdateBuildSettings()
        {
            var list = new List<EditorBuildSettingsScene>();
            foreach (var d in Scenes)
            {
                string p = ScenePath(d.file);
                if (File.Exists(p)) list.Add(new EditorBuildSettingsScene(p, true));
            }
            EditorBuildSettings.scenes = list.ToArray();
        }

        public static BuildReport BuildWindows()
        {
            UpdateBuildSettings();
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0)
            {
                GenerateAll();
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            }
            Directory.CreateDirectory(Path.GetDirectoryName(BuildPath));
            var opts = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = BuildPath,
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None,
            };
            return BuildPipeline.BuildPlayer(opts);
        }

        // =====================================================================
        //  USTAWIENIA PROJEKTU
        // =====================================================================

        public static void FixProjectSettings()
        {
            var psAsset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").FirstOrDefault();
            if (psAsset != null)
            {
                var so = new SerializedObject(psAsset);
                var prop = so.FindProperty("activeInputHandler");
                if (prop != null && prop.intValue == 0)
                {
                    prop.intValue = 1;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    Debug.LogWarning("[Gry2D] Ustawiono Active Input Handling = Input System Package (New). Uruchom ponownie edytor.");
                }
            }

            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath);
            if (actions != null && InputSystem.actions != actions)
            {
                InputSystem.actions = actions;
                Debug.Log("[Gry2D] Ustawiono Project-wide Actions: " + ActionsPath);
            }
            else if (actions == null)
                Debug.LogWarning("[Gry2D] Nie znaleziono " + ActionsPath + " – sterowanie nie będzie działać.");

            if (EditorSettings.serializationMode != SerializationMode.ForceText)
                EditorSettings.serializationMode = SerializationMode.ForceText;

            // tryb 2D edytora: nowe obrazki importowane jako Sprite, okno Scene w widoku 2D
            if (EditorSettings.defaultBehaviorMode != EditorBehaviorMode.Mode2D)
                EditorSettings.defaultBehaviorMode = EditorBehaviorMode.Mode2D;

            // zapytania fizyki 2D (Raycast itd.) nie trafiają w collider, w którym się zaczynają
            Physics2D.queriesStartInColliders = false;

            SetupLayers();
        }

        /// <summary>Warstwy fizyki 6–10 i warstwy sortowania (Tags and Layers).</summary>
        static void SetupLayers()
        {
            var tm = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset").FirstOrDefault();
            if (tm == null) return;
            var so = new SerializedObject(tm);
            bool changed = false;

            var layers = so.FindProperty("layers");
            int[] ids = { Warstwy.Gracz, Warstwy.Teren, Warstwy.Przeciwnicy, Warstwy.Znajdzki, Warstwy.Duchy };
            for (int i = 0; i < ids.Length; i++)
            {
                var p = layers.GetArrayElementAtIndex(ids[i]);
                if (p.stringValue != Warstwy.Nazwy[i]) { p.stringValue = Warstwy.Nazwy[i]; changed = true; }
            }

            // Sorting Layers: Tlo, Default, Teren, Obiekty, Postacie, Pierwszy_plan (kolejność = kolejność rysowania)
            var wanted = new[] { Warstwy.SortTlo, "Default", Warstwy.SortTeren, Warstwy.SortObiekty, Warstwy.SortPostacie, Warstwy.SortPierwszyPlan };
            var sl = so.FindProperty("m_SortingLayers");
            var existing = new Dictionary<string, int>();
            for (int i = 0; i < sl.arraySize; i++)
            {
                var e = sl.GetArrayElementAtIndex(i);
                existing[e.FindPropertyRelative("name").stringValue] = e.FindPropertyRelative("uniqueID").intValue;
            }
            bool sameOrder = sl.arraySize >= wanted.Length;
            for (int i = 0; sameOrder && i < wanted.Length; i++)
                sameOrder = sl.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == wanted[i];
            if (!sameOrder)
            {
                var extra = existing.Keys.Where(k => !wanted.Contains(k)).ToList();
                var order = wanted.Concat(extra).ToList();
                sl.arraySize = order.Count;
                var rnd = new System.Random(2026);
                for (int i = 0; i < order.Count; i++)
                {
                    var e = sl.GetArrayElementAtIndex(i);
                    e.FindPropertyRelative("name").stringValue = order[i];
                    int id = existing.TryGetValue(order[i], out var old) ? old : (order[i] == "Default" ? 0 : rnd.Next(1000, int.MaxValue));
                    e.FindPropertyRelative("uniqueID").intValue = id;
                    var locked = e.FindPropertyRelative("locked");
                    if (locked != null) locked.boolValue = false;
                }
                changed = true;
            }
            if (changed)
            {
                so.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.SaveAssets();
                Debug.Log("[Gry2D] Ustawiono warstwy (Layers) i warstwy sortowania (Sorting Layers).");
            }
        }

        static void EnsureFolders()
        {
            foreach (var f in new[] { Root, ScenesDir, DataDir, MyDir, AssetFactory.AnimDir })
                EnsureFolder(f);
        }

        public static void EnsureFolder(string f)
        {
            if (AssetDatabase.IsValidFolder(f)) return;
            string parent = Path.GetDirectoryName(f).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(f));
        }

        // =====================================================================
        //  SCENA, KAMERA, HUD
        // =====================================================================

        public static readonly Color ColTitle = new Color(1f, 0.85f, 0.4f);
        public static readonly Color SkyColor = new Color(0.62f, 0.78f, 0.95f);

        static DemoHud s_Hud;
        static Camera s_Camera;
        public static Camera MainCam => s_Camera;
        public static DemoHud Hud => s_Hud;

        /// <summary>
        /// Wspólny początek sceny lekcji: kamera ortograficzna (2D), HUD z tytułem i opisem z Lessons.cs.
        /// </summary>
        public static Camera Begin(int lessonIndex, float orthoSize = 6f, Vector2? camPos = null, Color? background = null)
        {
            var lesson = Lessons.All[lessonIndex];
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            s_Camera = camGo.AddComponent<Camera>();
            s_Camera.orthographic = true;
            s_Camera.orthographicSize = orthoSize;
            s_Camera.nearClipPlane = 0.3f;
            s_Camera.farClipPlane = 100f;
            s_Camera.clearFlags = CameraClearFlags.SolidColor;
            s_Camera.backgroundColor = background ?? SkyColor;
            Vector2 p = camPos ?? Vector2.zero;
            camGo.transform.position = new Vector3(p.x, p.y, -10f);
            camGo.AddComponent<AudioListener>();
            s_Hud = CreateHud(lesson.title, SafeRichText(lesson.summary), SafeRichText(lesson.sceneHint), lesson.controls, 640f, 540f);
            s_Hud.spaceIsGameplay = lesson.spaceIsGameplay;
            return s_Camera;
        }

        /// <summary>Dodaje komponent do obiektu DemoManager bieżącej sceny.</summary>
        public static T Manager<T>() where T : Component => s_Hud.gameObject.AddComponent<T>();

        /// <summary>
        /// Legacy Text interpretuje znaczniki &lt;...&gt; – zamieniamy nawiasy typów generycznych (List&lt;T&gt;)
        /// na ‹ › i zostawiamy znaczniki formatowania (b, i, color, size).
        /// </summary>
        public static string SafeRichText(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return System.Text.RegularExpressions.Regex.Replace(s, @"<(?!/?(b|i|color|size)\b)([^<>]*)>", "‹$2›");
        }

        static DemoHud CreateHud(string title, string description, string hint, string controls, float statusWidth, float descriptionWidth)
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            var canvasGo = new GameObject("UI_Opis", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            var labels = NewRect("Etykiety", canvasGo.transform);
            labels.anchorMin = Vector2.zero;
            labels.anchorMax = Vector2.zero;
            labels.pivot = Vector2.zero;
            labels.anchoredPosition = Vector2.zero;
            labels.sizeDelta = Vector2.zero;

            var panel = NewPanel("PanelOpisu", canvasGo.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(12, -12), descriptionWidth,
                new Color(0.04f, 0.06f, 0.09f, 0.82f));
            var titleText = NewText("Tytul", panel, font, 24, FontStyle.Bold, ColTitle, TextAnchor.UpperLeft);
            titleText.text = title;
            var descText = NewText("Opis", panel, font, 16, FontStyle.Normal, new Color(0.93f, 0.94f, 0.96f), TextAnchor.UpperLeft);
            descText.text = description;
            descText.lineSpacing = 1.05f;

            var hintPanel = NewRect("PasekPodpowiedzi", canvasGo.transform);
            hintPanel.anchorMin = new Vector2(0, 0);
            hintPanel.anchorMax = new Vector2(1, 0);
            hintPanel.pivot = new Vector2(0.5f, 0);
            hintPanel.anchoredPosition = Vector2.zero;
            hintPanel.sizeDelta = new Vector2(0, 60);
            hintPanel.gameObject.AddComponent<Image>().color = new Color(0.04f, 0.06f, 0.09f, 0.78f);
            var hlg = hintPanel.gameObject.AddComponent<VerticalLayoutGroup>();
            hlg.padding = new RectOffset(16, 16, 8, 8);
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = false;
            var hfit = hintPanel.gameObject.AddComponent<ContentSizeFitter>();
            hfit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var hintText = NewText("Podpowiedz", hintPanel, font, 16, FontStyle.Normal, new Color(0.9f, 0.92f, 0.95f), TextAnchor.MiddleCenter);

            var statusPanel = NewPanel("PanelStanu", canvasGo.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-12, -12), statusWidth,
                new Color(0.04f, 0.06f, 0.09f, 0.78f));
            var statusText = NewText("Stan", statusPanel, font, 15, FontStyle.Normal, new Color(0.93f, 0.94f, 0.96f), TextAnchor.UpperLeft);
            statusPanel.gameObject.SetActive(false);

            var mgr = new GameObject("DemoManager");
            var hud = mgr.AddComponent<DemoHud>();
            hud.title = title;
            hud.description = description;
            hud.sceneHint = hint;
            hud.controlsHint = controls;
            hud.descriptionPanel = panel.gameObject;
            hud.titleText = titleText;
            hud.descriptionText = descText;
            hud.hintText = hintText;
            hud.statusPanel = statusPanel.gameObject;
            hud.statusText = statusText;
            hud.labelsRoot = labels;
            hud.font = font;
            hud.Refresh();
            return hud;
        }

        static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        static RectTransform NewPanel(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, float width, Color bg)
        {
            var rt = NewRect(name, parent);
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(width, 100);
            rt.gameObject.AddComponent<Image>().color = bg;
            var vlg = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(14, 14, 10, 12);
            vlg.spacing = 6;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            var fit = rt.gameObject.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return rt;
        }

        static Text NewText(string name, Transform parent, Font font, int size, FontStyle style, Color color, TextAnchor align)
        {
            var rt = NewRect(name, parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = color;
            t.alignment = align;
            t.supportRichText = true;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

    }
}
