using UnityEngine;
using SlotMachine.Core;
using SlotMachine.Payouts;

namespace SlotMachine.Audio
{
    /// <summary>
    /// Plays slot machine sound effects in response to SlotMachineController events.
    /// Gracefully skips unassigned clips so the game runs cleanly without audio assets.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private SlotMachineController machineController;

        [Header("Sound Effects")]
        [SerializeField] private AudioClip spinStartClip;
        [SerializeField] private AudioClip reelStopClip;
        [SerializeField] private AudioClip winClip;
        [SerializeField] private AudioClip bonusClip;

        private AudioSource _sfxSource;

        private void Awake()
        {
            _sfxSource = GetComponent<AudioSource>();
        }

        private void OnEnable()
        {
            if (machineController == null) return;

            machineController.OnSpinStarted += HandleSpinStarted;
            machineController.OnReelStopped += HandleReelStopped;
            machineController.OnSpinCompleted += HandleSpinCompleted;
        }

        private void OnDisable()
        {
            if (machineController == null) return;

            machineController.OnSpinStarted -= HandleSpinStarted;
            machineController.OnReelStopped -= HandleReelStopped;
            machineController.OnSpinCompleted -= HandleSpinCompleted;
        }

        private void HandleSpinStarted() => PlayOneShot(spinStartClip);
        private void HandleReelStopped() => PlayOneShot(reelStopClip);

        private void HandleSpinCompleted(SpinResult result)
        {
            if (result == null) return;

            if (result.BonusFreeSpinsAwarded > 0)
            {
                PlayOneShot(bonusClip != null ? bonusClip : winClip);
            }
            else if (result.IsWin)
            {
                PlayOneShot(winClip);
            }
        }

        private void PlayOneShot(AudioClip clip)
        {
            if (_sfxSource != null && clip != null)
            {
                _sfxSource.PlayOneShot(clip);
            }
        }
    }
}
