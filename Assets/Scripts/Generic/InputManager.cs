namespace Assets.Scripts.Generic
{
    using System.Collections.Generic;
    using UnityEngine;
    using UI;
    using Player;
    using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
    using Assets.Scripts.Helpers;
    using UnityEngine.InputSystem.Utilities;
    using UnityEngine.InputSystem.EnhancedTouch;

    public enum InputPhase { Static, Shoot }

    public class InputManager : MonoBehaviour
    {
        private PlayerManager _playerManager;
        private Player _currentPlayer;
        private UIManager _uiManager;
        private CameraManager _cameraManager;
        private List<Vector2> previousTouchLocations;
        private InputPhase currentInputPhase = InputPhase.Shoot;
        
        [Header("References")]
        [SerializeField] private Cooldown touchParticleCooldown;
        [SerializeField] private LayerMask inputRegLayer;
        

        private void Awake()
        {
            EnhancedTouchSupport.Enable();

            _playerManager = ContentManager.Instance.Player;
            _currentPlayer = _playerManager.GetCurrentPlayer();
            _uiManager = ContentManager.Instance.UI;
            _cameraManager = ContentManager.Instance.Camera;
        }

        public void Update()
        {
            if (Touch.activeFingers.Count >= 1)
            {
                // PARTICLE FEEDBACK
                if (touchParticleCooldown.IsOffCooldown)
                {
                    SpawnParticlesOnTouch(Touch.activeTouches);
                    touchParticleCooldown.Activate();
                }

                // SHOOTING
                if (currentInputPhase == InputPhase.Shoot)
                {
                    if (Touch.activeFingers.Count == 1)
                    {
                        Shoot(Touch.activeFingers[0].currentTouch);
                    }
                }
            }
        }


        private void SpawnParticlesOnTouch(ReadOnlyArray<Touch> touches)
        {
            List<Vector2> newPreviousLocations = new List<Vector2>();

            for (int i = 0; i < touches.Count; i++)
            {
                var touch = touches[i];
                var startLocation = touch.screenPosition;

                // Debug.Log($"Touched {touch.screenPosition}");

                if (IsTouchDifferentFromPrevious(touch, i))
                {
                    _uiManager.ShowTouchParticle(startLocation);
                }

                newPreviousLocations.Add(startLocation);
            }

            previousTouchLocations = newPreviousLocations;
        }

        private bool IsTouchDifferentFromPrevious(Touch currentTouch, int currentIt)
        {
            if (previousTouchLocations == null || currentIt > previousTouchLocations.Count - 1) 
                return false;

            var location1 = currentTouch.screenPosition;
            var location2 = previousTouchLocations[currentIt];

            var diff = location1 - location2;

            if ((diff.x > 1 || diff.x < -1) && (diff.y > 1 || diff.y < -1))
            {
                return true;
            }

            return false;
        }

        

        private void Shoot(Touch touch)
        {
            Ray r = _cameraManager.GetCamera().ScreenPointToRay(touch.screenPosition);

            if (Physics.Raycast(r, out RaycastHit hitInfo, 1000f, inputRegLayer))
            {
                _currentPlayer.ShootToward(hitInfo.point);
            }
        }
    }
}
