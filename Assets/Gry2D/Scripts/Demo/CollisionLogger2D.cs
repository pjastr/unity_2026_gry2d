using UnityEngine;

namespace Gry2D
{
    /// <summary>Wypisuje OnCollisionEnter2D / OnCollisionExit2D: z kim, prędkość względna i normalna kontaktu.</summary>
    public class CollisionLogger2D : MonoBehaviour
    {
        public float minSpeed = 0.5f;

        void OnCollisionEnter2D(Collision2D c)
        {
            float v = c.relativeVelocity.magnitude;
            if (v < minSpeed) return;
            var n = c.GetContact(0).normal;
            DemoHud.Log($"OnCollisionEnter2D: <b>{name}</b> ↔ {c.collider.name}, v = {v:0.0} j/s, normalna ({n.x:0.0}, {n.y:0.0})");
        }

        void OnCollisionExit2D(Collision2D c)
        {
            if (c.collider.GetComponentInParent<PlayerController2D>() != null)
                DemoHud.Log($"OnCollisionExit2D: <b>{name}</b> – koniec kontaktu z {c.collider.name}");
        }
    }
}
