using UnityEngine;

[CreateAssetMenu(menuName = "Building/Creation")]
public class BuildingCreationData : ScriptableObject
{
    public string buildingName;
    [TextArea] public string description;
    public int cost;
    public Sprite icon;
    public GameObject buildingPrefab; 

    [Header("Placement Settings")]
    public Vector3 spawnOffset;
    public Vector3 spawnRotationOffset;
}



