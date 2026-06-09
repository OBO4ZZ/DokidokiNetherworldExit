using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class GuestManagerScript : MonoBehaviour
{
	public GameObject[] guestArr = new GameObject[3];
	public float timer = 0;

	[SerializeField] private AudioSource BellSfx;
	[SerializeField]private GameObject[] guestPrefab;
	[SerializeField]private Vector2[] guestArrPosition = new Vector2[3];
	[SerializeField]private int spwanTime;
	private void SpawnGuestPrefab(int i, Vector2 pos)
	{
		timer = Time.time;
		guestArr[i] = Instantiate(guestPrefab[Random.Range(0, 3)], pos, Quaternion.identity);
	}
	private void Start()
	{
		BellSfx.Play();
		SpawnGuestPrefab(1, guestArrPosition[1]);
	}
	private void Update()
	{
		if (Time.time - timer > spwanTime)
		{
			for (int i = 0; i < 3; i++)
			{
				if (guestArr[i] == null)
				{
					BellSfx.Play();
					SpawnGuestPrefab(i, guestArrPosition[i]);
					break;
				}
			}
		}
	}
}