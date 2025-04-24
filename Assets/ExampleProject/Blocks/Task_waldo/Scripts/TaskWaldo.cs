using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Edia;
using UXF;
using Random = UnityEngine.Random;

public class TaskWaldo : XBlock {
    [Header("References")]
    public GameObject StimuliPrefab;
    public GameObject ContentHolder;

    [Space(10)]
    public List<GameObject> LevelPlatforms = new();

    // Privates
    private List<GameObject> Stimuli = new();
    private Willy            _waldoObject;
    private double           _timeStarted;
    private Coroutine        _timerCoroutine;
    private bool             _foundWaldo = false;
    private TimeSpan         elapsedTime;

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

        _foundWaldo = false;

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
        var randomZ = Random.Range(-2f, 2f);
        return new Vector2(randomX, randomZ);
    }

    private void SetRandomWaldo() {
        var randomIdx = Random.Range(0, Stimuli.Count);
        _waldoObject                 = Stimuli[randomIdx].GetComponent<Willy>();
        _waldoObject.gameObject.name = "Waldo";
        _waldoObject.SetupWaldo();
        _waldoObject.OnWaldoFound += WaldoFound; // listen to succesfull selected
    }

#endregion

#region ----------------------- STEP 2

    private void RunTask() {
        XRManager.Instance.EnableRayInteraction(true);
        _timerCoroutine = StartCoroutine(TimerCoroutine()); // Start the timer Coroutine
        Experiment.Instance.WaitOnProceed();
    }

    private IEnumerator TimerCoroutine() {
        int maxTime = Session.instance.CurrentBlock.settings.GetInt("time_limit");
        _timeStarted = Time.time; // Initialize the timer start time

        while ((Time.time - _timeStarted) < maxTime) {
            // Debug.Log((Time.time - _timeStarted));
            yield return new WaitForSeconds(1);
        }

        StopChecking();
        WaldoNotFound();
    }

    private void WaldoNotFound() {
        _foundWaldo               =  false;
        _waldoObject.OnWaldoFound -= WaldoFound;
        Experiment.Instance.ShowMessageToUser("Time is up!");
        Experiment.Instance.WaitOnProceed();
    }

    private void StopChecking() {
        elapsedTime = TimeSpan.FromSeconds(Time.time - _timeStarted);
        XRManager.Instance.EnableRayInteraction(false);
    }

    public void WaldoFound() {
        if (_timerCoroutine != null) StopCoroutine(_timerCoroutine); // Stop the timer Coroutine
        _timerCoroutine           =  null;
        _waldoObject.OnWaldoFound -= WaldoFound;
        _foundWaldo               =  true;
        AddToConsoleLog("Found Waldo");

        Experiment.Instance.ProceedWithDelay(2);
    }

#endregion

#region ----------------------- STEP 3

    private void CheckAndLogResults() {
        var elapsedTimeString = elapsedTime.ToString(@"mm\:ss");
        Debug.Log($"Time:  {elapsedTimeString}");

        Experiment.Instance.AddToTrialResults("duration", elapsedTime.ToString(@"mm\:ss"));
        Experiment.Instance.AddToTrialResults("found_waldo", _foundWaldo.ToString());

        Experiment.Instance.ShowMessageToUser($"Task completed in {elapsedTimeString}");
        Experiment.Instance.WaitOnProceed();
    }

#endregion

#region ----------------------- STEP 4

    private void CleanUp() {
        _waldoObject.OnWaldoFound -= WaldoFound;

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
        _timerCoroutine = null;
    }

    public override void OnEndTrial() {
    }

    public override void OnBetweenSteps() {
    }

    public override void OnBlockOutro() {
    }

    public override void OnBlockEnd() {
        if (_waldoObject != null)
            _waldoObject.OnWaldoFound -= WaldoFound;
    }

#endregion
}