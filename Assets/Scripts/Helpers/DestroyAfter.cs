
namespace Assets.Scripts.Helpers
{
    using UnityEngine;

    public class DestroyAfter : MonoBehaviour
    {
        [SerializeField] private float _destroyAfterSeconds = 2f;
        [SerializeField] private bool _waitForInit = false;

        private bool _init;

        private void Awake()
        {
            _init = !_waitForInit;
        }

        private void Update()
        {
            if (!_init)
                return;

            _destroyAfterSeconds -= Time.deltaTime;

            if (_destroyAfterSeconds <= 0f)
            {
                Destroy(gameObject);
            }
        }

        public void Init()
        {
            _init = true;
        }
    }
}
