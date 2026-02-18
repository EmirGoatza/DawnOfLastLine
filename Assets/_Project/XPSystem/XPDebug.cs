using UnityEngine;

public class DebugXP : MonoBehaviour
{
    [Header("Quantité d'XP à ajouter")]
    public int xpAmount = 100;

    [Header("Compétence à tester")]
    public SkillType skillToTest = SkillType.Fire;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
            PlayerProgressManager.Instance.AddXP(xpAmount);

        if (Input.GetKeyDown(KeyCode.U))
            PlayerProgressManager.Instance.TryUnlock(skillToTest);

        if (Input.GetKeyDown(KeyCode.R))
            PlayerProgressManager.Instance.ResetAllProgress();
    }

    // Ces boutons apparaissent en faisant clic droit sur le composant
    [ContextMenu("➕ Ajouter XP")]
    void AddXP() => PlayerProgressManager.Instance.AddXP(xpAmount);

    [ContextMenu("🔓 Débloquer compétence")]
    void Unlock() => PlayerProgressManager.Instance.TryUnlock(skillToTest);

    [ContextMenu("📊 Afficher état dans Console")]
    void PrintState()
    {
        var mgr = PlayerProgressManager.Instance;
        Debug.Log("──────────────────────────────");
        Debug.Log($"Niveau       : {mgr.Level}");
        Debug.Log($"XP total     : {mgr.TotalXP}");
        Debug.Log($"XP ce niveau : {mgr.GetXPInCurrentLevel()} / {mgr.GetXPToNextLevel()}");
        Debug.Log($"Skill points : {mgr.SkillPoints}");
        Debug.Log($"Feu          : {mgr.FireUnlocked}");
        Debug.Log($"Eau          : {mgr.WaterUnlocked}");
        Debug.Log($"Électricité  : {mgr.ElectricityUnlocked}");
        Debug.Log($"Feu Spé 1    : {mgr.FireSpecial1Unlocked}");
        Debug.Log($"Feu Spé 2    : {mgr.FireSpecial2Unlocked}");
        Debug.Log("──────────────────────────────");
    }

    [ContextMenu("🗑 Reset progression")]
    void Reset() => PlayerProgressManager.Instance.ResetAllProgress();
}