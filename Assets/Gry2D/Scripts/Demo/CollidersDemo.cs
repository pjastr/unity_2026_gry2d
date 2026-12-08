using System.Collections.Generic;
using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Scena 07: kształty Collider2D i materiały fizyczne (Physics Material 2D).
    /// Trzy pochylnie mają różne materiały: Lód (tarcie ≈ 0), Zwykły, Guma (duża sprężystość).
    /// Spacja zrzuca na każdą pochylnię bryłę o wybranym kształcie: Box, Circle, Capsule, Polygon.
    /// Wynikowe tarcie i sprężystość pary materiałów: domyślnie średnia (Friction Combine / Bounce Combine).
    /// </summary>
    public class CollidersDemo : DemoActionBase
    {
        public GameObject[] shapeSources;          // nieaktywne wzorce: Kwadrat (Box), Koło (Circle), Kapsuła (Capsule), Trójkąt (Polygon)
        public Transform[] dropPoints;
        public PhysicsMaterial2D normalMaterial;
        public PhysicsMaterial2D rubberMaterial;
        public PhysicsMaterial2D iceMaterial;
        public Collider2D[] rampColliders;
        public ColliderOutline2D outline;

        static readonly string[] k_Shapes = { "Box (Kwadrat)", "Circle (Koło)", "Capsule (Kapsuła)", "Polygon (Trójkąt)", "wszystkie po kolei" };
        int m_Shape = 4, m_Next;
        readonly List<GameObject> m_Spawned = new List<GameObject>();
        ParamPanel m_Params;
        float m_OrigFriction, m_OrigBounce;

        void Start()
        {
            foreach (var s in shapeSources) s.SetActive(false);
            m_OrigFriction = normalMaterial.friction;
            m_OrigBounce = rubberMaterial.bounciness;
            m_Params = new ParamPanel();
            m_Params.AddOptions("Kształt (Spacja)", () => m_Shape, v => m_Shape = v, k_Shapes);
            m_Params.Add("Friction – materiał Zwykły", () => normalMaterial.friction, v => { normalMaterial.friction = v; Refresh(); }, 0.05f, 0f, 1f, v => v.ToString("0.00"));
            m_Params.Add("Bounciness – materiał Guma", () => rubberMaterial.bounciness, v => { rubberMaterial.bounciness = v; Refresh(); }, 0.05f, 0f, 1f, v => v.ToString("0.00"));
            m_Params.AddOptions("Obrysy colliderów", () => outline.show ? 1 : 0, v => outline.show = v == 1, "ukryte", "widoczne");
        }

        public override void OnMainAction()
        {
            int idx = m_Shape < 4 ? m_Shape : (m_Next++ % 4);
            foreach (var p in dropPoints)
            {
                var go = Instantiate(shapeSources[idx], p.position, Quaternion.Euler(0, 0, Random.Range(0f, 30f)));
                go.name = shapeSources[idx].name;
                go.SetActive(true);
                m_Spawned.Add(go);
            }
            while (m_Spawned.Count > 36)
            {
                if (m_Spawned[0] != null) Destroy(m_Spawned[0]);
                m_Spawned.RemoveAt(0);
            }
        }

        /// <summary>Zmiana parametrów materiału działa po ponownym przypisaniu go do colliderów.</summary>
        void Refresh()
        {
            foreach (var c in rampColliders)
                if (c != null) c.sharedMaterial = c.sharedMaterial;
            foreach (var go in m_Spawned)
                if (go != null)
                    foreach (var c in go.GetComponentsInChildren<Collider2D>()) c.sharedMaterial = c.sharedMaterial;
        }

        void OnDestroy()
        {
            // materiały są zasobami projektu – przywracamy wartości z edytora
            if (normalMaterial != null) normalMaterial.friction = m_OrigFriction;
            if (rubberMaterial != null) rubberMaterial.bounciness = m_OrigBounce;
        }

        void Update()
        {
            m_Params.Update();
            DemoHud.SetStatus("1", m_Params.Describe() +
                $"\nMateriały pochylni: <b>Lód</b> (Friction {iceMaterial.friction:0.00}), <b>Zwykły</b> ({normalMaterial.friction:0.00}), <b>Guma</b> (Bounciness {rubberMaterial.bounciness:0.00})" +
                "\nBryły mają materiał Zwykły – wynik to średnia wartości obu materiałów." +
                "\nPodłoże to <b>Edge Collider 2D</b> (łamana bez wnętrza)." +
                "\nObrysy: zielony – Static, niebieski – Dynamic" +
                "\n<b>Spacja</b> – zrzuć bryły");
        }
    }
}
