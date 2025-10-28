using System;
using RobbieWagnerGames.Managers;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RobbieWagnerGames.Breakout
{
    public class Bar : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 10f;
        private int direction = 0;
        [SerializeField] private Vector2 limits = new Vector2(-2.95f, 2.95f);

        private void Awake()
        {
            InputManager.Instance.Controls.BLOCK_BREAK.Enable();
            InputManager.Instance.Controls.BLOCK_BREAK.Navigate.performed += OnMove;
            InputManager.Instance.Controls.BLOCK_BREAK.Navigate.canceled += OnStop;
        }

        private void Update()
        {   
            if ((transform.position.y < limits.y && direction > 0) || (transform.position.y > limits.x && direction < 0))
                transform.Translate(Vector3.up * direction * moveSpeed * Time.deltaTime);
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            float input = context.ReadValue<float>();
            
            if(Mathf.Abs(input) < .1f)
            {
                OnStop(context);
            }
            else
            {
                direction = input > 0 ? 1 : -1;
            }
        }
        
        private void OnStop(InputAction.CallbackContext context)
        {
            direction = 0;
        }
    }
}