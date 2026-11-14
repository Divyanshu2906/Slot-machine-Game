using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SlotMachine : MonoBehaviour
{
    private const int ReelCount = 3;

    [Header("Game Data")]
    [SerializeField] private List<SymbolData> symbols = new List<SymbolData>();
    [SerializeField] private int startingBalance = 1000;
    [SerializeField] private int[] betOptions = { 10, 50, 100 }; 
    [SerializeField] private int jackpotMultiplierThreshold = 50;

    [Header("Scene References")]
    [SerializeField] private Reel[] reels = new Reel[ReelCount];
    [SerializeField] private SlotUI ui;

    [Header("Timing")]
    [SerializeField] private float spinTimeBeforeFirstStop = 1.0f;
    [SerializeField] private float delayBetweenReelStops = 0.45f;
    [SerializeField] private float winPulseDuration = 1.5f;

    [Header("Audio (optional - leave empty to disable)")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip spinClip;
    [SerializeField] private AudioClip reelStopClip;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip jackpotClip;

    private Wallet wallet;
    private SymbolRandomizer randomizer;
    private int betIndex;
    private bool isSpinning;

    private int CurrentBet => betOptions[betIndex];

    private void OnEnable()
    {
        ui.SpinClicked += HandleSpin;
        ui.BetUpClicked += HandleBetUp;
        ui.BetDownClicked += HandleBetDown;
        ui.QuitClicked += HandleQuit;
    }

    private void OnDisable()
    {
        ui.SpinClicked -= HandleSpin;
        ui.BetUpClicked -= HandleBetUp;
        ui.BetDownClicked -= HandleBetDown;
        ui.QuitClicked -= HandleQuit;
    }

    private void Start()
    {
        randomizer = new SymbolRandomizer(symbols);
        wallet = new Wallet(startingBalance);
        wallet.BalanceChanged += ui.SetBalance;

        foreach (Reel reel in reels)
        {
            reel.Initialize(randomizer);
            reel.Stopped += OnReelStopped;
        }

        ResetGame();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) HandleSpin();
    }

    // ---------- Input handlers ----------

    private void HandleSpin()
    {
        if (isSpinning) return;

        if (!wallet.TrySpend(CurrentBet))
        {
            ShowOutOfCredits();
            return;
        }
        StartCoroutine(SpinRoutine(CurrentBet));
    }

    private void HandleBetUp()
    {
        if (isSpinning) return;
        bool hasNext = betIndex + 1 < betOptions.Length;
        if (hasNext && betOptions[betIndex + 1] <= wallet.Balance)
        {
            betIndex++;
            ui.SetBet(CurrentBet);
        }
    }

    private void HandleBetDown()
    {
        if (isSpinning || betIndex == 0) return;
        betIndex--;
        ui.SetBet(CurrentBet);
    }

    private void HandleQuit()
    {
        if (isSpinning) return;
        ui.ShowConfirm("Reset the game?", ResetGame, null);
    }

    // ---------- Core spin sequence ----------

    private IEnumerator SpinRoutine(int bet)
    {
        isSpinning = true;
        ui.SetInteractable(false);
        ui.SetWin(0, false);
        ui.SetStatus("Good luck!");
        ui.PlayLeverPull();
        PlaySfx(spinClip);

        SymbolData[] top = new SymbolData[ReelCount];
        SymbolData[] middle = new SymbolData[ReelCount];
        SymbolData[] bottom = new SymbolData[ReelCount];
        for (int i = 0; i < ReelCount; i++)
        {
            top[i] = randomizer.Next();
            middle[i] = randomizer.Next();
            bottom[i] = randomizer.Next();
        }

        foreach (Reel reel in reels) reel.StartSpin();
        yield return new WaitForSeconds(spinTimeBeforeFirstStop);

        for (int i = 0; i < ReelCount; i++)
        {
            reels[i].StopOn(top[i], middle[i], bottom[i]);
            if (i < ReelCount - 1)
                yield return new WaitForSeconds(delayBetweenReelStops);
        }
        yield return new WaitUntil(() => reels.All(r => !r.IsSpinning));

        SpinOutcome outcome = PayoutCalculator.Evaluate(middle, bet);
        yield return ShowOutcome(outcome);

        ClampBetToBalance();
        isSpinning = false;
        ui.SetInteractable(true);

        if (wallet.Balance < betOptions[0])
            ShowOutOfCredits();
    }

    private IEnumerator ShowOutcome(SpinOutcome outcome)
    {
        if (!outcome.IsWin)
        {
            ui.SetStatus("No win - try again!");
            yield break;
        }

        wallet.Add(outcome.Payout);
        ui.SetWin(outcome.Payout, true);

        bool isJackpot = outcome.Type == WinType.Triple
                         && outcome.Symbol.TripleMultiplier >= jackpotMultiplierThreshold;

        if (isJackpot)
            ui.SetStatus("*** JACKPOT! ***");
        else if (outcome.Type == WinType.Triple)
            ui.SetStatus($"3x {outcome.Symbol.SymbolName}!");
        else
            ui.SetStatus($"Bonus: 2x {outcome.Symbol.SymbolName}");

        PlaySfx(isJackpot ? jackpotClip : winClip);

        for (int i = 0; i < outcome.WinningReelCount; i++)
            StartCoroutine(reels[i].PulseMiddleSymbol(winPulseDuration));
        yield return new WaitForSeconds(winPulseDuration);
    }

    // ---------- Helpers ----------

    private void ResetGame()
    {
        wallet.Reset(startingBalance);
        betIndex = 0;
        ui.SetBet(CurrentBet);
        ui.SetWin(0, false);
        ui.SetStatus("Press SPIN to play!");
        ui.SetInteractable(true);
    }

    private void ShowOutOfCredits()
    {
        ui.ShowConfirm("Out of credits!\nStart a new game?", ResetGame, null);
    }

    private void ClampBetToBalance()
    {
        while (betIndex > 0 && betOptions[betIndex] > wallet.Balance) betIndex--;
        ui.SetBet(CurrentBet);
    }

    private void OnReelStopped(Reel reel) => PlaySfx(reelStopClip);

    private void PlaySfx(AudioClip clip)
    {
        if (sfxSource != null && clip != null) sfxSource.PlayOneShot(clip);
    }
}