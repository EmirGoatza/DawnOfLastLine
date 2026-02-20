using System.Collections;
using UnityEngine;

public class BasicEnemy : Enemy
{
    [Header("Combat - Basique")]
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackStopDuration = 1.5f;
    [SerializeField] protected int damage = 20;
    private float nextAttackTime;
    private EnemyAnimator enemyAnimator;

    protected override float StoppingDistance => attackRange;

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
            Vector3 targetPoint = currentTarget.position;
            Collider targetCollider = currentTarget.GetComponent<Collider>();

            if (targetCollider != null)
            {
                targetPoint = targetCollider.ClosestPoint(transform.position);
            }

            float distanceToTargetSurface = Vector3.Distance(transform.position, targetPoint);

            bool isBuilding =
                currentTarget.CompareTag("MainBuilding");

            if (agent != null &&
                agent.isActiveAndEnabled &&
                agent.isOnNavMesh &&
                !agent.pathPending)
            {
                if (isBuilding)
                {
                    // Pour les bâtiments : on se base sur le path
                    if (agent.remainingDistance <= agent.stoppingDistance + 0.2f)
                    {
                        TryAttack();
                    }
                }
                else
                {
                    // Pour les cibles mobiles : vraie distance
                    if (distanceToTargetSurface <= attackRange + 0.1f)
                    {
                        TryAttack();
                    }
                }
            }
        }
    }

    private void TryAttack()
    {
        if (Time.time >= nextAttackTime)
        {
            if (enemyAnimator != null)
            {
                enemyAnimator.PlayAttack();
            }

            StartCoroutine(PerformAttackRoutine());

            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private IEnumerator PerformAttackRoutine()
    {
        base.SetAttackingState(true);

        yield return new WaitForSeconds(0.2f);

        Health targetHealth = currentTarget != null ? currentTarget.GetComponent<Health>() : null;
        if (targetHealth != null && !targetHealth.IsDead)
        {
            DamageHandler.DamageInfo info = elementHandler.GetDamageInfo(damage);
            targetHealth.TakeDamage(info);
            // Debug.Log($"<color=red>COMBAT ENNEMY :</color> {enemyName} inflige {info.damage} dégâts !");
        }

        yield return new WaitForSeconds(attackStopDuration - 0.2f);

        base.SetAttackingState(false);
    }

    protected override void Die()
    {
        GetComponent<XPSource>()?.GiveXP();
        base.Die();
    }
}