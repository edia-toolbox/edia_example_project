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

    // Locals
    private List<GameObject> Stimuli = new();
    private Willy            _waldoObject;
    private bool             _foundWaldo = false;
    private Coroutine        _timerCoroutine;
    private double           _timeStarted;
    private double           _elapsedTime;
    private int              incorrectGazeCounter = 0;
    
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

            newStimuli.GetComponent<Willy>().WillySelected += OnWillySelected;
            newStimuli.GetComponent<Willy>().GazeHitCallback += OnWillyGazeHover;
            
            Stimuli.Add(newStimuli);
        }
    }

    private void OnWillyGazeHover(GameObject obj) {
        if (!obj.GetComponent<Willy>().isWaldo) {
            Debug.Log($"{obj.name} Not waldo. Count: {incorrectGazeCounter}");
            incorrectGazeCounter++;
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
    }

#endregion

#region ----------------------- STEP 2

    private void RunTask() {
        // Activate all stimuli so they react on the XR interaction ray
        ActivateStimuli(true);
        // Enable XR interacrtion ray
        XRManager.Instance.EnableRayInteraction(true);
        // Start the timer Coroutine
        _timerCoroutine = StartCoroutine(TimerCoroutine());
        // Put experiment in wait on proceed call mode
        Experiment.Instance.WaitOnProceed();
    }

    private void ActivateStimuli(bool onOff) {
        foreach (var go in Stimuli) {
            go.GetComponent<Willy>().EnableXRInteractable(onOff);
        }
    }

    private IEnumerator TimerCoroutine() {
        int maxTime = Session.instance.CurrentBlock.settings.GetInt("time_limit");
        _timeStarted = Time.time; // Initialize the timer start time
        Experiment.Instance.ShowTimerInController(maxTime); // show timer on controller

        while ((Time.time - _timeStarted) < maxTime) {
            yield return null;
        }

        StopChecking();
        WaldoNotFound();
    }

    private void OnWillySelected(bool isWaldo) {
        if (_timerCoroutine != null) StopCoroutine(_timerCoroutine); // Stop the timer Coroutine
        _timerCoroutine = null;
    
        StopChecking();
        UnsubscribeAllEvents();

        if (isWaldo) {
            WaldoFound();
        } else {
            WaldoNotFound();
        }
    }

    private void StopChecking() {
        ActivateStimuli(false);
        _elapsedTime = Time.time - _timeStarted;
        Experiment.Instance.StopTimerInController();
        XRManager.Instance.EnableRayInteraction(false);
    }

    private void WaldoNotFound() {
        _foundWaldo               =  false;
        Experiment.Instance.ShowMessageToUser("Bummer, Waldo was not found!");
        Experiment.Instance.WaitOnProceed();
    }

    public void WaldoFound() {
        if (_timerCoroutine != null) StopCoroutine(_timerCoroutine); // Stop the timer Coroutine
        _timerCoroutine           =  null;
        _foundWaldo               =  true;
        AddToConsoleLog("Found Waldo");

        Experiment.Instance.ProceedWithDelay(2);
    }

    private void UnsubscribeAllEvents() {
        foreach (var go in Stimuli) {
            Willy willy = go.GetComponent<Willy>();
            if (willy != null) {
                willy.WillySelected -= OnWillySelected;
                willy.GazeHitCallback -= OnWillyGazeHover;
            }
        }
    }
    
#endregion

#region ----------------------- STEP 3

    private void CheckAndLogResults() {
        TimeSpan timeSpan = TimeSpan.FromSeconds(_elapsedTime);
        var elapsedTimeString = $"{(int)timeSpan.TotalMinutes:00}:{timeSpan.Seconds:00}";
        
        Experiment.Instance.AddToTrialResults("duration", elapsedTimeString);
        Experiment.Instance.AddToTrialResults("found_waldo", _foundWaldo.ToString());
        Experiment.Instance.AddToTrialResults("incorrect_gaze", incorrectGazeCounter.ToString());
        
        Experiment.Instance.ShowMessageToUser($"Task completed in {elapsedTimeString}");
        Experiment.Instance.WaitOnProceed();
    }

#endregion

#region ----------------------- STEP 4

    private void CleanUp() {
        UnsubscribeAllEvents();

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
        incorrectGazeCounter = 0;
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