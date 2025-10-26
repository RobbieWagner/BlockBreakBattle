using UnityEngine;

namespace RobbieWagnerGames.Breakout
{
    public class Ball : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private float speed = 10f;


        private void Awake()
        {
            Vector2 initialBallSpeed = Random.insideUnitCircle.normalized * speed;
            initialBallSpeed.x = Mathf.Abs(initialBallSpeed.x);

            if (Mathf.Abs(initialBallSpeed.y) > initialBallSpeed.x)
            {
                float prevY = initialBallSpeed.y;
                initialBallSpeed.y = initialBallSpeed.x;
                initialBallSpeed.x = prevY;
            }
            
            rb.linearVelocity = initialBallSpeed;
        }
    }
}