using UnityEngine;

[CreateAssetMenu(menuName = "Augment/Effects/Stamina Boost")]
public class StaminaBoostEffect : AugmentEffect
{
    public float bonusStamina = 1f;

    public override void Apply(GameObject player)
    {
        CharStam charStam = player.GetComponent<CharStam>();
        if (charStam != null)
        {
            charStam.maxStamina += bonusStamina;
            charStam.RefreshUIBars();
        }
    }
    protected override object[] GetDescriptionValues()
    {
        return new object[] { bonusStamina };
    }
}
