
namespace Assets.Scripts.Helpers
{
    using System;
    using UnityEngine;

    public class Cooldown : MonoBehaviour
    {
        [SerializeField, Min(0f)]
        private float maxCooldown = 1f;

        [SerializeField]
        private bool startOnAwake = false;

        private float currentCooldown;

        public event Action OnCooldownFinished;

        public float CurrentCooldown => currentCooldown;
        public float MaxCooldown => maxCooldown;
        public bool IsOffCooldown => currentCooldown <= 0f;

        private void Awake()
        {
            if (startOnAwake)
                Activate();
        }

        private void Update()
        {
            if (IsOffCooldown)
                return;

            currentCooldown -= Time.deltaTime;

            if (currentCooldown <= 0f)
            {
                currentCooldown = 0f;
                OnCooldownFinished?.Invoke();
            }
        }

        public void Activate()
        {
            currentCooldown = maxCooldown;
        }

        public void ResetCooldown()
        {
            currentCooldown = 0f;
        }
    }
}
