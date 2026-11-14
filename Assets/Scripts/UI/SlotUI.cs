using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotUI : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text betText;
    [SerializeField] private TMP_Text winText;
    [SerializeField] private TMP_Text statusText;

    [Header("Buttons")]
    [SerializeField] private Button spinButton;
    [SerializeField] private Button leverButton;
    [SerializeField] private Button betUpButton;
    [SerializeField] private Button betDownButton;
    [SerializeField] private Button quitButton;

    [Header("Lever")]
    [SerializeField] private Image leverImage;
    [SerializeField] private Sprite leverUpSprite;
    [SerializeField] private Sprite leverDownSprite;

    [Header("Popup")]
    [SerializeField] private GameObject popupRoot;
    [SerializeField] private TMP_Text popupMessage;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    public event Action SpinClicked;
    public event Action BetUpClicked;
    public event Action BetDownClicked;
    public event Action QuitClicked;

    private Action onPopupYes;
    private Action onPopupNo;
    private Coroutine winCountRoutine;

    private void Awake()
    {
        spinButton.onClick.AddListener(() => SpinClicked?.Invoke());
        leverButton.onClick.AddListener(() => SpinClicked?.Invoke());
        betUpButton.onClick.AddListener(() => BetUpClicked?.Invoke());
        betDownButton.onClick.AddListener(() => BetDownClicked?.Invoke());
        quitButton.onClick.AddListener(() => QuitClicked?.Invoke());
        yesButton.onClick.AddListener(() => ClosePopup(onPopupYes));
        noButton.onClick.AddListener(() => ClosePopup(onPopupNo));

        popupRoot.SetActive(false);
    }

    // ---------- Simple setters ----------

    public void SetBalance(int balance) => balanceText.text = $"BALANCE: {balance}";
    public void SetBet(int bet) => betText.text = $"BET {bet}";
    public void SetStatus(string message) => statusText.text = message;

    public void SetWin(int amount, bool animate)
    {
        if (winCountRoutine != null) StopCoroutine(winCountRoutine);

        if (animate && amount > 0) winCountRoutine = StartCoroutine(CountUpWin(amount));
        else winText.text = $"WIN: {amount}";
    }

    public void SetInteractable(bool value)
    {
        spinButton.interactable = value;
        leverButton.interactable = value;
        betUpButton.interactable = value;
        betDownButton.interactable = value;
        quitButton.interactable = value;
    }

    // ---------- Animations ----------

    public void PlayLeverPull()
    {
        StartCoroutine(LeverRoutine());
    }

    private IEnumerator LeverRoutine()
    {
        leverImage.sprite = leverDownSprite;
        yield return new WaitForSeconds(0.35f);
        leverImage.sprite = leverUpSprite;
    }

    private IEnumerator CountUpWin(int target)
    {
        const float duration = 0.8f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            winText.text = $"WIN: {Mathf.RoundToInt(Mathf.Lerp(0, target, elapsed / duration))}";
            yield return null;
        }
        winText.text = $"WIN: {target}";
    }

    // ---------- Popup ----------

    public void ShowConfirm(string message, Action onYes, Action onNo)
    {
        onPopupYes = onYes;
        onPopupNo = onNo;
        popupMessage.text = message;
        popupRoot.SetActive(true);
    }

    private void ClosePopup(Action callback)
    {
        popupRoot.SetActive(false);
        callback?.Invoke();
    }
}