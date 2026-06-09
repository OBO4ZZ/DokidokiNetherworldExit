using UnityEngine;

public class FruitPrefabScript : MonoBehaviour
{
    [SerializeField]private Sprite[] fSprite = new Sprite[2];
    int count = 0;

    public void FruitUpdata()
    {
        if(count != 2)this.GetComponent<SpriteRenderer>().sprite = fSprite[count++];
    }
}
