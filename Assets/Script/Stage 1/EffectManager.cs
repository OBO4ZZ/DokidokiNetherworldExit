using UnityEngine;
using UnityEngine.UI;

public class EffectManager : MonoBehaviour
{
	[SerializeField] Sprite[] scoreSprite;
	[SerializeField] Image scoreImage;
	[SerializeField] Animator judgementAni;
	string hit = "Hit";

	public void JudgeementEffect(int i)
	{
		scoreImage.sprite = scoreSprite[i];
		judgementAni.SetTrigger(hit);
	}
}
