using UnityEngine;

namespace UltimaChamada.UI
{
    // UI02-TYPE: how many characters of a line are visible after `elapsed` unscaled seconds.
    public static class DialogueReveal
    {
        public static int VisibleCharacters(int total, float elapsed, float charactersPerSecond)
        {
            if (total <= 0) return 0;
            if (charactersPerSecond <= 0f) return total;
            return Mathf.Clamp(Mathf.FloorToInt(elapsed * charactersPerSecond), 0, total);
        }
    }
}
