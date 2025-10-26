using UnityEngine;

namespace RobbieWagnerGames.Breakout
{
    public class Peg : MonoBehaviour
    {
        public int pointValue = 1;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            Ball ball = collision.gameObject.GetComponent<Ball>();
            if (ball != null)
            {
                PegManager.Instance.OnPegHit(this);
            }
        }
    }
}