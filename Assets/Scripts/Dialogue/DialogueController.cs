using System;
using System.Collections.Generic;
using UnityEngine;

namespace UltimaChamada.Dialogue
{
    public sealed class DialogueController : MonoBehaviour
    {
        private readonly List<string> sessionLines = new List<string>();
        private int lineIndex;
        public bool IsOpen { get; private set; }
        public string CurrentSpeaker { get; private set; } = "";
        public string CurrentLine => IsOpen ? sessionLines[lineIndex] : "";
        public event Action<bool> OpenChanged;
        public event Action<string, string> LineChanged;
        // UI02-TYPE: the presentation may consume an Advance to finish revealing the current line.
        public Func<bool> TryCompletePresentation { get; set; }
        public bool TryOpen(DialogueData data)
        {
            if (!isActiveAndEnabled || IsOpen || data == null || !data.IsValid) return false;
            sessionLines.Clear();
            foreach (var line in data.Lines)
                if (!string.IsNullOrWhiteSpace(line)) sessionLines.Add(line);
            CurrentSpeaker = data.Speaker;
            lineIndex = 0;
            IsOpen = true;
            OpenChanged?.Invoke(true);
            if (IsOpen) LineChanged?.Invoke(CurrentSpeaker, CurrentLine);
            return true;
        }

        public void Advance()
        {
            if (!IsOpen) return;
            if (TryCompletePresentation != null && TryCompletePresentation()) return;
            if (lineIndex + 1 >= sessionLines.Count) Close();
            else
            {
                lineIndex++;
                LineChanged?.Invoke(CurrentSpeaker, CurrentLine);
            }
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            sessionLines.Clear();
            lineIndex = 0;
            CurrentSpeaker = "";
            OpenChanged?.Invoke(false);
        }

        private void OnDisable() => Close();
    }
}
