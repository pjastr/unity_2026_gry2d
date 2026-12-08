using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Paralaksa – warstwa tła przesuwa się wolniej niż kamera, co daje wrażenie głębi:
    ///   pozycja = start + przesunięcie_kamery × factor
    /// factor = 0 – warstwa porusza się razem ze światem (jak teren), factor = 1 – „przyklejona” do kamery (niebo).
    /// Warstwa powtarza się w poziomie: dzieci (kopie sprite'a) są przesuwane o szerokość, gdy kamera odjedzie dalej.
    /// </summary>
    [DefaultExecutionOrder(600)]   // po CameraFollow2D
    public class Parallax2D : MonoBehaviour
    {
        public Transform cam;
        [Range(0f, 1f)] public float factorX = 0.5f;
        [Range(0f, 1f)] public float factorY = 0.2f;
        [Tooltip("Szerokość jednego powtórzenia warstwy [j]; 0 = bez zapętlania")]
        public float repeatWidth = 0f;
        public bool parallaxEnabled = true;

        Vector3 m_Start;
        Vector3 m_CamStart;

        void Start()
        {
            if (cam == null && Camera.main != null) cam = Camera.main.transform;
            m_Start = transform.position;
            if (cam != null) m_CamStart = cam.position;
        }

        void LateUpdate()
        {
            if (cam == null) return;
            Vector3 d = cam.position - m_CamStart;
            float fx = parallaxEnabled ? factorX : 0f;
            float fy = parallaxEnabled ? factorY : 0f;
            var p = new Vector3(m_Start.x + d.x * fx, m_Start.y + d.y * fy, m_Start.z);

            // zapętlanie: przesuwamy punkt startowy o całe szerokości, by warstwa zawsze zakrywała kamerę
            if (repeatWidth > 0f)
            {
                float rel = cam.position.x - p.x;
                if (Mathf.Abs(rel) > repeatWidth * 0.5f)
                {
                    float shift = Mathf.Round(rel / repeatWidth) * repeatWidth;
                    m_Start.x += shift;
                    p.x += shift;
                }
            }
            transform.position = p;
        }
    }
}
