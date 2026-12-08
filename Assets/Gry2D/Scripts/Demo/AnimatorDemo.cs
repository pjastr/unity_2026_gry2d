using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Scena 11: Animator postaci (case_2d): stany Idle, Walk, Jump, Fall i parametry
    /// isMoving (Bool), vspeed (Float), grounded (Bool), jump (Trigger) ustawiane przez PlayerController2D.
    /// Panel pokazuje bieżący stan, wartości parametrów i dziennik przejść.
    /// </summary>
    public class AnimatorDemo : MonoBehaviour
    {
        public Animator animator;
        static readonly string[] k_States = { "Idle", "Walk", "Jump", "Fall" };
        string m_Prev = "";
        ParamPanel m_Params;

        void Start()
        {
            m_Params = new ParamPanel { requireShift = true };
            m_Params.Add("Animator.speed", () => animator.speed, v => animator.speed = v, 0.1f, 0.1f, 3f, v => v.ToString("0.0") + "×");
        }

        string CurrentState()
        {
            var st = animator.GetCurrentAnimatorStateInfo(0);
            foreach (var s in k_States)
                if (st.IsName(s)) return s;
            return "?";
        }

        void Update()
        {
            m_Params.Update();
            string state = CurrentState();
            bool moving = animator.GetBool("isMoving");
            bool grounded = animator.GetBool("grounded");
            float vs = animator.GetFloat("vspeed");
            if (state != m_Prev)
            {
                if (m_Prev != "")
                    DemoHud.Log($"{m_Prev} → <b>{state}</b>  (isMoving={moving}, grounded={grounded}, vspeed={vs:0.0})");
                m_Prev = state;
            }
            string row = "";
            foreach (var s in k_States)
                row += s == state ? $"<color=#7CFC7C><b>[{s}]</b></color> " : s + " ";
            DemoHud.SetStatus("1", m_Params.Describe() +
                $"\nStan: {row}" +
                $"\n<b>Parametry</b>\n  isMoving (Bool) = {moving}\n  grounded (Bool) = {grounded}\n  vspeed (Float) = {vs:0.00}\n  jump (Trigger) – ustawiany przy skoku" +
                "\n<b>Przejścia</b> (Has Exit Time = wył., Duration = 0)" +
                "\n  Idle → Walk: isMoving = true   Walk → Idle: isMoving = false" +
                "\n  Any State → Jump: jump   Jump → Fall: vspeed < 0" +
                "\n  Idle/Walk → Fall: grounded = false i vspeed < -1   Fall → Idle: grounded = true");
        }
    }
}
