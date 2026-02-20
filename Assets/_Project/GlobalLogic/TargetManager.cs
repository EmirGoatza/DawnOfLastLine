using UnityEngine;
using System.Collections.Generic;

public class TargetManager : MonoBehaviour
{
    public static TargetManager Instance;

    public List<Transform> Buildings = new();
    public List<Transform> Allies = new();

    private void Awake()
    {
        Instance = this;
    }

    public void RegisterBuilding(Transform t) => Buildings.Add(t);
    public void UnregisterBuilding(Transform t) => Buildings.Remove(t);

    public void RegisterAlly(Transform t) => Allies.Add(t);
    public void UnregisterAlly(Transform t) => Allies.Remove(t);
}