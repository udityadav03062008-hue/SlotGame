using System.Collections;
using UnityEngine;

/// <summary>Game flow: choose bet, decide outcome, animate, pay out.</summary>
public class SlotMachine : MonoBehaviour
{
    [SerializeField] private Reel[] reels;
    [SerializeField] private SymbolData[] symbols;
    [SerializeField] private SlotUI ui;
    [SerializeField] private Lever lever;
    [SerializeField] private int startingCredits = 500;
    [SerializeField] private int[] betOptions = { 10, 50, 100 };

    private SymbolRandomizer randomizer;
    private int credits;
    private int betIndex;
    private bool isSpinning;

    private int Bet => betOptions[betIndex];

    private void Start()
    {
        randomizer = new SymbolRandomizer(symbols);
        foreach (Reel reel in reels) reel.Initialise(randomizer);
        Restart();
    }

    /// <summary>Popup "Yes" button.</summary>
    public void Restart()
    {
        credits = startingCredits;
        betIndex = 0;
        ui.ShowPopup(false);
        Refresh("Pull to spin");
    }

    /// <summary>Right arrow passes 1, left arrow passes -1.</summary>
    public void ChangeBet(int direction)
    {
        if (isSpinning) return;
        betIndex = Mathf.Clamp(betIndex + direction, 0, betOptions.Length - 1);
        Refresh("Pull to spin");
    }

    /// <summary>Spin / lever button.</summary>
    public void Spin()
    {
        if (!isSpinning && credits >= Bet) StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        isSpinning = true;
        credits -= Bet;
        Refresh("Spinning...");
        StartCoroutine(lever.Pull());

        // The outcome is fixed before the reels move.
        var result = new SymbolData[reels.Length];
        var spins = new Coroutine[reels.Length];
        for (int i = 0; i < reels.Length; i++)
        {
            result[i] = randomizer.Next();
            spins[i] = StartCoroutine(reels[i].Spin(result[i], 20 + i * 6, 2f + i * 0.4f, randomizer));
        }
        foreach (Coroutine spin in spins) yield return spin;

        int winnings = PayoutCalculator.Calculate(result, Bet);
        credits += winnings;
        isSpinning = false;

        // Lower the bet automatically if it is no longer affordable.
        while (betIndex > 0 && credits < Bet) betIndex--;
        Refresh(winnings > 0 ? $"YOU WIN {winnings}!" : "No win - pull again!");
        if (credits < Bet) ui.ShowPopup(true);
    }

    private void Refresh(string message) =>
        ui.Show(credits, Bet, message, !isSpinning && credits >= Bet, !isSpinning);
}
