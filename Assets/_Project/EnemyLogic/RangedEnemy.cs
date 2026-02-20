using System.Collections;
using UnityEngine;

public class RangedEnemy : Enemy
{
    [Header("Combat - Distance")]
    [SerializeField] private float attackRange = 10f;
    [SerializeField] private float attackCooldown = 3f;
    [SerializeField] protected int damage = 15;

    [Header("Projectile (Boule de feu)")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;

    [Header("Timings d'Animation")]
    [Tooltip("Durée de Armature_Spell_Simple_Enter")]
    [SerializeField] private float enterDuration = 0.5f; 
    [Tooltip("Durée de Armature_Spell_Simple_Shoot")]
    [SerializeField] private float shootDuration = 0.2f; 
    [Tooltip("Durée de Armature_Spell_Simple_Exit avant de pouvoir rebouger")]
    [SerializeField] private float exitDuration = 0.5f;  

    private float nextAttackTime;
    private EnemyAnimator enemyAnimator;

    // L'ennemi s'arrête un peu avant sa portée maximale pour ne pas coller la cible
    protected override float StoppingDistance => attackRange - 1f;

    protected override void Awake()
    {
        base.Awake(); 
        enemyAnimator = GetComponent<EnemyAnimator>();
    }

    protected override void Update()
    {
        base.Update();

        if (currentTarget != null)
        {
            // On calcule la distance comme dans le BasicEnemy
            Vector3 targetPoint = currentTarget.position;
            Collider targetCollider = currentTarget.GetComponent<Collider>();

            if (targetCollider != null)
            {
                targetPoint = targetCollider.ClosestPoint(transform.position);
            }

            float distanceToTargetSurface = Vector3.Distance(transform.position, targetPoint);

            // Si on est à portée, on tente d'attaquer
            if (distanceToTargetSurface <= attackRange)
            {
                TryAttack();
            }
        }
    }

    private void TryAttack()
    {
        if (Time.time >= nextAttackTime)
        {
            StartCoroutine(PerformRangedAttackRoutine());
            nextAttackTime = Time.time + attackCooldown + enterDuration + shootDuration + exitDuration;
        }
    }

    private IEnumerator PerformRangedAttackRoutine()
    {
        base.SetAttackingState(true);

        if (enemyAnimator != null) enemyAnimator.PlaySpellEnter();
        yield return new WaitForSeconds(enterDuration);

        if (enemyAnimator != null) enemyAnimator.PlaySpellShoot();
        
        if (projectilePrefab != null && firePoint != null && currentTarget != null)
        {
            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
            EnemyProjectile projScript = projectile.GetComponent<EnemyProjectile>();
            
            if (projScript != null)
            {
                DamageHandler.DamageInfo info = elementHandler.GetDamageInfo(damage);
                projScript.Initialize(currentTarget, info);
            }
        }
        yield return new WaitForSeconds(shootDuration);

        if (enemyAnimator != null) enemyAnimator.PlaySpellExit();
        yield return new WaitForSeconds(exitDuration);

        base.SetAttackingState(false);
    }

    protected override void Die()
    {
        GetComponent<XPSource>()?.GiveXP();
        base.Die();
    }
}