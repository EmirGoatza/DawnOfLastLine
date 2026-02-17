using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Exemple de menu "Arbre de compétences" pré-partie.
/// Attache ce script à un GameObject dans ta scène de menu.
///
/// SETUP dans Unity :
///  1. Crée un Canvas avec des boutons pour chaque compétence.
///  2. Assigne les références dans l'Inspector.
///  3. Chaque bouton appelle la méthode correspondante (ex. : OnClickUnlockFire).
/// </summary>
public class SkillTreeUI : MonoBehaviour
{
    private PlayerProgressManager _mgr;

    [Header("─── Affichage général ──────────────────────")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text xpText;
    [SerializeField] private TMP_Text skillPointsText;
    [SerializeField] private Slider   xpProgressBar;

    [Header("─── Boutons Éléments ───────────────────────")]
    [SerializeField] private Button fireButton;
    [SerializeField] private Button waterButton;
    [SerializeField] private Button electricityButton;

    [Header("─── Boutons Attaques Feu ────────────────────")]
    [SerializeField] private Button fireSpecial1Button;
    [SerializeField] private Button fireSpecial2Button;

    [Header("─── Boutons Attaques Eau ────────────────────")]
    [SerializeField] private Button waterSpecial1Button;
    [SerializeField] private Button waterSpecial2Button;

    [Header("─── Boutons Attaques Électricité ─────────────")]
    [SerializeField] private Button electricitySpecial1Button;
    [SerializeField] private Button electricitySpecial2Button;

    // ─── Lifecycle ────────────────────────────────────────────────────────────

    private void Start()
    {
        _mgr = PlayerProgressManager.Instance;

        // Abonnement aux événements pour mise à jour automatique de l'UI
        _mgr.OnXPChanged          += OnXPChanged;
        _mgr.OnSkillPointsChanged += OnSkillPointsChanged;
        _mgr.OnSkillUnlocked      += OnSkillUnlocked;

        RefreshAll();
    }

    private void OnDestroy()
    {
        if (_mgr == null) return;
        _mgr.OnXPChanged          -= OnXPChanged;
        _mgr.OnSkillPointsChanged -= OnSkillPointsChanged;
        _mgr.OnSkillUnlocked      -= OnSkillUnlocked;
    }

    // ─── Mise à jour de l'UI ─────────────────────────────────────────────────

    private void RefreshAll()
    {
        RefreshHeader();
        RefreshButtons();
    }

    private void RefreshHeader()
    {
        if (levelText       != null) levelText.text       = $"Niveau {_mgr.Level}";
        if (xpText          != null) xpText.text          = $"XP : {_mgr.TotalXP} ({_mgr.GetXPInCurrentLevel()} / {_mgr.GetXPToNextLevel()})";
        if (skillPointsText != null) skillPointsText.text = $"Points : {_mgr.SkillPoints}";
        if (xpProgressBar   != null) xpProgressBar.value  = _mgr.GetLevelProgress();
    }

    private void RefreshButtons()
    {
        RefreshButton(fireButton,               SkillType.Fire);
        RefreshButton(waterButton,              SkillType.Water);
        RefreshButton(electricityButton,        SkillType.Electricity);
        RefreshButton(fireSpecial1Button,       SkillType.FireSpecial1);
        RefreshButton(fireSpecial2Button,       SkillType.FireSpecial2);
        RefreshButton(waterSpecial1Button,      SkillType.WaterSpecial1);
        RefreshButton(waterSpecial2Button,      SkillType.WaterSpecial2);
        RefreshButton(electricitySpecial1Button,SkillType.ElectricitySpecial1);
        RefreshButton(electricitySpecial2Button,SkillType.ElectricitySpecial2);
    }

    /// <summary>
    /// Met à jour l'état visuel d'un bouton selon l'état de la compétence.
    /// </summary>
    private void RefreshButton(Button btn, SkillType skill)
    {
        if (btn == null) return;

        bool unlocked = _mgr.IsUnlocked(skill);
        int  cost     = _mgr.GetCost(skill);
        bool canAfford = _mgr.SkillPoints >= cost;

        // Désactive le bouton si déjà débloqué
        btn.interactable = !unlocked && canAfford;

        // Met à jour le texte du bouton
        TMP_Text label = btn.GetComponentInChildren<TMP_Text>();
        if (label != null)
        {
            string name = _mgr.GetDisplayName(skill);
            label.text = unlocked
                ? $"✓ {name}"
                : $"{name}\n({cost} pts)";
        }
    }

    // ─── Événements ──────────────────────────────────────────────────────────

    private void OnXPChanged(int xp, int level)       => RefreshHeader();
    private void OnSkillPointsChanged(int points)     => RefreshButtons();
    private void OnSkillUnlocked(SkillType skill)     => RefreshButtons();

    // ─── Callbacks des boutons (à assigner dans l'Inspector OnClick) ──────────

    public void OnClickUnlockFire()               => TryUnlock(SkillType.Fire);
    public void OnClickUnlockWater()              => TryUnlock(SkillType.Water);
    public void OnClickUnlockElectricity()        => TryUnlock(SkillType.Electricity);
    public void OnClickUnlockFireSpecial1()       => TryUnlock(SkillType.FireSpecial1);
    public void OnClickUnlockFireSpecial2()       => TryUnlock(SkillType.FireSpecial2);
    public void OnClickUnlockWaterSpecial1()      => TryUnlock(SkillType.WaterSpecial1);
    public void OnClickUnlockWaterSpecial2()      => TryUnlock(SkillType.WaterSpecial2);
    public void OnClickUnlockElectricity1()       => TryUnlock(SkillType.ElectricitySpecial1);
    public void OnClickUnlockElectricity2()       => TryUnlock(SkillType.ElectricitySpecial2);

    private void TryUnlock(SkillType skill)
    {
        bool success = _mgr.TryUnlock(skill);
        if (!success)
        {
            Debug.Log($"[SkillTreeUI] Impossible de débloquer {skill}");
        }
    }
}
