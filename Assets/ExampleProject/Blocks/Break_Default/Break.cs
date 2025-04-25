using System.Collections;
using UnityEngine;
using UXF;

namespace Edia {

    public class Break : XBlock {

        [Header("Refs")]
        public GameObject ContentHolder;
        public MeshRenderer MatteSphereRenderer;
        private Coroutine _fadeCoroutine;

        void Awake() {
            trialSteps.Add(BreakStep1);
            trialSteps.Add(BreakStep2);
        }

        void BreakStep1() {
            Experiment.Instance.ShowMessageToUser(Session.instance.CurrentBlock.settings.GetStringList("_info"));

            if (Session.instance.CurrentBlock.settings.GetBool("_fadetoblack")) {
                this.AddToConsoleLog("fading to black");
                _fadeCoroutine = StartCoroutine(FadeToAlpha(1f));
            }

            Experiment.Instance.WaitOnProceed();
        }

        private void BreakStep2() {
            _fadeCoroutine = StartCoroutine(FadeToAlpha(0f));
            Experiment.Instance.WaitOnProceed();
            Experiment.Instance.ProceedWithDelay(2);
        }

        private IEnumerator FadeToAlpha(float endValue)
        {
            float elapsedTime = 0;
            Color startColor  = MatteSphereRenderer.material.color;
            Color targetColor = new Color(startColor.r, startColor.g, startColor.b,  endValue);
        
            while (elapsedTime < 2f)
            {
                elapsedTime += Time.deltaTime;
                float normalizedTime = elapsedTime / 2f;
                MatteSphereRenderer.material.color = Color.Lerp(startColor, targetColor, normalizedTime);
                yield return null;
            }
        
            MatteSphereRenderer.material.color = targetColor;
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