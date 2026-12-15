using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Display only; contains no game rules.</summary>
public class SlotUI : MonoBehaviour
{
    [SerializeField] private TMP_Text creditsText, betText, messageText;
    [SerializeField] private Button spinButton, lowerBetButton, raiseBetButton;
    [SerializeField] private GameObject playAgainPopup;

    public void Show(int credits, int bet, string message, bool canSpin, bool canChangeBet)
    {
        creditsText.text = $"Credits: {credits}";
        betText.text = $"Bet: {bet}";
        messageText.text = message;
        spinButton.interactable = canSpin;
        lowerBetButton.interactable = canChangeBet;
        raiseBetButton.interactable = canChangeBet;
    }

    /// <summary>Also used by the popup's "No" button to close it.</summary>
    public void ShowPopup(bool visible) => playAgainPopup.SetActive(visible);
}
