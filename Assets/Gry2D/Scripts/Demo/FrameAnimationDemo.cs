using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Scena 05: animacja poklatkowa (frame-by-frame).
    /// Cztery postacie odtwarzają klipy animacji (Animation Clip z krzywą Sprite) przez Animator,
    /// piąta – te same klatki podmieniane w kodzie (SpriteFrameAnimator). Pasek klatek pokazuje, która klatka jest wyświetlana.
    /// </summary>
    public class FrameAnimationDemo : DemoActionBase
    {
        public Animator[] animators;
        public SpriteFrameAnimator codeAnimator;
        public SpriteRenderer[] filmstrip;
        public Transform frameMarker;

        ParamPanel m_Params;
        float m_Speed = 1f;
        bool m_Paused;

        void Start()
        {
            m_Params = new ParamPanel();
            m_Params.Add("Animator.speed (klipy)", () => m_Speed, v => { m_Speed = v; Apply(); }, 0.1f, 0f, 3f, v => v.ToString("0.0") + "×");
            m_Params.Add("FPS animacji w kodzie", () => codeAnimator.fps, v => codeAnimator.fps = v, 1f, 1f, 30f, v => v.ToString("0") + " kl./s");
            Apply();
        }

        public override void OnMainAction()
        {
            m_Paused = !m_Paused;
            Apply();
            codeAnimator.Playing = !m_Paused;
            DemoHud.Log(m_Paused ? "Pauza animacji" : "Wznowienie animacji");
        }

        void Apply()
        {
            foreach (var a in animators) if (a != null) a.speed = m_Paused ? 0f : m_Speed;
        }

        void Update()
        {
            m_Params.Update();
            int f = codeAnimator.Frame;
            if (frameMarker != null && filmstrip != null && f < filmstrip.Length && filmstrip[f] != null)
                frameMarker.position = filmstrip[f].transform.position;
            string clips = "";
            foreach (var a in animators)
            {
                if (a == null) continue;
                var clipInfo = a.GetCurrentAnimatorClipInfo(0);
                var st = a.GetCurrentAnimatorStateInfo(0);
                string clip = clipInfo.Length > 0 ? clipInfo[0].clip.name : "–";
                float fr = clipInfo.Length > 0 ? clipInfo[0].clip.frameRate : 0f;
                clips += $"\n{a.name}: klip <b>{clip}</b> ({fr:0} kl./s), czas {st.normalizedTime % 1f:0.00}";
            }
            DemoHud.SetStatus("1", m_Params.Describe() + "\n<b>Animator</b>" + clips +
                $"\n\n<b>Kod</b> (SpriteFrameAnimator): klatka {f + 1}/{codeAnimator.frames.Length}, co {1f / Mathf.Max(0.01f, codeAnimator.fps):0.000} s" +
                "\n<b>Spacja</b> – pauza / wznowienie");
        }
    }
}
