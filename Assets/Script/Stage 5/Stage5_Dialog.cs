using System;
using UnityEngine;

[Serializable]
public class Stage5_Dialog
{
    public DialogType Type;

    public string Line;

    [Serializable]
    public enum DialogType
    { Player, Opponent }
}
