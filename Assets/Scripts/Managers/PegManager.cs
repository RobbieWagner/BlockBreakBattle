using RobbieWagnerGames.Utilities;
using UnityEngine;

namespace RobbieWagnerGames.Breakout
{
    public class PegManager : MonoBehaviourSingleton<PegManager>
    {
        protected override void Awake()
        {
            base.Awake();
        }

        public void OnPegHit(Peg peg)
        {
            GameManager.Instance.points += peg.pointValue;
            Destroy(peg.gameObject);
        }
    }
}