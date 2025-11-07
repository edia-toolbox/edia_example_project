using System;
using System.Collections.Generic;
using System.Linq;
using Edia;
using Edia.Eye;
using Edia.XR;
using UnityEngine;
using Random = UnityEngine.Random;

public class Willy : MonoBehaviour {

    [HideInInspector] public bool isWaldo = false;

    [Header("Indicators")]
    public GameObject Indicator;
    public GameObject Good;
    public GameObject Falsch;

    [Header("Materials")]
    public Material[] hatMaterials;

    public Material[] shirtMaterials;
    public Material[] pantsMaterials;
    public Material[] shoesMaterials;
    public Material[] hairMaterials;
    public Material[] glassesMaterials;

    [Header("Meshrenderers")]
    public List<MeshRenderer> hat = new();

    public List<MeshRenderer> shirt   = new();
    public List<MeshRenderer> pants   = new();
    public List<MeshRenderer> shoes   = new();
    public List<MeshRenderer> hair    = new();
    public List<MeshRenderer> glasses = new();

    [Header("Part variants")]
    public List<Transform> Hats;

    public List<Transform> Hairstyles;
    public List<Transform> GlassVariants;

    [Header("Pivots")]
    public Transform TorsoPivot;

    public Transform HeadPivot;
    public Transform LeftArmPivot;
    public Transform RightArmPivot;
    public Transform LeftLegPivot;
    public Transform RightLegPivot;

    [Header("Waldo")]
    public GameObject WaldoHair;

    public Material   WaldoHairMaterial;
    public GameObject WaldoHat;
    public Material   WaldoHatMaterial;
    public Material   WaldoShirtMaterial;
    public Material   WaldoPantsMaterial;
    public Material   WaldoShoesMaterial;
    public GameObject WaldoGlasses;
    public Material   WaldoGlassesMaterial;

    public Action<bool> WillySelected;
    
    // --
    public EyeGazeHitRegistration GazeHitRegistration;
    public Action<GameObject> GazeHitCallback;

#region ----------------------------------------- Set up Willy

    public void Awake() {
        ApplyRandomRotation(HeadPivot, Vector3.up, -15f, 15f);
        ApplyRandomRotation(TorsoPivot, Vector3.up, -15f, 15f);
        ApplyRandomRotation(LeftArmPivot, Vector3.right, -15f, 15f);
        ApplyRandomRotation(RightArmPivot, Vector3.left, -15f, 15f);
        ApplyRandomRotation(LeftLegPivot, Vector3.right, -15f, 15f);
        ApplyRandomRotation(RightLegPivot, Vector3.left, -15f, 15f);

        ApplyRandomMaterial(hat, hatMaterials);
        ApplyRandomMaterial(shirt, shirtMaterials);
        ApplyRandomMaterial(pants, pantsMaterials);
        ApplyRandomMaterial(shoes, shoesMaterials);
        ApplyRandomMaterial(hair, hairMaterials);

        ApplyRandomVariant(Hats);
        ApplyRandomVariant(Hairstyles);
        ApplyRandomVariant(GlassVariants);

        if (isWaldo) {
            SetupWaldo();
        }
    }

    private void ApplyRandomVariant(List<Transform> options) {
        foreach (var option in options) {
            option.gameObject.SetActive(false);
        }

        Transform randomOption = options[Random.Range(0, options.Count)];
        randomOption.gameObject.SetActive(true);
    }

    private void ApplyRandomRotation(Transform pivot, Vector3 axis, float min, float max) {
        float randomAngle = Random.Range(min, max);
        pivot.Rotate(axis, randomAngle);
    }

    private void ApplyRandomMaterial(List<MeshRenderer> parts, Material[] materials) {
        Material randomMat = materials[Random.Range(0, materials.Length)];
        ApplyMaterialToMeshes(parts, randomMat);
    }

    private static void ApplyMaterialToMeshes(List<MeshRenderer> parts, Material randomMat) {
        foreach (var meshRenderer in parts) {
            meshRenderer.material = randomMat;
        }
    }

#endregion

#region ----------------------------------------- Set up Waldo

    [ContextMenu("Setup Waldo")]
    public void SetupWaldo() {
        isWaldo        = true;
        gameObject.tag = "Waldo";

        foreach (var hat in Hats) {
            hat.gameObject.SetActive(false);
        }

        foreach (var go in Hairstyles) {
            go.gameObject.SetActive(false);
        }

        foreach (var goggle in GlassVariants) {
            goggle.gameObject.SetActive(false);
        }

        WaldoHair.SetActive(true);
        ApplyMaterialToMeshes(WaldoHair.GetComponentsInChildren<MeshRenderer>().ToList(), WaldoHairMaterial);

        WaldoHat.SetActive(true);
        ApplyMaterialToMeshes(WaldoHat.GetComponentsInChildren<MeshRenderer>().ToList(), WaldoHatMaterial);

        ApplyMaterialToMeshes(shirt, WaldoShirtMaterial);
        ApplyMaterialToMeshes(pants, WaldoPantsMaterial);
        ApplyMaterialToMeshes(shoes, WaldoShoesMaterial);

        WaldoGlasses.SetActive(true);
        ApplyMaterialToMeshes(glasses, WaldoGlassesMaterial);
    }

#endregion

#region ----------------------------------------- XR Interaction

    public void EnableXRInteractable(bool onOff) {
        GetComponent<XRPointAndClickInteractable>().IsEnabled = onOff;
        GetComponent<CapsuleCollider>().enabled = onOff;
    }

    public void OnGazeHoverEnter() {
        GazeHitCallback?.Invoke(this.gameObject);
    }
    
    public void OnHoverEnter() {
        Indicator.SetActive(true);
    }

    public void OnHoverExit() {
        Indicator.SetActive(false);
    }

    public void OnSelected() {
        Indicator.SetActive(false);
        XRManager.Instance.EnableRayInteraction(false);
        
        WillySelected?.Invoke(isWaldo);
        
        if (isWaldo) {
            Good.SetActive(true);
        }else
            Falsch.SetActive(true);
    }

#endregion
}