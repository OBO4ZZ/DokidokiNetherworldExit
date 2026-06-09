using UnityEngine;

[CreateAssetMenu(fileName = "RhythmChart", menuName = "Scriptable Objects/RhythmChart")]
public class RhythmChart : ScriptableObject
{
    public noteData[] Chart;
    public float NoteSpeed;
}
