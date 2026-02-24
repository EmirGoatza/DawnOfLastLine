using UnityEngine;

public class Cannon : AttackBuilding
{
    [Header("Setup")]
    [SerializeField] private Transform yawPivot;
    [SerializeField] private Transform pitchPivot;
    [SerializeField] private Transform muzzle;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] public GameObject explosionVFX;

    [Header("Ballistics")]
    [SerializeField] private float projectileSpeed = 20f;
    [SerializeField] private bool preferHighArc = false;
    [SerializeField] private float explosionRadius = 5f;
    
    [Header("Rotation")]
    [SerializeField] private float yawSpeed = 120f;
    [SerializeField] private float pitchSpeed = 120f;
    [SerializeField] private float alignmentThreshold = 5f;
    private Vector3 offset = new Vector3(0f, 1f, 0f);

    protected override void Update()
    {
        base.Update();

        if (currentTarget != null)
            AimTowards(currentTarget.position + offset);
    }

    private void AimTowards(Vector3 targetPos)
    {
        if (!SolveBallisticArc(muzzle.position, targetPos, out Vector3 desiredVelocity))
            return;

        // Lead prediction
        Rigidbody targetRb = currentTarget?.GetComponent<Rigidbody>();
        if (targetRb != null)
        {
            float timeEstimate = Vector3.Distance(muzzle.position, targetPos) / projectileSpeed;
            targetPos += targetRb.linearVelocity * timeEstimate;
            if (!SolveBallisticArc(muzzle.position, targetPos, out desiredVelocity))
                return;
        }

        // Yaw
        Vector3 flatVel = new Vector3(desiredVelocity.x, 0f, desiredVelocity.z);
        if (flatVel.sqrMagnitude > 0.001f)
        {
            Quaternion yawTarget = Quaternion.LookRotation(flatVel);
            yawPivot.rotation = Quaternion.RotateTowards(
                yawPivot.rotation, yawTarget, yawSpeed * Time.deltaTime);
        }

        // Pitch
        Vector3 localVel = yawPivot.InverseTransformDirection(desiredVelocity);
        float pitchAngle = -Mathf.Atan2(localVel.y, localVel.z) * Mathf.Rad2Deg;
        Quaternion pitchTarget = Quaternion.Euler(pitchAngle, 0f, 0f);
        pitchPivot.localRotation = Quaternion.RotateTowards(
            pitchPivot.localRotation, pitchTarget, pitchSpeed * Time.deltaTime);
    }

    protected override bool TryAttack()
    {
        if (!IsAimed()) return false;

        if (!SolveBallisticArc(muzzle.position, currentTarget.position + offset, out Vector3 velocity))
            return false;

        GameObject proj = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
        CannonBall cb = proj.GetComponent<CannonBall>();
        cb.range = attackRange;
        cb.damageAmount = damageAmount;
        cb.explosionVFX = explosionVFX;
        
        Rigidbody rb = proj.GetComponent<Rigidbody>();
        if (rb != null)
            rb.linearVelocity = velocity;

        currentTarget = null;
        return true;
    }

    private bool IsAimed()
    {
        if (currentTarget == null) return false;

        if (!SolveBallisticArc(muzzle.position, currentTarget.position, out Vector3 desiredVelocity))
            return false;

        float angle = Vector3.Angle(muzzle.forward, desiredVelocity.normalized);
        if (angle > alignmentThreshold) return false;

        return WillHitArea(desiredVelocity, explosionRadius);
    }

    private bool WillHitArea(Vector3 velocity, float radius)
    {
        Vector3 pos = muzzle.position;
        Vector3 vel = velocity;
        float step = 0.1f;
        float maxTime = 10f;

        for (float t = 0; t < maxTime; t += step)
        {
            pos += vel * step;
            vel += Physics.gravity * step;

            if (Vector3.Distance(pos, currentTarget.position) <= radius)
                return true;

            if (pos.y < 0f)
                return false;
        }

        return false;
    }

    private bool SolveBallisticArc(Vector3 origin, Vector3 target, out Vector3 velocity, bool? forcedArc = null)
    {
        velocity = Vector3.zero;

        Vector3 delta = target - origin;
        Vector3 deltaXZ = new Vector3(delta.x, 0f, delta.z);

        float x = deltaXZ.magnitude;
        float y = delta.y;
        float g = Mathf.Abs(Physics.gravity.y);
        float s2 = projectileSpeed * projectileSpeed;

        float discriminant = s2 * s2 - g * (g * x * x + 2f * y * s2);
        if (discriminant < 0f)
            return false;

        float sqrt = Mathf.Sqrt(discriminant);
        bool useHighArc = forcedArc ?? preferHighArc;
        float angle = useHighArc
            ? Mathf.Atan2(s2 + sqrt, g * x)
            : Mathf.Atan2(s2 - sqrt, g * x);

        velocity = deltaXZ.normalized * projectileSpeed * Mathf.Cos(angle)
                 + Vector3.up * projectileSpeed * Mathf.Sin(angle);

        return true;
    }

    protected override void OnUpgrade() { }
    protected override void AttackorSpawn() { }
}