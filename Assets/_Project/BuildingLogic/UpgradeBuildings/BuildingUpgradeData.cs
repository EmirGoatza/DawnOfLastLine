using UnityEngine;

[CreateAssetMenu(menuName = "Building/Upgrade")]
public class BuildingUpgradeData : ScriptableObject
{
    public string upgradeName;
    [TextArea] public string description;
    public int cost;
    public Sprite icon;

    public BuildingUpgradeEffect effect;
}
