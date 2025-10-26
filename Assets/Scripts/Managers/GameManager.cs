using System;
using RobbieWagnerGames.Utilities;
using UnityEngine;

namespace RobbieWagnerGames.Breakout
{
    public class GameManager : MonoBehaviourSingleton<GameManager>
    {
        private int _points;
        public int points
        {
            get => _points;
            set
            {
                if (value == points) return;
                _points = value;
                Debug.Log("Points: " + _points);
                onPointsChanged?.Invoke(_points);
            }
        }
        public Action<int> onPointsChanged = delegate { };

        protected override void Awake()
        {
            base.Awake();
        }
    }
}