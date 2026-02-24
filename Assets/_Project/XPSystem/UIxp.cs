using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIxp : MonoBehaviour
{
    [Header("Points de Compétence")]
    public TextMeshProUGUI skillPointsText;

    [Header("Barre d'XP & Niveau")]
    public Image xpBarFill;

    private void Start()
    {
        if (PlayerProgressManager.Instance != null)
        {
            PlayerProgressManager.Instance.OnXPChanged += UpdateXP;
            PlayerProgressManager.Instance.OnSkillPointsChanged += UpdateSkillPoints;

            UpdateXP(PlayerProgressManager.Instance.TotalXP, PlayerProgressManager.Instance.Level);
            UpdateSkillPoints(PlayerProgressManager.Instance.SkillPoints);
        }
    }

    private void OnDestroy()
    {
        if (PlayerProgressManager.Instance != null)
        {
            PlayerProgressManager.Instance.OnXPChanged -= UpdateXP;
            PlayerProgressManager.Instance.OnSkillPointsChanged -= UpdateSkillPoints;
        }
    }

    private void UpdateXP(int totalXP, int level)
    {
        if (xpBarFill != null)
            xpBarFill.fillAmount = PlayerProgressManager.Instance.GetLevelProgress();
    }

    private void UpdateSkillPoints(int newSkillPoints)
    {
        if (skillPointsText != null)
            skillPointsText.text = newSkillPoints.ToString();
    }
}