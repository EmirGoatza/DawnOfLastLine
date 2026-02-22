using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifetime = 5f;
    
    private Vector3 targetDirection;
    private DamageHandler.DamageInfo damageInfo;
    private bool isInitialized = false;

    public void Initialize(Transform target, DamageHandler.DamageInfo info)
    {
        damageInfo = info;
        
        // On vise le centre/collider de la cible, pas ses pieds
        Vector3 targetPoint = target.position;
        Collider targetCollider = target.GetComponent<Collider>();
        if (targetCollider != null)
        {
            targetPoint = targetCollider.bounds.center;
        }

        // Calcule la direction vers laquelle aller
        targetDirection = (targetPoint - transform.position).normalized;
        
        // Oriente la boule de feu vers sa destination
        transform.rotation = Quaternion.LookRotation(targetDirection);
        
        isInitialized = true;
        Destroy(gameObject, lifetime); // Sécurité
    }

    void Update()
    {
        if (!isInitialized) return;

        // Fait avancer la boule de feu en ligne droite
        transform.position += targetDirection * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("// Collision détectée avec : " + other.name + " | Tag : " + other.tag);
        // On évite que la boule explose sur l'ennemi qui l'a lancée
        if (other.CompareTag("Enemy")) return;

        Debug.Log($"Projectile hit: {other.name}");

        // Si on touche quelque chose qui a de la vie (Joueur, Allié, Bâtiment)
        Health targetHealth = other.GetComponent<Health>();
        if (targetHealth != null && !targetHealth.IsDead)
        {
            targetHealth.TakeDamage(damageInfo);
        }

        Destroy(gameObject);
    }
}