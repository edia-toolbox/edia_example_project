using System;
using Edia;
using UnityEngine;

public class WaldoChecker : MonoBehaviour {
    
    // This shoots a ray from this gameobject, validates tag, checks if it's waldo

    public enum AttachToHands {
        LEFTHAND,
        RIGHTHAND
    }
    
    public AttachToHands attachToHand = AttachToHands.RIGHTHAND;
    
    private bool isActive = false;

    private void Awake() {
        switch (attachToHand) {
            case AttachToHands.LEFTHAND:
                this.transform.SetParent(XRManager.Instance.XRLeft.transform);
                break;
            case AttachToHands.RIGHTHAND:
                this.transform.SetParent(XRManager.Instance.XRRight.transform);
                break;
            default:
                this.transform.SetParent(XRManager.Instance.XRRight.transform);
                break;
        }
    }

    [ContextMenu("Check for Waldo")]
    public void StartChecking() {
        CheckForWaldo(true);
    }
    
    public void CheckForWaldo(bool activate = true) {
        isActive = activate;
    }
    
    private void Update() {
        if (!isActive)
            return;
        
        Debug.DrawRay(transform.position, transform.forward * 100, Color.red);
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit)) {
            Debug.Log($"Hitting {hit.collider.name}");
            if (hit.collider.CompareTag("Waldo")) {
                Debug.Log("Found Waldo");
            } 
        }
    }
}