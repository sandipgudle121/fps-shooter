using StarterAssets;
using Unity.Mathematics;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] GameObject hitVFXPrefab;
    [SerializeField] Animator animator;
    [SerializeField] ParticleSystem muzzleFlash;
    [SerializeField] int damageAmount = 1;
    StarterAssetsInputs starterAssetsInputs;

    const string SHOOT_STRING = "Shoot";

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
        
        muzzleFlash.Play();
        animator.Play(SHOOT_STRING, 0, 0.0f);
        starterAssetsInputs.ShootInput(false);

        RaycastHit raycastHit;
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out raycastHit, Mathf.Infinity))
        {
            Instantiate(hitVFXPrefab, raycastHit.point, quaternion.identity);
            EnemyHealth enemyHealth = raycastHit.collider.GetComponent<EnemyHealth>();
            if (enemyHealth)
                enemyHealth.TakeDamage(damageAmount);
        }
    }
}
