/// <summary>Win rule: all reels show the same symbol (Wild matches anything).</summary>
public static class PayoutCalculator
{
    public static int Calculate(SymbolData[] result, int bet)
    {
        SymbolData target = null;
        foreach (SymbolData symbol in result)
        {
            if (symbol.isWild) continue;
            if (target == null) target = symbol;
            else if (target != symbol) return 0;
        }
        // target stays null only when every reel is Wild (jackpot).
        if (target == null) target = result[0];
        return bet * target.payoutMultiplier;
    }
}
