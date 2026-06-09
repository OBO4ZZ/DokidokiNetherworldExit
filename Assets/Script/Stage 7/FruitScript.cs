using UnityEngine;

public class FruitScript : MonoBehaviour
{
	public GameObject fruit;

	private GameObject GM;
	[SerializeField]private int fruitNum;

	private void OnMouseUp()
	{
		if (GM.GetComponent<Stage7MasterScript>().fruitCount != 5)
		{
			GameObject A = Instantiate(fruit, new Vector3(0, -4.75f + (GM.GetComponent<Stage7MasterScript>().fruitCount + 1) * 0.75f), Quaternion.identity);
			A.transform.parent = GM.GetComponent<Stage7MasterScript>().nowStick.transform;

			GM.GetComponent<Stage7MasterScript>().nowStick.GetComponent<StickManager>().fruit[GM.GetComponent<Stage7MasterScript>().fruitCount] = A;
			GM.GetComponent<Stage7MasterScript>().nowStick.GetComponent<StickManager>().fruitNum[GM.GetComponent<Stage7MasterScript>().fruitCount] = fruitNum;

			GM.GetComponent<Stage7MasterScript>().fruitCount++;
		}
	}
	private void Awake()
	{
		GM = GameObject.Find("GM");
	}
}
