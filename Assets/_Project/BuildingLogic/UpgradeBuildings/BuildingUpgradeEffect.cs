using UnityEngine;

public abstract class BuildingUpgradeEffect : ScriptableObject
{
    public abstract void Apply(GameObject building);
}
