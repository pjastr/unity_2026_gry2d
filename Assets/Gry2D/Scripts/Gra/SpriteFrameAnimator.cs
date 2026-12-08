using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Animacja poklatkowa w kodzie: co 1/fps sekundy podmienia SpriteRenderer.sprite na kolejną klatkę.
    /// To samo robi klip animacji (Animation Clip) z krzywą „Sprite” – tu widać mechanizm wprost.
    /// Używane do prostych obiektów (moneta, flaga, przeciwnik) bez Animatora.
    /// </summary>
    public class SpriteFrameAnimator : MonoBehaviour
    {
        public Sprite[] frames;
        [Tooltip("Klatki na sekundę")]
        public float fps = 8f;
        public bool loop = true;
        public bool playOnStart = true;
        [Tooltip("Losowe przesunięcie startu – obiekty tego samego typu nie animują się równo")]
        public bool randomStart = true;

        public int Frame { get; private set; }
        public bool Playing { get; set; }

        SpriteRenderer m_Sr;
        float m_Time;

        void Awake()
        {
            m_Sr = GetComponent<SpriteRenderer>();
            Playing = playOnStart;
            if (randomStart && frames != null && frames.Length > 0)
                m_Time = Random.value * frames.Length / Mathf.Max(0.01f, fps);
        }

        void Update()
        {
            if (!Playing || frames == null || frames.Length == 0 || m_Sr == null || fps <= 0f)
                return;
            m_Time += Time.deltaTime;
            int f = Mathf.FloorToInt(m_Time * fps);
            if (loop) f %= frames.Length;
            else f = Mathf.Min(f, frames.Length - 1);
            if (f != Frame || m_Sr.sprite != frames[f])
            {
                Frame = f;
                m_Sr.sprite = frames[f];
            }
        }

        public void Restart()
        {
            m_Time = 0f;
            Frame = 0;
            Playing = true;
        }
    }
}
