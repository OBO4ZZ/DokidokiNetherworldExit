using Unity.VisualScripting;
using UnityEngine;

public static class Extension
{
    public static bool ToBool(this int item)
    {
        if(item == 0) return false;
        return true;
    }

    public static void Destroy(this GameObject target)
    {
        GameObject.Destroy(target);
    }
}
