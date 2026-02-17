using UnityEngine;

/// <summary>
/// Composant à attacher sur tout objet qui donne de l'XP au joueur
/// (ennemis, coffres, orbes, fins de niveau, etc.).
///
/// USAGE :
///   - Attache ce script sur un ennemi et règle `xpReward` dans l'Inspector.
///   - Appelle `GiveXP()` quand l'ennemi meurt, le niveau se termine, etc.
///
/// EXEMPLE SUR UN ENNEMI :
///   void Die() {
///       GetComponent<XPSource>()?.GiveXP();
///       Destroy(gameObject);
///   }
/// </summary>
public class XPSource : MonoBehaviour
{
    [Header("Récompense XP")]
    [Tooltip("XP accordé quand cet objet est détruit / complété.")]
    [SerializeField] private int xpReward = 25;

    [Tooltip("Si true, l'XP ne peut être donné qu'une seule fois.")]
    [SerializeField] private bool oneTimeOnly = true;

    private bool _alreadyGiven = false;

    /// <summary>
    /// Donne l'XP configuré au joueur.
    /// </summary>
    public void GiveXP()
    {
        if (oneTimeOnly && _alreadyGiven) return;
        _alreadyGiven = true;

        if (PlayerProgressManager.Instance == null)
        {
            Debug.LogWarning("[XPSource] PlayerProgressManager introuvable !");
            return;
        }

        PlayerProgressManager.Instance.AddXP(xpReward);
        Debug.Log($"[XPSource] +{xpReward} XP accordé depuis {gameObject.name}");
    }
}
