using System.Collections;
using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Moneta (znajdźka): Collider2D z „Is Trigger” – nie blokuje ruchu, tylko zgłasza OnTriggerEnter2D.
    /// Po zebraniu: punkt w GameSession2D, krótki efekt (powiększenie i zanikanie) i zniszczenie obiektu.
    /// </summary>
    public class Coin2D : MonoBehaviour
    {
        public int value = 1;
        bool m_Taken;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (m_Taken || other.GetComponentInParent<PlayerController2D>() == null && other.GetComponentInParent<TopDownController2D>() == null)
                return;
            m_Taken = true;
            GameSession2D.AddCoins(value);
            DemoHud.Log($"OnTriggerEnter2D: <b>{name}</b> zebrana (+{value})");
            StartCoroutine(Collect());
        }

        IEnumerator Collect()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
            var sr = GetComponent<SpriteRenderer>();
            Vector3 s0 = transform.localScale;
            for (float t = 0f; t < 0.25f; t += Time.deltaTime)
            {
                float k = t / 0.25f;
                transform.localScale = s0 * (1f + 0.6f * k);
                transform.position += Vector3.up * Time.deltaTime * 2f;
                if (sr != null) sr.color = new Color(1f, 1f, 1f, 1f - k);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
