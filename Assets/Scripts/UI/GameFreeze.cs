using UnityEngine;

namespace UltimaChamada.UI
{
    // Freezes the game under an overlay (pause, video): stops scaled time and disables the given
    // behaviours, then restores both exactly as they were.
    public sealed class GameFreeze
    {
        private readonly Behaviour[] behaviours;
        private bool[] wasEnabled = new bool[0];
        private float savedTimeScale = 1f;

        public GameFreeze(Behaviour[] behaviours) => this.behaviours = behaviours ?? new Behaviour[0];

        public bool IsFrozen { get; private set; }

        public void Freeze()
        {
            if (IsFrozen) return;
            IsFrozen = true;
            savedTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            wasEnabled = new bool[behaviours.Length];
            for (var i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] == null) continue;
                wasEnabled[i] = behaviours[i].enabled;
                behaviours[i].enabled = false;
            }
        }

        public void Release()
        {
            if (!IsFrozen) return;
            IsFrozen = false;
            for (var i = 0; i < behaviours.Length; i++)
                if (behaviours[i] != null) behaviours[i].enabled = wasEnabled[i];
            Time.timeScale = savedTimeScale;
        }
    }
}
