namespace Assets.Scripts.UI
{
    using Generic;
    using System.Linq;
    using TMPro;
    using UnityEngine;
    using Player;

    public class UIManager : MonoBehaviour
    {
        [Header("PlayerPanel")]
        [SerializeField] private GameObject _mainPanel;

        [Header("Pause")]
        [SerializeField] private GameObject _pausePanel;

        private PauseManager _pauseManager => ContentManager.Instance.Pause;

        private PlayerManager _playerManager;

        private GameObject touchParticlePrefab;

        private void Awake()
        {
            touchParticlePrefab = ContentManager.Instance.prefabs.uiPrefabs.touchParticle_P;
        }

        private void Update()
        {
            if (_pauseManager.IsPaused())
                return;
        }

        public void PauseGame()
        {
            _pausePanel.SetActive(true);
            EnableCursor();
        }

        public void UnpauseGame()
        {
            _pausePanel.SetActive(false);
            DisableCursor();
        }

        public void EnableCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void DisableCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void ShowTouchParticle(Vector2 location)
        {
            GameObject.Instantiate(touchParticlePrefab, location, Quaternion.identity, _mainPanel.transform);
        }
    }
}