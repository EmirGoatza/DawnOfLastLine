using UnityEngine;

public abstract class AttackBuilding : Building
{
    [Header("Attack Settings")]
    [SerializeField] public float attackRange = 50f;
    public float damageAmount = 20f;
    [SerializeField] protected LayerMask targetLayer;
    
    protected Transform currentTarget;
    [SerializeField] protected float minRange = 10f; //on vise pas les ennemis proches pour éviter des bugs



    protected override void Update()
    {
        base.Update();
        HandleTargeting();
    }

    private void HandleTargeting()
    {
        if (currentTarget != null)
        {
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
            if (hit.gameObject.CompareTag("Enemy"))
            {
                Enemy e = hit.GetComponent<Enemy>();
                if (e == null || e.splineContainer != spline) continue;
            }
            
            float d = (hit.transform.position - transform.position).sqrMagnitude;
            if (d < minRange * minRange) continue;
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
        // Debug.Log($"Execute called. Target: {currentTarget?.name ?? "NULL"}");
    
        if (currentTarget == null)
            return;

        bool fired = TryAttack();
        Debug.Log($"TryAttack returned: {fired}");
    
        if (fired)
        {
            currentCountdown = countdown;
            trigger = false;
        }
    }

    protected abstract bool TryAttack();

    protected override void AttackorSpawn() { }
}