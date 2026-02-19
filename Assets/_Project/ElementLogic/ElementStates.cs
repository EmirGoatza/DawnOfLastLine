using UnityEngine;

static public class ElementStates
{
    public enum ElementType
    {
        Physical,
        Fire,
        Electricity,
        Water
    }


    public enum ElementEffect
    {
        None,
        Burn,
        Shock,
        Slow
    }

    public struct Defense
    { 
        public float defense;
        public float ElementType;
    }
}
