using System.Collections;
using UnityEngine;

namespace Gry2D
{
    /// <summary>Meta poziomu – wejście postaci kończy grę wygraną (GameSession2D.Win).</summary>
    public class GoalFlag2D : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerController2D>() != null)
                GameSession2D.Win();
        }
    }
}
