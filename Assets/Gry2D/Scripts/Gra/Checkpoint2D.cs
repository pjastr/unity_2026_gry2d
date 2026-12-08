using System.Collections;
using UnityEngine;

namespace Gry2D
{
    /// <summary>Punkt kontrolny: po dotknięciu postać odradza się tutaj (PlayerHealth2D.respawnPoint).</summary>
    public class Checkpoint2D : MonoBehaviour
    {
        public Sprite offSprite;
        public Sprite onSprite;
        public bool Active { get; private set; }

        void OnTriggerEnter2D(Collider2D other)
        {
            var hp = other.GetComponentInParent<PlayerHealth2D>();
            if (hp == null || Active) return;
            foreach (var cp in FindObjectsByType<Checkpoint2D>(FindObjectsSortMode.None))
                cp.SetActive(false);
            SetActive(true);
            hp.respawnPoint = transform.position + Vector3.up * 0.1f;
            DemoHud.Log($"Punkt kontrolny: <b>{name}</b>");
        }

        public void SetActive(bool on)
        {
            Active = on;
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null) sr.sprite = on ? onSprite : offSprite;
        }
    }
}
