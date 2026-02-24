using UnityEngine;

public abstract class AttackBuilding : Building
{
    [Header("Attack Settings")]
    [SerializeField] protected float attackRange = 10f;
    [SerializeField] protected LayerMask targetLayer;

    protected Transform currentTarget;

    protected virtual void Update()
    {
        base.Update();
        HandleTargeting();
    }

    protected void HandleTargeting()
    {
        if (currentTarget != null)
        {
            float distSqr = (currentTarget.position - transform.position).sqrMagnitude;
            if (distSqr > attackRange * attackRange)
            {
                currentTarget = null;
            }
        }

        if (currentTarget == null)
        {
            FindTarget();
        }
    }

    protected virtual void FindTarget()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, attackRange, targetLayer);

        float closestDist = float.MaxValue;
        Transform closest = null;

        foreach (var hit in hits)
        {
            float d = (hit.transform.position - transform.position).sqrMagnitude;
            if (d < closestDist)
            {
                closestDist = d;
                closest = hit.transform;
            }
        }

        currentTarget = closest;
    }

    protected override void AttackorSpawn()
    {
        if (currentTarget == null)
            return;

        PerformAttack();
    }

    protected abstract void PerformAttack();
}