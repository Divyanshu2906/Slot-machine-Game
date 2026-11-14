using System;
using System.Collections.Generic;

public class SymbolRandomizer
{
    private readonly IReadOnlyList<SymbolData> symbols;
    private readonly Random rng;
    private readonly int totalWeight;

    public SymbolRandomizer(IReadOnlyList<SymbolData> symbols, int? seed = null)
    {
        this.symbols = symbols;
        rng = seed.HasValue ? new Random(seed.Value) : new Random();

        foreach (SymbolData symbol in symbols)
            totalWeight += symbol.Weight;
    }

    public SymbolData Next()
    {
        int roll = rng.Next(totalWeight);   

        foreach (SymbolData symbol in symbols)
        {
            if (roll < symbol.Weight) return symbol;
            roll -= symbol.Weight;
        }
        return symbols[symbols.Count - 1];  
    }
}