using UnityEngine;

[CreateAssetMenu(fileName = "Symbol_", menuName = "SlotGame/Symbol Data")]
public class SymbolData : ScriptableObject
{
    [SerializeField] private string symbolName = "Symbol";
    [SerializeField] private Sprite sprite;

    [Tooltip("Payout = bet x this value when all 3 reels show this symbol.")]
    [SerializeField] private int tripleMultiplier = 5;

    [Tooltip("Bonus: payout = bet x this value when reels 1 and 2 show this symbol. 0 = no bonus.")]
    [SerializeField] private float pairMultiplier = 0f;

    [Tooltip("Relative chance of landing. Higher = more common.")]
    [SerializeField, Min(1)] private int weight = 1;

    public string SymbolName => symbolName;
    public Sprite Sprite => sprite;
    public int TripleMultiplier => tripleMultiplier;
    public float PairMultiplier => pairMultiplier;
    public int Weight => weight;
}