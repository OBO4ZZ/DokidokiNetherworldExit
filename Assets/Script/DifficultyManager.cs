using System;
using UnityEngine;

[CreateAssetMenu(fileName = "DifficultyManager", menuName = "Scriptable Objects/DifficultyManager")]
public class DifficultyManager : ScriptableObject
{
    [SerializeField] private Difficulty stage1;
    [SerializeField] private Difficulty stage2;
    [SerializeField] private Difficulty stage3;
    [SerializeField] private Difficulty stage4;
    [SerializeField] private Difficulty stage5;
    [SerializeField] private Difficulty stage6;
    [SerializeField] private Difficulty stage7;

    [Serializable]
    public enum Difficulty
    {
        Easy, Normal, Hard
    }

    public Difficulty Stage1
    {
        get { return stage1; }
        set { stage1 = value; }
    }
    public Difficulty Stage2
    {
        get { return stage2; }
        set { stage2 = value; }
    }
    public Difficulty Stage3
    {
        get { return stage3; }
        set { stage3 = value; }
    }
    public Difficulty Stage4
    {
        get { return stage4; }
        set { stage4 = value; }
    }
    public Difficulty Stage5
    {
        get { return stage5; }
        set { stage5 = value; }
    }
    public Difficulty Stage6
    {
        get { return stage6; }
        set { stage6 = value; }
    }
    public Difficulty Stage7
    {
        get { return stage7; }
        set { stage7 = value; }
    }

}
