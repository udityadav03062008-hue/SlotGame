using UnityEngine;

/// <summary>One reel symbol. Create via Assets > Create > Slot > Symbol.</summary>
[CreateAssetMenu(menuName = "Slot/Symbol")]
public class SymbolData : ScriptableObject
{
    public Sprite sprite;
    [Min(1)] public int weight = 10;            // higher = appears more often
    [Min(0)] public int payoutMultiplier = 5;   // winnings = bet x multiplier
    public bool isWild;                         // unused: the art has no Wild symbol
}
