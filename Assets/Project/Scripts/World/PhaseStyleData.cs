using UnityEngine;
using System.Collections.Generic;

// The line below adds a specific button to your Right-Click menu in Unity
[CreateAssetMenu(fileName = "NewStyleData", menuName = "Game/Art Style Data")]
public class PhaseStyleData : ScriptableObject
{
    public string styleName; // Just for your reference (e.g. "Watercolor")

    [Header("The 12 Assets for this Style")]
    public List<GameObject> groundPrefabs;   // Drag your 4 ground chunks here
    public List<GameObject> ceilingPrefabs;  // Drag your 4 ceiling objects here
    public List<GameObject> platformPrefabs; // Drag your 4 platform objects here
}