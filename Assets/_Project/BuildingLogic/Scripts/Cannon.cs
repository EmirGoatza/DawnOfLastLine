using UnityEngine;

public class Cannon : AttackBuilding
{
    [Header("Setup")]
    [SerializeField] private Transform yawPivot;
    [SerializeField] private Transform pitchPivot;
    [SerializeField] private Transform muzzle;
    [SerializeField] private GameObject projectilePrefab;

    [Header("Ballistics")]
    [SerializeField] private float projectileSpeed = 20f;
    [SerializeField] private bool preferHighArc = false;

    [Header("Rotation")]
    [SerializeField] private float yawSpeed = 120f;
    [SerializeField] private float pitchSpeed = 120f;
    [SerializeField] private float alignmentThreshold = 50f; // degrees, looser since we have explosions
    protected override void Update()
    {
        base.Update();

        if (currentTarget != null)
            AimTowards(currentTarget.position);
    }

    private void AimTowards(Vector3 targetPos)
    {
        Vector3 origin = muzzle.position;

        // Simple lead: estimate flight time from current distance
        Rigidbody targetRb = currentTarget.GetComponent<Rigidbody>();
        if (targetRb != null)
        {
            float timeEstimate = Vector3.Distance(origin, targetPos) / projectileSpeed;
            targetPos += targetRb.linearVelocity * timeEstimate;
        }

        // Solve arc, fall back to the other arc if preferred one fails
        if (!SolveBallisticArc(origin, targetPos, out Vector3 velocity))
        {
            if (!SolveBallisticArc(origin, targetPos, out velocity, forcedArc: !preferHighArc))
                return; // Out of range entirely, don't rotate
        }

        // Yaw: rotate horizontally toward target
        Vector3 flatVel = new Vector3(velocity.x, 0f, velocity.z);
        if (flatVel.sqrMagnitude > 0.001f)
        {
            Quaternion yawTarget = Quaternion.LookRotation(flatVel);
            yawPivot.rotation = Quaternion.RotateTowards(
                yawPivot.rotation, yawTarget, yawSpeed * Time.deltaTime);
        }

        // Pitch: rotate barrel up/down
        Vector3 localVel = yawPivot.InverseTransformDirection(velocity);
        float pitchAngle = Mathf.Atan2(localVel.y, localVel.z) * Mathf.Rad2Deg;
        Quaternion pitchTarget = Quaternion.Euler(pitchAngle, 0f, 0f);
        pitchPivot.localRotation = Quaternion.RotateTowards(
            pitchPivot.localRotation, pitchTarget, pitchSpeed * Time.deltaTime);
    }

    protected override void TryAttack()
    {
        if (!IsAimed())
            return;

        GameObject proj = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
        Rigidbody rb = proj.GetComponent<Rigidbody>();
        if (rb != null)
            rb.linearVelocity = muzzle.forward * projectileSpeed;
    }

    private bool IsAimed()
    {
        if (currentTarget == null) return false;

        Vector3 toTarget = (currentTarget.position - muzzle.position).normalized;
        float angle = Vector3.Angle(muzzle.forward, toTarget);
        return angle <= alignmentThreshold;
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
}