using UnityEngine;

[CreateAssetMenu(menuName = "Augment/Effects/Mana Boost")]
public class ManaBoostEffect : AugmentEffect
{
    public float ManaBoost = 1f;

    public override void Apply(GameObject player)
    {
        ManaSystem manaSystem = player.GetComponent<ManaSystem>();
        if (manaSystem != null)
        {
            manaSystem.passiveRegenRate *= ManaBoost;
            Debug.Log($"Mana boost appliqué ! Nouveau regen : {manaSystem.passiveRegenRate}, Nouveau drain : {manaSystem.elementDrainRate}");
        }

    }
    protected override object[] GetDescriptionValues()
    {
        return new object[] { ManaBoost };
    }
}
