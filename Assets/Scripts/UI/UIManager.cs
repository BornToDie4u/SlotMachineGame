using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SlotMachine.Core;
using SlotMachine.Payouts;

namespace SlotMachine.UI
{
    /// <summary>
    /// Manages HUD elements, player input buttons, and win/bonus feedback banners
    /// by subscribing to SlotMachineController events.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("Core Reference")]
        [SerializeField] private SlotMachineController machineController;

        [Header("HUD Text")]
        [SerializeField] private TMP_Text creditsText;
        [SerializeField] private TMP_Text betText;
        [SerializeField] private TMP_Text freeSpinsText;
        [SerializeField] private TMP_Text statusBannerText;

        [Header("Celebration Popup")]
        [SerializeField] private JackpotPopupView jackpotPopup;

        [Header("Controls")]
        [SerializeField] private Button spinButton;
        [SerializeField] private Button increaseBetButton;
        [SerializeField] private Button decreaseBetButton;
        [SerializeField] private Button autoSpinButton;
        [SerializeField] private TMP_Text autoSpinButtonLabel;

        private void OnEnable()
        {
            if (machineController == null) return;

            machineController.OnCreditsChanged += UpdateCreditsUI;
            machineController.OnBetChanged += UpdateBetUI;
            machineController.OnFreeSpinsChanged += UpdateFreeSpinsUI;
            machineController.OnSpinStarted += HandleSpinStarted;
            machineController.OnSpinCompleted += HandleSpinCompleted;
            machineController.OnStateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            if (machineController == null) return;

            machineController.OnCreditsChanged -= UpdateCreditsUI;
            machineController.OnBetChanged -= UpdateBetUI;
            machineController.OnFreeSpinsChanged -= UpdateFreeSpinsUI;
            machineController.OnSpinStarted -= HandleSpinStarted;
            machineController.OnSpinCompleted -= HandleSpinCompleted;
            machineController.OnStateChanged -= HandleStateChanged;
        }

        private void Start()
        {
            if (spinButton != null) spinButton.onClick.AddListener(() => machineController.Spin());
            if (increaseBetButton != null) increaseBetButton.onClick.AddListener(() => machineController.IncreaseBet());
            if (decreaseBetButton != null) decreaseBetButton.onClick.AddListener(() => machineController.DecreaseBet());
            if (autoSpinButton != null) autoSpinButton.onClick.AddListener(HandleAutoSpinClicked);

            if (statusBannerText != null)
            {
                statusBannerText.text = "Place your bet and press SPIN!";
            }
        }

        private void UpdateCreditsUI(int credits)
        {
            if (creditsText != null) creditsText.text = $"CREDITS: {credits}";
        }

        private void UpdateBetUI(int bet)
        {
            if (betText != null) betText.text = $"BET: {bet}";
        }

        private void UpdateFreeSpinsUI(int freeSpins)
        {
            if (freeSpinsText != null)
            {
                freeSpinsText.gameObject.SetActive(freeSpins > 0);
                freeSpinsText.text = $"FREE SPINS: {freeSpins}";
            }
        }

        private void HandleSpinStarted()
        {
            if (jackpotPopup != null)
            {
                jackpotPopup.HideImmediate();
            }
            if (statusBannerText != null)
            {
                statusBannerText.text = "Good luck!";
            }
        }

        private void HandleSpinCompleted(SpinResult result)
        {
            if (result != null)
            {
                if (statusBannerText != null)
                {
                    statusBannerText.text = result.SummaryMessage;
                }

                if (result.IsJackpot && jackpotPopup != null)
                {
                    jackpotPopup.Show($"CONGRATULATIONS!\nJACKPOT! +{result.PayoutAmount} CREDITS");
                }
            }
            RefreshAutoSpinLabel();
        }

        private void HandleStateChanged(MachineState state)
        {
            bool isIdle = state == MachineState.Idle;
            if (spinButton != null) spinButton.interactable = isIdle && machineController.CanSpin();
            if (increaseBetButton != null) increaseBetButton.interactable = isIdle;
            if (decreaseBetButton != null) decreaseBetButton.interactable = isIdle;
        }

        private void HandleAutoSpinClicked()
        {
            machineController.ToggleAutoSpin();
            RefreshAutoSpinLabel();
        }

        private void RefreshAutoSpinLabel()
        {
            if (autoSpinButtonLabel != null && machineController != null)
            {
                autoSpinButtonLabel.text = machineController.IsAutoSpinEnabled ? "AUTO: ON" : "AUTO: OFF";
            }
        }
    }
}
