using System.Collections;
using UnityEngine;

namespace Gry2D
{
    /// <summary>Kolce / pułapka – zadaje obrażenia postaci przy kolizji lub wejściu do wyzwalacza.</summary>
    public class Hazard2D : MonoBehaviour
    {
        public int damage = 1;

        void OnCollisionEnter2D(Collision2D c) => Hit(c.collider);
        void OnCollisionStay2D(Collision2D c) => Hit(c.collider);
        void OnTriggerEnter2D(Collider2D c) => Hit(c);
        void OnTriggerStay2D(Collider2D c) => Hit(c);

        void Hit(Collider2D c)
        {
            var hp = c.GetComponentInParent<PlayerHealth2D>();
            if (hp != null) hp.Damage(damage, transform.position);
        }
    }
}
