using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Gry2D.EditorTools
{
    /// <summary>
    /// Okno „Gry 2D > Przewodnik krok po kroku”: lista lekcji, a dla wybranej – opis, najważniejszy kod,
    /// instrukcja „zrób sam w edytorze” z polami do odhaczania, podpowiedzi odsłaniane po kolei,
    /// ćwiczenie z automatycznym sprawdzeniem obiektu ćwiczenia (np. Moj_gracz) i przyciski: otwórz scenę, Play, pokaż wzór.
    /// </summary>
    public class GuideWindow : EditorWindow
    {
        int m_Selected;
        Vector2 m_ListScroll, m_Scroll;
        GUIStyle m_Wrap, m_Title, m_Code, m_Box, m_StepDone, m_Ok, m_Bad;
        Font m_Mono;
        List<LessonChecks.Result> m_Results;
        int m_ResultsFor = -1;

        [MenuItem("Gry 2D/Przewodnik krok po kroku", priority = -10)]
        public static void ShowWindow()
        {
            var w = GetWindow<GuideWindow>("Gry 2D – przewodnik");
            w.minSize = new Vector2(780, 480);
            w.SelectCurrentScene();
        }

        void OnEnable()
        {
            EditorSceneManager.activeSceneChangedInEditMode -= OnSceneChanged;
            EditorSceneManager.activeSceneChangedInEditMode += OnSceneChanged;
            SelectCurrentScene();
        }

        void OnDisable() => EditorSceneManager.activeSceneChangedInEditMode -= OnSceneChanged;

        void OnSceneChanged(Scene a, Scene b)
        {
            SelectCurrentScene();
            m_Results = null;
            Repaint();
        }

        void SelectCurrentScene()
        {
            int idx = Lessons.IndexOf(SceneManager.GetActiveScene().name);
            if (idx >= 0) m_Selected = idx;
        }

        void InitStyles()
        {
            if (m_Wrap != null) return;
            m_Wrap = new GUIStyle(EditorStyles.label) { wordWrap = true, richText = true, fontSize = 12 };
            m_Title = new GUIStyle(EditorStyles.boldLabel) { fontSize = 15, wordWrap = true };
            m_Box = new GUIStyle(EditorStyles.helpBox) { padding = new RectOffset(10, 10, 8, 8), richText = true, wordWrap = true, fontSize = 12 };
            m_StepDone = new GUIStyle(m_Wrap);
            m_StepDone.normal.textColor = new Color(0.45f, 0.75f, 0.45f);
            m_Ok = new GUIStyle(m_Wrap);
            m_Ok.normal.textColor = new Color(0.35f, 0.8f, 0.4f);
            m_Bad = new GUIStyle(m_Wrap);
            m_Bad.normal.textColor = new Color(0.95f, 0.45f, 0.4f);
            m_Mono = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Cascadia Mono", "Courier New", "Menlo", "DejaVu Sans Mono" }, 12);
            m_Code = new GUIStyle(EditorStyles.textArea) { wordWrap = false, richText = false, fontSize = 12, font = m_Mono, padding = new RectOffset(8, 8, 6, 6) };
        }

        static string StepKey(int lesson, int step) => $"Gry2D.Lesson{lesson}.Step{step}";
        static string HintKey(int lesson) => $"Gry2D.Lesson{lesson}.Hints";
        static string PassKey(int lesson) => $"Gry2D.Lesson{lesson}.Passed";

        static int DoneCount(int li)
        {
            var l = Lessons.All[li];
            int n = 0;
            for (int i = 0; i < l.steps.Length; i++)
                if (EditorPrefs.GetBool(StepKey(li, i), false)) n++;
            return n;
        }

        void OnGUI()
        {
            InitStyles();
            using (new EditorGUILayout.HorizontalScope())
            {
                DrawList();
                DrawLesson();
            }
        }

        void DrawList()
        {
            using (new EditorGUILayout.VerticalScope(GUILayout.Width(250)))
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.LabelField("Lekcje", EditorStyles.boldLabel);
                m_ListScroll = EditorGUILayout.BeginScrollView(m_ListScroll);
                for (int i = 0; i < Lessons.All.Length; i++)
                {
                    var l = Lessons.All[i];
                    bool passed = EditorPrefs.GetBool(PassKey(i), false);
                    int done = DoneCount(i);
                    string mark = passed ? "✔ " : done > 0 ? "◐ " : "   ";
                    var style = new GUIStyle(i == m_Selected ? EditorStyles.helpBox : EditorStyles.label) { wordWrap = true, fontSize = 11 };
                    if (GUILayout.Button(mark + l.title, style))
                    {
                        m_Selected = i;
                        m_Scroll = Vector2.zero;
                        m_Results = null;
                        GUI.FocusControl(null);
                    }
                }
                EditorGUILayout.EndScrollView();
                EditorGUILayout.Space(4);
                if (GUILayout.Button("Generuj wszystkie sceny"))
                    EditorApplication.delayCall += SceneBuilder.GenerateAllMenu;
                if (GUILayout.Button("Wyczyść postęp (odhaczenia)"))
                {
                    for (int li = 0; li < Lessons.All.Length; li++)
                    {
                        for (int s = 0; s < Lessons.All[li].steps.Length; s++)
                            EditorPrefs.DeleteKey(StepKey(li, s));
                        EditorPrefs.DeleteKey(HintKey(li));
                        EditorPrefs.DeleteKey(PassKey(li));
                    }
                }
                EditorGUILayout.Space(4);
            }
        }

        void DrawLesson()
        {
            var l = Lessons.All[m_Selected];
            bool sceneOpen = SceneManager.GetActiveScene().name == l.scene;
            using (new EditorGUILayout.VerticalScope())
            {
                m_Scroll = EditorGUILayout.BeginScrollView(m_Scroll);
                EditorGUILayout.Space(6);
                EditorGUILayout.LabelField(l.title, m_Title);
                EditorGUILayout.Space(2);

                using (new EditorGUILayout.HorizontalScope())
                {
                    GUI.enabled = !EditorApplication.isPlaying;
                    if (GUILayout.Button(sceneOpen ? "Scena otwarta ✔" : "Otwórz scenę", GUILayout.Height(24)))
                    {
                        var lesson = l;
                        EditorApplication.delayCall += () => OpenScene(lesson, false);
                    }
                    if (GUILayout.Button("▶ Otwórz i Play", GUILayout.Height(24)))
                    {
                        var lesson = l;
                        EditorApplication.delayCall += () => OpenScene(lesson, true);
                    }
                    GUI.enabled = sceneOpen;
                    if (GUILayout.Button(new GUIContent("Pokaż wzór w scenie", "Zaznacza gotowy obiekt (" + l.solutionObject + ") i pokazuje go w oknie Scene"), GUILayout.Height(24)))
                        Select(l.solutionObject);
                    GUI.enabled = true;
                }
                if (!sceneOpen)
                    EditorGUILayout.HelpBox("Otwórz scenę tej lekcji, aby tworzyć i sprawdzać obiekt ćwiczenia.", MessageType.Info);

                // --- opis ---
                EditorGUILayout.Space(6);
                EditorGUILayout.LabelField(l.summary, m_Box);

                // --- kod ---
                EditorGUILayout.Space(4);
                EditorGUILayout.LabelField("Najważniejszy kod", EditorStyles.boldLabel);
                float codeHeight = m_Code.CalcHeight(new GUIContent(l.code), 2000f) + 6f;
                EditorGUILayout.SelectableLabel(l.code, m_Code, GUILayout.Height(codeHeight));

                // --- krok po kroku ---
                EditorGUILayout.Space(6);
                EditorGUILayout.LabelField($"Krok po kroku w edytorze ({DoneCount(m_Selected)}/{l.steps.Length})", EditorStyles.boldLabel);
                for (int i = 0; i < l.steps.Length; i++)
                {
                    string key = StepKey(m_Selected, i);
                    bool done = EditorPrefs.GetBool(key, false);
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        bool nd = EditorGUILayout.Toggle(done, GUILayout.Width(18));
                        if (nd != done) EditorPrefs.SetBool(key, nd);
                        EditorGUILayout.LabelField($"{i + 1}. {l.steps[i]}", done ? m_StepDone : m_Wrap);
                    }
                }

                // --- ćwiczenie i sprawdzenie ---
                EditorGUILayout.Space(6);
                EditorGUILayout.LabelField("Ćwiczenie", EditorStyles.boldLabel);
                EditorGUILayout.LabelField(l.exercise, m_Box);
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUI.enabled = sceneOpen && !EditorApplication.isPlaying;
                    bool exists = sceneOpen && LessonChecks.FindInScene(l.exerciseObject) != null;
                    if (GUILayout.Button(exists ? "Zaznacz " + l.exerciseObject : "Utwórz obiekt ćwiczenia", GUILayout.Height(24)))
                    {
                        if (exists) Select(l.exerciseObject);
                        else CreateExerciseObject(l);
                    }
                    GUI.enabled = sceneOpen;
                    if (GUILayout.Button("Sprawdź", GUILayout.Height(24), GUILayout.Width(110)))
                    {
                        m_Results = LessonChecks.Run(m_Selected);
                        m_ResultsFor = m_Selected;
                        bool all = m_Results.TrueForAll(r => r.ok);
                        if (all) EditorPrefs.SetBool(PassKey(m_Selected), true);
                    }
                    GUI.enabled = true;
                }
                if (m_Results != null && m_ResultsFor == m_Selected)
                {
                    int ok = m_Results.FindAll(r => r.ok).Count;
                    foreach (var r in m_Results)
                        EditorGUILayout.LabelField((r.ok ? "✔ " : "✘ ") + r.label, r.ok ? m_Ok : m_Bad);
                    if (ok == m_Results.Count)
                        EditorGUILayout.HelpBox("Wszystko się zgadza – ćwiczenie zaliczone. Uruchom Play i sprawdź działanie.", MessageType.Info);
                    else
                        EditorGUILayout.HelpBox($"Spełnione warunki: {ok}/{m_Results.Count}. Porównaj z gotowym obiektem („Pokaż wzór w scenie”).", MessageType.Warning);
                }

                // --- podpowiedzi ---
                EditorGUILayout.Space(6);
                int shown = EditorPrefs.GetInt(HintKey(m_Selected), 0);
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField($"Podpowiedzi ({shown}/{l.hints.Length})", EditorStyles.boldLabel);
                    GUI.enabled = shown < l.hints.Length;
                    if (GUILayout.Button("Pokaż następną podpowiedź", GUILayout.Width(190)))
                        EditorPrefs.SetInt(HintKey(m_Selected), shown + 1);
                    GUI.enabled = shown > 0;
                    if (GUILayout.Button("Ukryj", GUILayout.Width(60)))
                        EditorPrefs.SetInt(HintKey(m_Selected), 0);
                    GUI.enabled = true;
                }
                for (int i = 0; i < Mathf.Min(shown, l.hints.Length); i++)
                    EditorGUILayout.HelpBox(l.hints[i], MessageType.Info);

                // --- nawigacja ---
                EditorGUILayout.Space(8);
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUI.enabled = m_Selected > 0;
                    if (GUILayout.Button("◀ Poprzednia lekcja", GUILayout.Height(24)))
                    {
                        m_Selected--;
                        m_Scroll = Vector2.zero;
                        m_Results = null;
                    }
                    GUI.enabled = m_Selected < Lessons.All.Length - 1;
                    if (GUILayout.Button("Następna lekcja ▶", GUILayout.Height(24)))
                    {
                        m_Selected++;
                        m_Scroll = Vector2.zero;
                        m_Results = null;
                    }
                    GUI.enabled = true;
                }
                EditorGUILayout.Space(8);
                EditorGUILayout.EndScrollView();
            }
        }

        static void OpenScene(Lesson l, bool play)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string path = SceneBuilder.ScenePath(l.scene);
            if (!System.IO.File.Exists(path))
            {
                int idx = Lessons.IndexOf(l.scene);
                SceneBuilder.GenerateScene(SceneBuilder.Scenes[idx]);
                SceneBuilder.UpdateBuildSettings();
            }
            EditorSceneManager.OpenScene(path);
            if (play) EditorApplication.isPlaying = true;
        }

        static void Select(string name)
        {
            var go = LessonChecks.FindInScene(name);
            if (go == null)
            {
                Debug.LogWarning("[Gry2D] Nie znaleziono w scenie obiektu " + name);
                return;
            }
            Selection.activeGameObject = go;
            EditorGUIUtility.PingObject(go);
            if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.FrameSelected();
        }

        static void CreateExerciseObject(Lesson l)
        {
            GameObject go;
            if (l.exerciseObject == "Moja_tilemapa")
            {
                // jak menu GameObject > 2D Object > Tilemap > Rectangular: Grid + Tilemap z Tilemap Renderer
                var gridGo = new GameObject("Moj_Grid", typeof(Grid));
                Undo.RegisterCreatedObjectUndo(gridGo, "Utwórz Moj_Grid");
                go = new GameObject(l.exerciseObject, typeof(UnityEngine.Tilemaps.Tilemap), typeof(UnityEngine.Tilemaps.TilemapRenderer));
                go.transform.SetParent(gridGo.transform, false);
                var tr = go.GetComponent<UnityEngine.Tilemaps.TilemapRenderer>();
                tr.sharedMaterial = AssetFactory.SpriteMaterial;
                tr.sortingLayerName = Warstwy.SortTeren;
                tr.sortingOrder = 2;
            }
            else
                go = new GameObject(l.exerciseObject);
            go.transform.position = l.exerciseSpot;
            Undo.RegisterCreatedObjectUndo(go, "Utwórz " + l.exerciseObject);
            EditorSceneManager.MarkSceneDirty(go.scene);
            Selection.activeGameObject = go;
            if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.FrameSelected();
            Debug.Log($"[Gry2D] Utworzono pusty obiekt {l.exerciseObject} – dodaj komponenty według instrukcji (Add Component w Inspectorze).");
        }

        void OnInspectorUpdate() => Repaint();
    }
}
