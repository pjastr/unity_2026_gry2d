using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Strefa-wyzwalacz (Collider2D z Is Trigger): wypisuje OnTriggerEnter2D / OnTriggerExit2D
    /// i zmienia kolor, gdy ktoś jest w środku. OnTriggerStay2D wywoływany jest w każdym kroku fizyki.
    /// </summary>
    public class TriggerZone2D : MonoBehaviour
    {
        public Color idleColor = new Color(1f, 0.9f, 0.2f, 0.25f);
        public Color activeColor = new Color(0.3f, 1f, 0.4f, 0.45f);
        int m_Inside;
        float m_StayTime;
        SpriteRenderer m_Sr;
        WorldLabel m_Label;

        void Awake()
        {
            m_Sr = GetComponent<SpriteRenderer>();
            m_Label = GetComponent<WorldLabel>();
            if (m_Sr != null) m_Sr.color = idleColor;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            m_Inside++;
            DemoHud.Log($"OnTriggerEnter2D: <b>{other.name}</b> wszedł do strefy");
            if (m_Sr != null) m_Sr.color = activeColor;
        }

        void OnTriggerStay2D(Collider2D other) => m_StayTime += Time.fixedDeltaTime;

        void OnTriggerExit2D(Collider2D other)
        {
            m_Inside = Mathf.Max(0, m_Inside - 1);
            DemoHud.Log($"OnTriggerExit2D: <b>{other.name}</b> opuścił strefę");
            if (m_Inside == 0 && m_Sr != null) m_Sr.color = idleColor;
        }

        void Update()
        {
            if (m_Label != null) m_Label.extra = $"w środku: {m_Inside}, Stay: {m_StayTime:0.0} s";
        }
    }
}
