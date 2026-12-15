using System;
using System.Linq;

/// <summary>Weighted random symbol picker. Outcomes are decided here, never by animation timing.</summary>
public class SymbolRandomizer
{
    private readonly SymbolData[] symbols;
    private readonly int totalWeight;
    private readonly Random random = new Random(Guid.NewGuid().GetHashCode());

    public SymbolRandomizer(SymbolData[] symbols)
    {
        this.symbols = symbols;
        totalWeight = symbols.Sum(s => s.weight);
    }

    public SymbolData Next()
    {
        int roll = random.Next(totalWeight);
        foreach (SymbolData symbol in symbols)
        {
            roll -= symbol.weight;
            if (roll < 0) return symbol;
        }
        return symbols[symbols.Length - 1];
    }
}
