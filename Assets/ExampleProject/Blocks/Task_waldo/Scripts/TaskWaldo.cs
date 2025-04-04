using System.Collections.Generic;
using UnityEngine;
using Edia;
using UXF;

public class TaskWaldo : XBlock {
    [Header("References")]
    public GameObject StimuliPrefab;
    public GameObject ContentHolder;
    public WaldoChecker WaldoChecker;

    [Space(10)]
    public List<GameObject> LevelPlatforms = new();

    // Privates
    private List<GameObject> Stimuli = new();
    private Willy _waldo;
    private double _timeStarted;

    void Awake() {
        trialSteps.Add(SetUpScene); // STEP 1
        trialSteps.Add(RunTask); // STEP 2
        trialSteps.Add(CheckAndLogResults); // STEP 3
        trialSteps.Add(CleanUp); // STEP 4
    }

#region ----------------------- STEP 1

    private void SetUpScene() {
        ContentHolder.SetActive(true);
        GenerateStimuli();
        SetRandomWaldo();

        Experiment.Instance.WaitOnProceed();
        Experiment.Instance.Proceed();
    }

    [ContextMenu("Generate Stimuli")]
    private void GenerateStimuli() {
        int platformCounter       = 0;
        int amount_of_distractors = Session.instance.CurrentTrial.settings.GetInt("amount_of_distractors");
        LevelPlatforms.Shuffle(); // Randomize placing order
        
        for (var i = 0; i < amount_of_distractors + 1; i++) {
            var randomPosition = GetRandomPosition(LevelPlatforms[platformCounter]);
            var newStimuli     = Instantiate(StimuliPrefab, LevelPlatforms[platformCounter].transform);

            newStimuli.transform.localPosition = new Vector3(randomPosition.x, 0, randomPosition.y);

            var directionToOrigin = Vector3.zero - newStimuli.transform.position;
            newStimuli.transform.rotation = Quaternion.LookRotation(new Vector3(directionToOrigin.x, 0, directionToOrigin.z));

            platformCounter++;
            platformCounter %= LevelPlatforms.Count;

            Stimuli.Add(newStimuli);
        }
    }

    private Vector2 GetRandomPosition(GameObject platform) {
        var randomX = Random.Range(-2f, 2f);
        var randomZ = Random.Range(-4.5f, 4.5f);
        return new Vector2(randomX, randomZ);
    }

    private void SetRandomWaldo() {
        var randomIdx = Random.Range(0, Stimuli.Count);
        _waldo = Stimuli[randomIdx].GetComponent<Willy>();
        _waldo.gameObject.name = "Waldo";
        _waldo.SetupWaldo();
    }

#endregion

#region ----------------------- STEP 2

    private void RunTask() {
        XRManager.Instance.EnableXRRayInteraction(true);

        WaldoChecker.CheckForWaldo(true);
        Experiment.Instance.WaitOnProceed();
    }

    public void WaldoFound(GameObject waldo) {
        waldo.GetComponent<Willy>().Found();

        AddToLog("Found Waldo");
        XRManager.Instance.EnableXRRayInteraction(false);
        Experiment.Instance.ProceedWithDelay(2);
    }

#endregion

#region ----------------------- STEP 3

    private void CheckAndLogResults() {
        var duration = $"{Mathf.FloorToInt((float)((Time.time - _timeStarted) / 60))}:{Mathf.FloorToInt((float)((Time.time - _timeStarted) % 60)):00}";

        Experiment.Instance.AddToTrialResults("duration", duration);

        Experiment.Instance.ShowMessageToUser($"Task completed in {duration}");
        Experiment.Instance.WaitOnProceed();
    }

#endregion

#region ----------------------- STEP 4

    private void CleanUp() {
        foreach (var go in Stimuli) {
            DestroyImmediate(go);
        }

        Stimuli.Clear();

        Experiment.Instance.WaitOnProceed();
        Experiment.Instance.Proceed();
    }

#endregion

#region ----------------------- STATEMACHINE OVERRIDES

    public override void OnBlockStart() {
    }

    public override void OnStartTrial() {
    }

    public override void OnEndTrial() {
    }

    public override void OnBetweenSteps() {
    }

    public override void OnBlockOutro() {
    }

    public override void OnBlockEnd() {
    }

#endregion
}