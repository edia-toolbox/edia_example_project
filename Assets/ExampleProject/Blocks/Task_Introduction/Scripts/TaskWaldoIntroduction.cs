using UnityEngine;
using Edia;

public class TaskWaldoIntroduction : XBlock {

    public GameObject levelHolder;
    
    void Awake() {
        trialSteps.Add(RunTask); // STEP 1
        trialSteps.Add(CleanUp); // STEP 2
    }

#region ----------------------- STEP 1

    private void RunTask() {
        levelHolder.SetActive(true);
        
        Experiment.Instance.ShowMessageToUser("Meet Waldo!", 1f);        
        Experiment.Instance.WaitOnProceed();
        Experiment.Instance.ProceedWithDelay(8f);
    }

#endregion

#region ----------------------- STEP 2

    private void CleanUp() {
        levelHolder.SetActive(false);
        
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