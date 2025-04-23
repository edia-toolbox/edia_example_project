using Edia;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// This shoots a ray from this gameobject, validates tag, checks if it's waldo
/// </summary>
public class WaldoChecker : MonoBehaviour {
    public enum AttachToHands {
        LEFTHAND,
        RIGHTHAND
    }

    public AttachToHands attachToHand = AttachToHands.RIGHTHAND;
    
    [Space(20)]
    public UnityEvent<GameObject> OnWaldoFound;

    // Privates
    private bool _isActive = false;

#region ----------------------------------------- Set up

    private void Awake() {
        switch (attachToHand) {
            case AttachToHands.LEFTHAND:
                this.transform.SetParent(XRManager.Instance.XRLeft.Controller);
                break;
            case AttachToHands.RIGHTHAND:
                this.transform.SetParent(XRManager.Instance.XRRight.Controller);
                break;
            default:
                this.transform.SetParent(XRManager.Instance.XRRight.Controller);
                break;
        }

        this.transform.localPosition = Vector3.zero;
        this.transform.localRotation = Quaternion.identity;
    }

#endregion

#region ----------------------------------------- Checking for Waldo

    [ContextMenu("Check for Waldo")] // This is a debug helper method to call from inspector
    public void StartChecking() {
        CheckForWaldo(true);
    }

    public void CheckForWaldo(bool activate = true) {
        _isActive = activate;
    }

    private void Update() {
        if (!_isActive)
            return;

        Debug.DrawRay(transform.position, transform.forward * 100, Color.red);
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit)) {
            if (hit.collider.CompareTag("Waldo")) {
                Debug.Log("Found Waldo");
                CheckForWaldo(false);
                OnWaldoFound?.Invoke(hit.collider.gameObject);
            }
        }
    }

#endregion
}