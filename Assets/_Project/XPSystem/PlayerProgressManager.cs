using UnityEngine;
using System;

/// <summary>
/// Singleton central du système de progression.
/// Persiste entre les scènes (DontDestroyOnLoad).
///
/// USAGE RAPIDE :
///   // Gagner de l'XP
///   PlayerProgressManager.Instance.AddXP(50);
///
///   // Vérifier le niveau
///   int lvl = PlayerProgressManager.Instance.Level;
///
///   // Débloquer une compétence (depuis le menu de compétences)
///   PlayerProgressManager.Instance.TryUnlock(SkillType.Fire);
///
///   // Sauvegarde manuelle (sinon auto à chaque changement important)
///   PlayerProgressManager.Instance.ForceSave();
/// </summary>
public class PlayerProgressManager : MonoBehaviour
{
    // Singleton
    public static PlayerProgressManager Instance { get; private set; }

    [Header("Configuration des compétences")]
    [SerializeField] private SkillConfig skillConfig;

    // Données
    private PlayerData _data;

    // Propriétés publiques
    public int  TotalXP      => _data.totalXP;
    public int  Level        => _data.level;
    public int  SkillPoints  => _data.skillPoints;

    // Éléments
    public bool FireUnlocked        => _data.fireUnlocked;
    public bool WaterUnlocked       => _data.waterUnlocked;
    public bool ElectricityUnlocked => _data.electricityUnlocked;

    // Attaques spéciales
    public bool FireSpecial1Unlocked        => _data.fireSpecial1Unlocked;
    public bool FireSpecial2Unlocked        => _data.fireSpecial2Unlocked;
    public bool WaterSpecial1Unlocked       => _data.waterSpecial1Unlocked;
    public bool WaterSpecial2Unlocked       => _data.waterSpecial2Unlocked;
    public bool ElectricitySpecial1Unlocked => _data.electricitySpecial1Unlocked;
    public bool ElectricitySpecial2Unlocked => _data.electricitySpecial2Unlocked;

    // Événements
    public event Action<int, int> OnXPChanged;         // (newXP, level)
    public event Action<int>      OnLevelUp;           // (newLevel)
    public event Action<int>      OnSkillPointsChanged;// (newSkillPoints)
    public event Action<SkillType> OnSkillUnlocked;   // (skill débloqué)

    // Lifecycle
    private void Awake()
    {
        Debug.Log($"[PM] Awake appelé sur {gameObject.name}, Instance existante : {Instance != null}");

        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[PM] Doublon détecté → destruction");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Vérifie que SkillConfig est bien assigné
        if (skillConfig == null)
            Debug.LogError("[PM] SkillConfig non assigné !");

        _data = SaveSystem.Load();
    }

    private void OnApplicationQuit()
    {
        // Sauvegarde automatique à la fermeture du jeu
        SaveSystem.Save(_data);
    }

    // ─── XP & Niveau ─────────────────────────────────────────────────────────

    /// <summary>
    /// Ajoute de l'XP et gère la montée de niveau automatiquement.
    /// </summary>
    public void AddXP(int amount)
    {
        if (amount <= 0) return;

        _data.totalXP += amount;
        CheckLevelUp();

        OnXPChanged?.Invoke(_data.totalXP, _data.level);
        SaveSystem.Save(_data);
    }

    /// <summary>
    /// XP actuel dans le niveau (pour la barre de progression).
    /// ex. : si on a besoin de 100 XP pour level up et qu'on en a 60,
    ///        XP précédent cumulé = 40 → XPInCurrentLevel = 60 - 40 = 20
    /// </summary>
    public int GetXPInCurrentLevel()
    {
        int xpAtStart = skillConfig.GetXPRequiredForLevel(_data.level);
        return _data.totalXP - xpAtStart;
    }

    /// <summary>
    /// XP nécessaire pour passer au niveau suivant.
    /// </summary>
    public int GetXPToNextLevel() => skillConfig.GetXPToNextLevel(_data.level);

    /// <summary>
    /// Progression 0→1 pour une barre de vie/XP.
    /// </summary>
    public float GetLevelProgress()
    {
        int needed = GetXPToNextLevel();
        if (needed == int.MaxValue) return 1f; // niveau max
        int current = GetXPInCurrentLevel();
        return Mathf.Clamp01((float)current / needed);
    }

    private void CheckLevelUp()
    {
        int xpToNext = skillConfig.GetXPToNextLevel(_data.level);

        // Boucle pour gérer plusieurs montées de niveau d'un coup
        while (_data.totalXP >= skillConfig.GetXPRequiredForLevel(_data.level) + xpToNext
               && xpToNext != int.MaxValue)
        {
            _data.level++;
            int gained = skillConfig.GetSkillPointsForLevel(_data.level);
            _data.skillPoints += gained;

            Debug.Log($"[PlayerProgressManager] Level UP ! Niveau {_data.level} — +{gained} points de compétence");

            OnLevelUp?.Invoke(_data.level);
            OnSkillPointsChanged?.Invoke(_data.skillPoints);

            xpToNext = skillConfig.GetXPToNextLevel(_data.level);
        }
    }

    // Déverrouillage de compétences

    /// <summary>
    /// Tente de débloquer une compétence.
    /// Retourne true si le déverrouillage a réussi, false sinon
    /// (déjà débloqué, pas assez de points, prérequis manquant).
    /// </summary>
    public bool TryUnlock(SkillType skill)
    {
        // Vérifie si déjà débloqué
        if (IsUnlocked(skill))
        {
            Debug.Log($"[PlayerProgressManager] {skill} déjà débloqué.");
            return false;
        }

        // Vérifie les prérequis (l'élément doit être débloqué avant ses attaques)
        if (!HasPrerequisite(skill))
        {
            Debug.Log($"[PlayerProgressManager] Prérequis manquant pour {skill}.");
            return false;
        }

        // Vérifie les points disponibles
        int cost = GetCost(skill);
        if (_data.skillPoints < cost)
        {
            Debug.Log($"[PlayerProgressManager] Pas assez de points pour {skill} (coût: {cost}, disponible: {_data.skillPoints}).");
            return false;
        }

        // Tout est bon → on débloque
        _data.skillPoints -= cost;
        SetUnlocked(skill, true);

        OnSkillPointsChanged?.Invoke(_data.skillPoints);
        OnSkillUnlocked?.Invoke(skill);

        Debug.Log($"[PlayerProgressManager] {skill} débloqué ! Points restants : {_data.skillPoints}");
        SaveSystem.Save(_data);
        return true;
    }

    /// <summary>
    /// Vérifie si une compétence est débloquée.
    /// </summary>
    public bool IsUnlocked(SkillType skill) => skill switch
    {
        SkillType.Fire               => _data.fireUnlocked,
        SkillType.Water              => _data.waterUnlocked,
        SkillType.Electricity        => _data.electricityUnlocked,
        SkillType.FireSpecial1       => _data.fireSpecial1Unlocked,
        SkillType.FireSpecial2       => _data.fireSpecial2Unlocked,
        SkillType.WaterSpecial1      => _data.waterSpecial1Unlocked,
        SkillType.WaterSpecial2      => _data.waterSpecial2Unlocked,
        SkillType.ElectricitySpecial1 => _data.electricitySpecial1Unlocked,
        SkillType.ElectricitySpecial2 => _data.electricitySpecial2Unlocked,
        _ => false
    };

    /// <summary>
    /// Retourne le coût en points de compétence d'une compétence.
    /// </summary>
    public int GetCost(SkillType skill) => skill switch
    {
        SkillType.Fire                => skillConfig.fire.cost,
        SkillType.Water               => skillConfig.water.cost,
        SkillType.Electricity         => skillConfig.electricity.cost,
        SkillType.FireSpecial1        => skillConfig.fireSpecial1.cost,
        SkillType.FireSpecial2        => skillConfig.fireSpecial2.cost,
        SkillType.WaterSpecial1       => skillConfig.waterSpecial1.cost,
        SkillType.WaterSpecial2       => skillConfig.waterSpecial2.cost,
        SkillType.ElectricitySpecial1 => skillConfig.electricitySpecial1.cost,
        SkillType.ElectricitySpecial2 => skillConfig.electricitySpecial2.cost,
        _ => 0
    };

    /// <summary>
    /// Retourne le nom affiché d'une compétence.
    /// </summary>
    public string GetDisplayName(SkillType skill) => skill switch
    {
        SkillType.Fire                => skillConfig.fire.displayName,
        SkillType.Water               => skillConfig.water.displayName,
        SkillType.Electricity         => skillConfig.electricity.displayName,
        SkillType.FireSpecial1        => skillConfig.fireSpecial1.displayName,
        SkillType.FireSpecial2        => skillConfig.fireSpecial2.displayName,
        SkillType.WaterSpecial1       => skillConfig.waterSpecial1.displayName,
        SkillType.WaterSpecial2       => skillConfig.waterSpecial2.displayName,
        SkillType.ElectricitySpecial1 => skillConfig.electricitySpecial1.displayName,
        SkillType.ElectricitySpecial2 => skillConfig.electricitySpecial2.displayName,
        _ => "Inconnu"
    };

    // ─── Méthodes internes ────────────────────────────────────────────────────

    private bool HasPrerequisite(SkillType skill) => skill switch
    {
        // Les attaques spéciales nécessitent d'avoir l'élément correspondant
        SkillType.FireSpecial1        => _data.fireUnlocked,
        SkillType.FireSpecial2        => _data.fireUnlocked,
        SkillType.WaterSpecial1       => _data.waterUnlocked,
        SkillType.WaterSpecial2       => _data.waterUnlocked,
        SkillType.ElectricitySpecial1 => _data.electricityUnlocked,
        SkillType.ElectricitySpecial2 => _data.electricityUnlocked,
        // Les éléments n'ont pas de prérequis
        _ => true
    };

    private void SetUnlocked(SkillType skill, bool value)
    {
        switch (skill)
        {
            case SkillType.Fire:               _data.fireUnlocked = value;               break;
            case SkillType.Water:              _data.waterUnlocked = value;              break;
            case SkillType.Electricity:        _data.electricityUnlocked = value;        break;
            case SkillType.FireSpecial1:       _data.fireSpecial1Unlocked = value;       break;
            case SkillType.FireSpecial2:       _data.fireSpecial2Unlocked = value;       break;
            case SkillType.WaterSpecial1:      _data.waterSpecial1Unlocked = value;      break;
            case SkillType.WaterSpecial2:      _data.waterSpecial2Unlocked = value;      break;
            case SkillType.ElectricitySpecial1:_data.electricitySpecial1Unlocked = value;break;
            case SkillType.ElectricitySpecial2:_data.electricitySpecial2Unlocked = value;break;
        }
    }

    // Debug / Admin 

    /// <summary>Sauvegarde forcée manuelle.</summary>
    public void ForceSave() => SaveSystem.Save(_data);

    /// <summary>Réinitialise toute la progression (utilisé pour les tests).</summary>
    [ContextMenu("Reset toute la progression")]
    public void ResetAllProgress()
    {
        _data = new PlayerData();
        SaveSystem.DeleteSave();
        Debug.Log("[PlayerProgressManager] Progression réinitialisée.");
    }

    /// <summary>Ajoute de l'XP en mode debug depuis l'Inspector.</summary>
    [ContextMenu("Debug : +500 XP")]
    private void DebugAddXP() => AddXP(500);

    /// <summary>Ajoute des points de compétence en mode debug.</summary>
    [ContextMenu("Debug : +5 points de compétence")]
    private void DebugAddSkillPoints()
    {
        _data.skillPoints += 5;
        OnSkillPointsChanged?.Invoke(_data.skillPoints);
        SaveSystem.Save(_data);
    }

    /// <summary>Incrémente les stats de partie jouée (à appeler en fin de partie).</summary>
    public void RecordGamePlayed(int enemiesKilled = 0)
    {
        _data.totalGamesPlayed++;
        _data.totalEnemiesKilled += enemiesKilled;
        SaveSystem.Save(_data);
    }
}
