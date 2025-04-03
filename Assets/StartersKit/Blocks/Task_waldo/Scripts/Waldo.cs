using System.Collections.Generic;
using UnityEngine;
using Edia;
using UXF;

public class Waldo : XBlock {


	void Awake() {

		trialSteps.Add(GenerateGrid);
		trialSteps.Add(RunTask);
		trialSteps.Add(CheckAndLogResults);
		trialSteps.Add(CleanUp);
	}

	void GenerateGrid() {

		Experiment.Instance.WaitOnProceed();
		Experiment.Instance.Proceed();
	}

	void RunTask() {
		XRManager.Instance.EnableXRRayInteraction(true);

		// Wait on user to finish
		Experiment.Instance.WaitOnProceed();
	}

	public void TaskDoneBtnPressed() {
		this.Add2Console("TaskDoneBtnPressed");
		Experiment.Instance.Proceed();
	}

	void CheckAndLogResults () {
		XRManager.Instance.EnableXRRayInteraction(false);

		// Check sheets and log to UXF

		// Session.instance.CurrentTrial.result["correctlyTicked"] = correctlyTicked;
		// Session.instance.CurrentTrial.result["incorrectlyTicked"] = incorrectlyTicked;

		Experiment.Instance.WaitOnProceed();
		Experiment.Instance.Proceed();
	}

	private void CleanUp() {

		Experiment.Instance.WaitOnProceed();
		Experiment.Instance.Proceed();
	}

}


