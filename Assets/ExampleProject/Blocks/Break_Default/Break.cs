using UXF;

namespace Edia {

	public class Break : XBlock {
		void Awake() {
			trialSteps.Add(BreakStep1);
		}

		void BreakStep1() {
			Experiment.Instance.ShowMessageToUser (Session.instance.CurrentBlock.settings.GetStringList("_info"));

			if (Session.instance.CurrentBlock.settings.GetBool("_fadetoblack")) {
				this.AddToConsoleLog("fade to black");
				XRManager.Instance.HideVR();
			}

			Experiment.Instance.WaitOnProceed();
		}
	}
}