using UnityEngine;

[CreateAssetMenu(fileName = "ScriptData", menuName = "Scriptable Objects/ScriptData")]
public class ScriptData : ScriptableObject
{
    public Chapter[] Chapters;

    public string PlayerName;
    
    public Chapter GetChapter(string name)
    {
        foreach(Chapter item in Chapters)
        {
            if(item.ChapterName == name)
            {
                return item;
            }
        }

        return null;
    }
}
