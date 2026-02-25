using UnityEngine;

[CreateAssetMenu(menuName = "Augment/Effects/Mana Total Boost")]
public class ManaTotalBoostEffect : AugmentEffect
{
    public int bonusMana = 50;

    public override void Apply(GameObject player)
    {
        ManaSystem manaSystem = player.GetComponent<ManaSystem>();

        if (manaSystem != null)
        {
            manaSystem.maxMana += bonusMana;
            Debug.Log($"Mana total augmentée ! Nouveau total : {manaSystem.maxMana}");
        }
    }
    protected override object[] GetDescriptionValues()
    {
        return new object[] { bonusMana };
    }
}
