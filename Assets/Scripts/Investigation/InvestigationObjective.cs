namespace UltimaChamada.Investigation
{
    // Pure function of progress; no mission system (ADR-004). No counts or owner names (UI01-OBJ).
    public static class InvestigationObjective
    {
        public static string Text(int found, int required, bool recovered, bool discovered)
        {
            if (!discovered) return "Objetivo: explore a praça e procure fragmentos.";
            switch (InvestigationNpc.SelectStage(found, required, recovered))
            {
                case InvestigationNpc.Stage.Recovered:
                    return "Objetivo: atravesse o portão ao sul, rumo à Cafeteria.";
                case InvestigationNpc.Stage.Ready:
                    return "Objetivo: descubra a quem pertence esta memória.";
                case InvestigationNpc.Stage.Partial:
                    return "Objetivo: continue procurando pistas.";
                default:
                    return "Objetivo: continue procurando pistas.";
            }
        }
    }
}
