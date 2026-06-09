using System;
using UnityEngine;

[Serializable]
public class Chapter
{
    public string ChapterName;

    public Sprite EasyCharacter;
    public Sprite NormalCharacter;
    public Sprite HardCharacter;

    public bool IsHideAppearAnimation;

    public Dialog[] Dialogs;
}
