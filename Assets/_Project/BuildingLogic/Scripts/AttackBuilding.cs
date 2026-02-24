using UnityEngine;

public abstract class AttackBuilding : Building
{
    [Header("Attack Settings")]
    [SerializeField] protected float attackRange = 20f;
    [SerializeField] protected LayerMask targetLayer;

    protected Transform currentTarget;


    protected override void Update()
    {
        base.Update();
        HandleTargeting();
    }

    private void HandleTargeting()
    {
        if (currentTarget != null)
        {
            // Drop target if it left range or was destroyed
            if (currentTarget == null ||
                (currentTarget.position - transform.position).sqrMagnitude > attackRange * attackRange)
            {
                currentTarget = null;
            }
        }

        if (currentTarget == null)
            FindTarget();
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

    protected override void Execute()
    {
        if (currentTarget == null)
            return;

        TryAttack();
        currentCountdown = countdown;
        trigger = false;
    }

    protected abstract void TryAttack();

    protected override void AttackorSpawn() { }
}