namespace Assets.Scripts.Player
{
    using System.Collections;
    using UnityEngine;
    using Enemy;

    public class PlayerBullet : MonoBehaviour
    {
        [SerializeField] float speed = 40;
        [SerializeField] private Transform childSprite;
        [SerializeField] float childSpriteSpinSpeed = 0.5f;
        [SerializeField] int damage = 10;
        [SerializeField] float activeTime = 1.5f;
        [SerializeField] float destroyTime = 0.5f;

        private bool hasDestroyed = false;
        private bool hasHit = false;

        public void Initiate()
        {
            childSprite.transform.rotation = Quaternion.Euler(90, Random.Range(0, 360), 0);

            this.childSpriteSpinSpeed = Random.Range(-childSpriteSpinSpeed, childSpriteSpinSpeed);

            StartCoroutine(DestroyBullet());
        }

        void Update()
        {
            if (hasDestroyed)
                return;

            transform.position += transform.forward * speed * Time.deltaTime;
            childSprite.transform.Rotate(0, 0, childSpriteSpinSpeed);

        }

        public IEnumerator DestroyBullet()
        {
            yield return new WaitForSeconds(activeTime);
            if (!hasDestroyed) GoodbyeBullet();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasHit)
                return;
            
            if (other.gameObject.tag == "Enemy" && other.TryGetComponent<Enemy>(out Enemy enemy))
            {
                hasHit = true;
                //enemyScript.TakeDamage(damageAmount);
                GoodbyeBullet(enemy.transform);
                return;
            }

            if (other.gameObject.tag == "Hittable")
            {
                hasHit = true;
                GoodbyeBullet();
            }
        }

        private void GoodbyeBullet(Transform hitTarget = null)
        {
            hasDestroyed = true;

            //Hit
            if (hitTarget != null)
            {
                //Instantiate(bulletDisappearRadius, hitTarget.transform);
            }
            else
            {
                //SettingsManager.Instance.PlaySFX(defaultTrainHitNoneSFX);
            }

            StartCoroutine(DestroyThis());
        }

        private IEnumerator DestroyThis()
        {
            yield return new WaitForSeconds(destroyTime);
            GameObject.Destroy(this.gameObject);
        }
    }
}