using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace Gry2D.EditorTools
{
    /// <summary>
    /// Automatyczne sprawdzanie ćwiczeń z Przewodnika: dla każdej lekcji lista warunków
    /// dotyczących obiektu ćwiczenia (np. „Moj_gracz”) w otwartej scenie.
    /// </summary>
    public static class LessonChecks
    {
        public class Check
        {
            public string label;
            public Func<GameObject, bool> test;
            public Check(string label, Func<GameObject, bool> test) { this.label = label; this.test = test; }
        }

        public struct Result
        {
            public string label;
            public bool ok;
        }

        // ---------------------------------------------------------------- narzędzia

        public static GameObject FindInScene(string name)
        {
            var scene = SceneManager.GetActiveScene();
            if (!scene.IsValid()) return null;
            foreach (var root in scene.GetRootGameObjects())
                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                    if (t.name == name) return t.gameObject;
            return null;
        }

        static T Get<T>(GameObject g) where T : Component => g != null ? g.GetComponent<T>() : null;
        static bool Has<T>(GameObject g) where T : Component => Get<T>(g) != null;

        static PhysicsMaterial2D Material(GameObject g)
        {
            var c = Get<Collider2D>(g);
            if (c != null && c.sharedMaterial != null) return c.sharedMaterial;
            var rb = Get<Rigidbody2D>(g);
            return rb != null ? rb.sharedMaterial : null;
        }

        static bool HasMethod(GameObject g, string method)
        {
            foreach (var mb in g.GetComponents<MonoBehaviour>())
            {
                if (mb == null) continue;
                var m = mb.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (m != null) return true;
            }
            return false;
        }

        static bool ClipHasSpriteCurve(AnimationClip clip)
        {
            if (clip == null) return false;
            return AnimationUtility.GetObjectReferenceCurveBindings(clip).Any(b => b.propertyName == "m_Sprite");
        }

        static bool ControllerHasParam(GameObject g, string name, AnimatorControllerParameterType type)
        {
            var ac = Get<Animator>(g)?.runtimeAnimatorController as AnimatorController;
            return ac != null && ac.parameters.Any(p => p.name == name && p.type == type);
        }

        static bool ControllerHasStates(GameObject g, params string[] names)
        {
            var ac = Get<Animator>(g)?.runtimeAnimatorController as AnimatorController;
            if (ac == null || ac.layers.Length == 0) return false;
            var states = ac.layers[0].stateMachine.states.Select(s => s.state.name).ToList();
            return names.All(states.Contains);
        }

        static int TileCount(Tilemap tm)
        {
            if (tm == null) return 0;
            int n = 0;
            var b = tm.cellBounds;
            for (int x = b.xMin; x < b.xMax; x++)
                for (int y = b.yMin; y < b.yMax; y++)
                    if (tm.HasTile(new Vector3Int(x, y, 0))) n++;
            return n;
        }

        static Camera MainCamera()
        {
            var go = FindInScene("Main Camera");
            return go != null ? go.GetComponent<Camera>() : null;
        }

        // ---------------------------------------------------------------- warunki dla lekcji

        public static List<Check> For(int lesson)
        {
            var c = new List<Check>();
            switch (lesson)
            {
                case 0:
                    c.Add(new Check("Sprite Renderer ze sprite'em", g => Get<SpriteRenderer>(g)?.sprite != null));
                    c.Add(new Check("Rigidbody 2D z Gravity Scale = 0", g => Get<Rigidbody2D>(g) != null && Mathf.Approximately(Get<Rigidbody2D>(g).gravityScale, 0f)));
                    c.Add(new Check("Freeze Rotation Z", g => Get<Rigidbody2D>(g) != null && Get<Rigidbody2D>(g).freezeRotation));
                    c.Add(new Check("Collider 2D", g => Has<Collider2D>(g)));
                    c.Add(new Check("skrypt TopDownController2D", g => Has<TopDownController2D>(g)));
                    break;
                case 1:
                    c.Add(new Check("Sprite Renderer ze sprite'em", g => Get<SpriteRenderer>(g)?.sprite != null));
                    c.Add(new Check("sprite ma ramkę 9-slice (Border w Sprite Editor)", g => Get<SpriteRenderer>(g)?.sprite != null && Get<SpriteRenderer>(g).sprite.border.sqrMagnitude > 0f));
                    c.Add(new Check("Draw Mode = Sliced", g => Get<SpriteRenderer>(g)?.drawMode == SpriteDrawMode.Sliced));
                    c.Add(new Check("szerokość (Size X) ≥ 3", g => Get<SpriteRenderer>(g) != null && Get<SpriteRenderer>(g).size.x >= 3f));
                    break;
                case 2:
                    c.Add(new Check("Sprite Renderer ze sprite'em", g => Get<SpriteRenderer>(g)?.sprite != null));
                    c.Add(new Check("pivot sprite'a u podstawy (y < 25% wysokości)", g =>
                    {
                        var s = Get<SpriteRenderer>(g)?.sprite;
                        return s != null && s.pivot.y < s.rect.height * 0.25f;
                    }));
                    c.Add(new Check("Sorting Layer = Obiekty", g => Get<SpriteRenderer>(g)?.sortingLayerName == Warstwy.SortObiekty));
                    c.Add(new Check("Sprite Sort Point = Pivot", g => Get<SpriteRenderer>(g)?.spriteSortPoint == SpriteSortPoint.Pivot));
                    break;
                case 3:
                    c.Add(new Check("Sprite Renderer ze sprite'em", g => Get<SpriteRenderer>(g)?.sprite != null));
                    c.Add(new Check("Pixels Per Unit sprite'a = 16", g => Get<SpriteRenderer>(g)?.sprite != null && Mathf.Approximately(Get<SpriteRenderer>(g).sprite.pixelsPerUnit, 16f)));
                    c.Add(new Check("Filter Mode tekstury = Point", g => Get<SpriteRenderer>(g)?.sprite != null && Get<SpriteRenderer>(g).sprite.texture.filterMode == FilterMode.Point));
                    c.Add(new Check("Main Camera: Projection = Orthographic", g => MainCamera() != null && MainCamera().orthographic));
                    break;
                case 4:
                    c.Add(new Check("Sprite Renderer", g => Has<SpriteRenderer>(g)));
                    c.Add(new Check("Animator z kontrolerem (Controller)", g => Get<Animator>(g)?.runtimeAnimatorController != null));
                    c.Add(new Check("kontroler ma klip z krzywą Sprite (animacja klatkowa)", g =>
                    {
                        var ctrl = Get<Animator>(g)?.runtimeAnimatorController;
                        return ctrl != null && ctrl.animationClips.Any(ClipHasSpriteCurve);
                    }));
                    break;
                case 5:
                    c.Add(new Check("Rigidbody 2D typu Dynamic", g => Get<Rigidbody2D>(g)?.bodyType == RigidbodyType2D.Dynamic));
                    c.Add(new Check("Collision Detection = Continuous", g => Get<Rigidbody2D>(g)?.collisionDetectionMode == CollisionDetectionMode2D.Continuous));
                    c.Add(new Check("Interpolate = Interpolate", g => Get<Rigidbody2D>(g)?.interpolation == RigidbodyInterpolation2D.Interpolate));
                    c.Add(new Check("Circle Collider 2D", g => Has<CircleCollider2D>(g)));
                    break;
                case 6:
                    c.Add(new Check("Rigidbody 2D typu Dynamic", g => Get<Rigidbody2D>(g)?.bodyType == RigidbodyType2D.Dynamic));
                    c.Add(new Check("Circle Collider 2D", g => Has<CircleCollider2D>(g)));
                    c.Add(new Check("Physics Material 2D (na colliderze lub Rigidbody)", g => Material(g) != null));
                    c.Add(new Check("Bounciness materiału ≥ 0,7", g => Material(g) != null && Material(g).bounciness >= 0.7f));
                    break;
                case 7:
                    c.Add(new Check("Collider 2D z Is Trigger", g => Get<Collider2D>(g) != null && Get<Collider2D>(g).isTrigger));
                    c.Add(new Check("Layer = Znajdzki", g => g.layer == Warstwy.Znajdzki));
                    c.Add(new Check("skrypt z metodą OnTriggerEnter2D (np. Coin2D)", g => HasMethod(g, "OnTriggerEnter2D")));
                    c.Add(new Check("Sprite Renderer ze sprite'em", g => Get<SpriteRenderer>(g)?.sprite != null));
                    break;
                case 8:
                    c.Add(new Check("Sprite Renderer ze sprite'em", g => Get<SpriteRenderer>(g)?.sprite != null));
                    c.Add(new Check("Rigidbody 2D Dynamic z Freeze Rotation Z", g => Get<Rigidbody2D>(g)?.bodyType == RigidbodyType2D.Dynamic && Get<Rigidbody2D>(g).freezeRotation));
                    c.Add(new Check("Capsule lub Box Collider 2D", g => Has<CapsuleCollider2D>(g) || Has<BoxCollider2D>(g)));
                    c.Add(new Check("materiał bez tarcia (Friction = 0)", g => Material(g) != null && Material(g).friction <= 0.01f));
                    c.Add(new Check("Layer = Gracz", g => g.layer == Warstwy.Gracz));
                    c.Add(new Check("skrypt PlayerController2D", g => Has<PlayerController2D>(g)));
                    break;
                case 9:
                    c.Add(new Check("skrypt PlayerController2D", g => Has<PlayerController2D>(g)));
                    c.Add(new Check("Coyote Time > 0", g => Get<PlayerController2D>(g)?.coyoteTime > 0f));
                    c.Add(new Check("Jump Buffer > 0", g => Get<PlayerController2D>(g)?.jumpBuffer > 0f));
                    c.Add(new Check("Variable Jump ✓", g => Get<PlayerController2D>(g)?.variableJump == true));
                    c.Add(new Check("Fall Gravity Multiplier > 1", g => Get<PlayerController2D>(g)?.fallGravityMultiplier > 1f));
                    break;
                case 10:
                    c.Add(new Check("Animator z własnym kontrolerem (nie Gracz.controller)", g =>
                    {
                        var ctrl = Get<Animator>(g)?.runtimeAnimatorController;
                        return ctrl != null && AssetDatabase.GetAssetPath(ctrl) != AssetFactory.AnimDir + "/Gracz.controller";
                    }));
                    c.Add(new Check("parametr isMoving (Bool)", g => ControllerHasParam(g, "isMoving", AnimatorControllerParameterType.Bool)));
                    c.Add(new Check("parametr vspeed (Float)", g => ControllerHasParam(g, "vspeed", AnimatorControllerParameterType.Float)));
                    c.Add(new Check("parametr grounded (Bool)", g => ControllerHasParam(g, "grounded", AnimatorControllerParameterType.Bool)));
                    c.Add(new Check("parametr jump (Trigger)", g => ControllerHasParam(g, "jump", AnimatorControllerParameterType.Trigger)));
                    c.Add(new Check("stany Idle, Walk, Jump, Fall", g => ControllerHasStates(g, "Idle", "Walk", "Jump", "Fall")));
                    break;
                case 11:
                    c.Add(new Check("Tilemap (dziecko obiektu z komponentem Grid)", g => Has<Tilemap>(g) && g.GetComponentInParent<Grid>() != null));
                    c.Add(new Check("co najmniej 10 kafelków", g => TileCount(Get<Tilemap>(g)) >= 10));
                    c.Add(new Check("Tilemap Collider 2D z Composite Operation = Merge", g => Get<TilemapCollider2D>(g)?.compositeOperation == Collider2D.CompositeOperation.Merge));
                    c.Add(new Check("Composite Collider 2D", g => Has<CompositeCollider2D>(g)));
                    c.Add(new Check("Rigidbody 2D typu Static", g => Get<Rigidbody2D>(g)?.bodyType == RigidbodyType2D.Static));
                    break;
                case 12:
                    c.Add(new Check("Sprite Renderer ze sprite'em", g => Get<SpriteRenderer>(g)?.sprite != null));
                    c.Add(new Check("Sorting Layer = Tlo", g => Get<SpriteRenderer>(g)?.sortingLayerName == Warstwy.SortTlo));
                    c.Add(new Check("Parallax2D z 0 < Factor X < 1", g => Get<Parallax2D>(g) != null && Get<Parallax2D>(g).factorX > 0f && Get<Parallax2D>(g).factorX < 1f));
                    c.Add(new Check("Main Camera ma CameraFollow2D z celem (Target)", g => MainCamera()?.GetComponent<CameraFollow2D>()?.target != null));
                    break;
                case 13:
                    c.Add(new Check("Rigidbody 2D z Freeze Rotation Z", g => Get<Rigidbody2D>(g) != null && Get<Rigidbody2D>(g).freezeRotation));
                    c.Add(new Check("Collider 2D", g => Has<Collider2D>(g)));
                    c.Add(new Check("Layer = Przeciwnicy", g => g.layer == Warstwy.Przeciwnicy));
                    c.Add(new Check("skrypt PatrolEnemy2D", g => Has<PatrolEnemy2D>(g)));
                    c.Add(new Check("Ground Mask zawiera warstwę Teren", g => Get<PatrolEnemy2D>(g) != null && (Get<PatrolEnemy2D>(g).groundMask.value & (1 << Warstwy.Teren)) != 0));
                    break;
                case 14:
                    c.Add(new Check("Collider 2D z Is Trigger", g => Get<Collider2D>(g) != null && Get<Collider2D>(g).isTrigger));
                    c.Add(new Check("skrypt GoalFlag2D", g => Has<GoalFlag2D>(g)));
                    c.Add(new Check("Sprite Renderer ze sprite'em", g => Get<SpriteRenderer>(g)?.sprite != null));
                    break;
            }
            return c;
        }

        /// <summary>Sprawdza obiekt ćwiczenia bieżącej lekcji. Pierwszy wynik: czy obiekt istnieje.</summary>
        public static List<Result> Run(int lesson)
        {
            var l = Lessons.All[lesson];
            var res = new List<Result>();
            var go = FindInScene(l.exerciseObject);
            res.Add(new Result { label = $"obiekt „{l.exerciseObject}” w scenie", ok = go != null });
            foreach (var ch in For(lesson))
            {
                bool ok = false;
                if (go != null)
                {
                    try { ok = ch.test(go); }
                    catch (Exception) { ok = false; }
                }
                res.Add(new Result { label = ch.label, ok = ok });
            }
            return res;
        }
    }
}
