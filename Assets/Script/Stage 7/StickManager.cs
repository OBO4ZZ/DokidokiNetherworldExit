using UnityEngine;

public class StickManager : MonoBehaviour
{
	public GameObject[] fruit = new GameObject[5];
	public int[] fruitNum = new int[5];
	public int trayNum;
	public bool sugarCoating = false;
	public GameObject order;
	public bool onTray = false;
	public bool onTrash = false;
	public bool onOrder = false;
	public bool freeze = false;

	private GameObject GM;

	private void Awake()
	{
		GM = GameObject.Find("GM");
	}
}
