using StarterAssets;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] int damageAmount = 1;
    StarterAssetsInputs starterAssetsInputs;

    void Awake()
    {
        starterAssetsInputs = GetComponentInParent<StarterAssetsInputs>();
    }
    void Update()
    {
        HandleShoot();
    }

    void HandleShoot()
    {
        if (!starterAssetsInputs.shoot)
            return;

        RaycastHit raycastHit;
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out raycastHit, Mathf.Infinity))
        {
            EnemyHealth enemyHealth = raycastHit.collider.GetComponent<EnemyHealth>();
            if (enemyHealth)
                enemyHealth.TakeDamage(damageAmount);

            starterAssetsInputs.ShootInput(false);
        }
    }
}
