// Editor authoring only (UI03): audio, music and pause wiring in PracaTeste. Kept as an entry point;
// the wiring now lives in Ui04Setup so PracaTeste and the V2 plaza share one implementation (UI04-AUDIO).
// Run after Ui02Setup.ConfigureScenes. Batch: copy this file and Ui04Setup.cs to Assets/Editor/_AgentTemp/, run
//   Unity -batchmode -projectPath . -executeMethod Ui03Setup.ConfigureScene -quit
// then delete Assets/Editor/_AgentTemp.
public static class Ui03Setup
{
    public static void ConfigureScene() => Ui04Setup.ConfigurePracaTeste();
}
