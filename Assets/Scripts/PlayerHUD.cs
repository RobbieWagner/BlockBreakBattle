using System;
using TMPro;
using UnityEngine;

namespace RobbieWagnerGames.Breakout
{
    public class PlayerHUD : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;

        private void Awake()
        {
            GameManager.Instance.onPointsChanged += OnPointsChanged;    
        }

        private void OnPointsChanged(int score)
        {
            scoreText.text = "Score: " + score;
        }
    }
}