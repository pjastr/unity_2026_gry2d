using System.Collections.Generic;
using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Scena 06: Rigidbody2D – typy ciał i najważniejsze ustawienia.
    ///  • Static – nie porusza się (podłoże), Kinematic – porusza się z kodu (MovePosition), nie reaguje na siły,
    ///    Dynamic – pełna symulacja: grawitacja, siły, zderzenia.
    ///  • Spacja – zrzuć skrzynie, LPM – wystrzel szybki pocisk w cienką ścianę
    ///    (Collision Detection = Discrete → pocisk może „przeskoczyć” ścianę między krokami fizyki, Continuous – nie).
    /// </summary>
    public class RigidbodyDemo : DemoActionBase
    {
        public GameObject cratePrefabSource;     // wzorzec skrzyni (nieaktywny obiekt w scenie)
        public Transform[] dropPoints;
        public GameObject bulletSource;
        public Transform gunPoint;
        public Rigidbody2D dynamicBlock;
        public Transform thinWall;

        readonly List<Rigidbody2D> m_Crates = new List<Rigidbody2D>();
        ParamPanel m_Params;
        float m_Gravity = 1f, m_Mass = 1f, m_Damping = 0f, m_BulletSpeed = 60f;
        int m_Detection, m_Interp;
        int m_Hits, m_Tunnels;

        void Start()
        {
            m_Params = new ParamPanel();
            m_Params.Add("Gravity Scale (skrzynie)", () => m_Gravity, v => { m_Gravity = v; ApplyAll(); }, 0.25f, 0f, 3f, v => v.ToString("0.00"));
            m_Params.Add("Mass (nowe skrzynie)", () => m_Mass, v => m_Mass = v, 0.5f, 0.5f, 20f, v => v.ToString("0.0") + " kg");
            m_Params.Add("Linear Damping (skrzynie)", () => m_Damping, v => { m_Damping = v; ApplyAll(); }, 0.5f, 0f, 10f, v => v.ToString("0.0"));
            m_Params.AddOptions("Collision Detection (pocisk)", () => m_Detection, v => m_Detection = v, "Discrete", "Continuous");
            m_Params.AddOptions("Interpolate (pocisk)", () => m_Interp, v => m_Interp = v, "None", "Interpolate", "Extrapolate");
            m_Params.Add("Prędkość pocisku", () => m_BulletSpeed, v => m_BulletSpeed = v, 5f, 10f, 150f, v => v.ToString("0") + " j/s");
            cratePrefabSource.SetActive(false);
            bulletSource.SetActive(false);
        }

        public override void OnMainAction()
        {
            foreach (var p in dropPoints)
            {
                var go = Instantiate(cratePrefabSource, p.position + new Vector3(Random.Range(-0.3f, 0.3f), 0f, 0f), Quaternion.Euler(0, 0, Random.Range(-20f, 20f)));
                go.name = "Skrzynia";
                go.SetActive(true);
                var rb = go.GetComponent<Rigidbody2D>();
                rb.mass = m_Mass;
                m_Crates.Add(rb);
            }
            ApplyAll();
            // usuwamy najstarsze, żeby scena się nie zapchała
            while (m_Crates.Count > 45)
            {
                if (m_Crates[0] != null) Destroy(m_Crates[0].gameObject);
                m_Crates.RemoveAt(0);
            }
        }

        public override void OnSecondaryAction()
        {
            var go = Instantiate(bulletSource, gunPoint.position, Quaternion.identity);
            go.name = "Pocisk";
            go.SetActive(true);
            var rb = go.GetComponent<Rigidbody2D>();
            rb.collisionDetectionMode = m_Detection == 0 ? CollisionDetectionMode2D.Discrete : CollisionDetectionMode2D.Continuous;
            rb.interpolation = (RigidbodyInterpolation2D)m_Interp;
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.right * m_BulletSpeed;
            var b = go.AddComponent<BulletProbe>();
            b.owner = this;
            Destroy(go, 3f);
        }

        void ApplyAll()
        {
            m_Crates.RemoveAll(c => c == null);
            foreach (var rb in m_Crates)
            {
                rb.gravityScale = m_Gravity;
                rb.linearDamping = m_Damping;
            }
        }

        internal void Report(bool hit, float speed, CollisionDetectionMode2D mode)
        {
            if (hit) m_Hits++; else m_Tunnels++;
            DemoHud.Log(hit ? $"Pocisk {speed:0} j/s ({mode}) – <b>trafił</b> w ścianę"
                            : $"Pocisk {speed:0} j/s ({mode}) – <color=#ff8080><b>przeleciał przez ścianę</b></color> (tunelowanie)");
        }

        void Update()
        {
            m_Params.Update();
            int sleeping = 0;
            m_Crates.RemoveAll(c => c == null);
            foreach (var rb in m_Crates) if (rb.IsSleeping()) sleeping++;
            float stepDist = m_BulletSpeed * Time.fixedDeltaTime;
            DemoHud.SetStatus("1", m_Params.Describe() +
                $"\nSkrzynie: {m_Crates.Count} (uśpione – Sleeping: {sleeping})" +
                $"\nBlok Dynamic: v = {dynamicBlock.linearVelocity.magnitude:0.00} j/s, masa {dynamicBlock.mass:0.0} kg" +
                $"\nPocisk przesuwa się o {stepDist:0.00} j na krok fizyki ({1f / Time.fixedDeltaTime:0} Hz); ściana ma 0,1 j grubości" +
                $"\nTrafienia: {m_Hits}, przeloty: {m_Tunnels}" +
                "\n<b>Spacja</b> – skrzynie   <b>LPM</b> – pocisk");
        }
    }
}
