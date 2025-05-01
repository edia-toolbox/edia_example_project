using UnityEngine;
using UXF;

namespace Edia {

    public class Break : XBlock {

        [Header("Refs")]
        public GameObject ContentHolder;
        private Coroutine _fadeCoroutine;

        void Awake() {
            trialSteps.Add(BreakStep1);
            trialSteps.Add(BreakStep2);
        }

        void BreakStep1() {
            Experiment.Instance.ShowMessageToUser(Session.instance.CurrentBlock.settings.GetStringList("_info"));

            if (Session.instance.CurrentBlock.settings.GetBool("_fadetoblack")) {
                this.AddToConsoleLog("fading to black");
                XRManager.Instance.HideVR();
            }

            Experiment.Instance.WaitOnProceed();
        }

        private void BreakStep2() {
            XRManager.Instance.ShowVR();
            
            Experiment.Instance.WaitOnProceed();
            Experiment.Instance.ProceedWithDelay(2);
        }

#region ----------------------- STATEMACHINE OVERRIDES

        public override void OnBlockStart() {
        }

        public override void OnStartTrial() {
            ContentHolder.SetActive(true);
        }

        public override void OnEndTrial() {
            ContentHolder.SetActive(false);
        }

        public override void OnBetweenSteps() {
        }

        public override void OnBlockOutro() {
        }

        public override void OnBlockEnd() {
        }

#endregion
    }
}