using UnityEngine;

public enum WinType { None, Pair, Triple }

public readonly struct SpinOutcome
{
    public WinType Type { get; }
    public SymbolData Symbol { get; }
    public int Payout { get; }
    public bool IsWin => Type != WinType.None;

    public int WinningReelCount => Type == WinType.Triple ? 3 : Type == WinType.Pair ? 2 : 0;

    public SpinOutcome(WinType type, SymbolData symbol, int payout)
    {
        Type = type;
        Symbol = symbol;
        Payout = payout;
    }
}

public static class PayoutCalculator
{
    public static SpinOutcome Evaluate(SymbolData[] middleRow, int bet)
    {
        SymbolData first = middleRow[0];
        SymbolData second = middleRow[1];
        SymbolData third = middleRow[2];

        if (first == second && second == third)
            return new SpinOutcome(WinType.Triple, first, bet * first.TripleMultiplier);

        if (first == second && first.PairMultiplier > 0f)
            return new SpinOutcome(WinType.Pair, first, Mathf.RoundToInt(bet * first.PairMultiplier));

        return new SpinOutcome(WinType.None, null, 0);
    }
}