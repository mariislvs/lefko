using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Phase Profile", menuName = "Game/Phase Profile")]
public class PhaseProfile : ScriptableObject
{
    [Header("Visuals")]
    public Sprite backgroundImage;
    public GameObject floorPrefab; 

    [Header("Settings")]
    public string phaseName;
    public PhaseProfile nextPhase;
    public bool isCanon;

    [Header("Assets")]
    public int phaseLength = 20;
    public List<PhaseStyleData> availableStyles; 

    [Header("Generation Settings")]
    [Range(0f, 1f)] public float density = 0.3f; // 0.3 matches your old hardcoded logic
}
