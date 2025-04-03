using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class WaldoManager : MonoBehaviour {

    [Header("References")]
    public GameObject StimuliPrefab;
    public List<GameObject> LevelPlatforms = new();
    public WaldoChecker WaldoChecker;
    [Header("Settings")]
    public int amount_of_distractors = 9;
    
    // Privates
    private List<GameObject> Stimuli = new();
    private Willy _waldo;

    private void Start() {
        GenerateStimuli();
    }

    [ContextMenu("Generate Stimuli")]
    private void GenerateStimuli() {
        int platformCounter = 0;
        
        for (int i = 0; i < amount_of_distractors; i++) {
            
            var randomPosition = GetRandomPosition(LevelPlatforms[platformCounter]);
            var newStimuli     = Instantiate(StimuliPrefab, LevelPlatforms[platformCounter].transform);

            newStimuli.transform.localPosition = new Vector3(randomPosition.x, 0, randomPosition.y);
            
            Vector3 directionToOrigin = Vector3.zero - newStimuli.transform.position;
            newStimuli.transform.rotation = Quaternion.LookRotation(new Vector3(directionToOrigin.x, 0, directionToOrigin.z));
            
            platformCounter++;
            platformCounter %= LevelPlatforms.Count;
            
            Stimuli.Add(newStimuli);
        }

        SetRandomWaldo();

        WaldoChecker.CheckForWaldo(true);
    }

    private void SetRandomWaldo() {
        int randomIdx = Random.Range(0, Stimuli.Count);
        _waldo = Stimuli[randomIdx].GetComponent<Willy>();
        _waldo.gameObject.name = "Waldo";
        _waldo.SetupWaldo();
    }

    private Vector2 GetRandomPosition(GameObject platform) {
        float randomX = Random.Range(-4.5f, 4.5f);
        float randomZ = Random.Range(-4.5f, 4.5f);
        return new Vector2(randomX, randomZ);
    }

    private void CleanUp() {
        foreach (GameObject go in Stimuli) {
            DestroyImmediate(go);
        }

        Stimuli.Clear();
    }
}