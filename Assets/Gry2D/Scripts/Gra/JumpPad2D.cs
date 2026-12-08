using System.Collections;
using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Trampolina: postać lądująca z góry zostaje wyrzucona w górę (PlayerController2D.Bounce),
    /// sprężyna na chwilę zmienia sprite (ściśnięta).
    /// </summary>
    public class JumpPad2D : MonoBehaviour
    {
        public float launchSpeed = 17f;
        public Sprite idleSprite;
        public Sprite pressedSprite;

        void OnCollisionEnter2D(Collision2D c)
        {
            var pc = c.collider.GetComponentInParent<PlayerController2D>();
            if (pc == null) return;
            var pad = GetComponent<Collider2D>();
            if (pad != null && c.collider.bounds.min.y < pad.bounds.max.y - 0.15f) return;   // tylko lądowanie z góry
            pc.Bounce(launchSpeed);
            DemoHud.Log($"Trampolina: prędkość w górę {launchSpeed:0} j/s");
            StopAllCoroutines();
            StartCoroutine(Press());
        }

        IEnumerator Press()
        {
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null && pressedSprite != null) sr.sprite = pressedSprite;
            yield return new WaitForSeconds(0.2f);
            if (sr != null && idleSprite != null) sr.sprite = idleSprite;
        }
    }
}
