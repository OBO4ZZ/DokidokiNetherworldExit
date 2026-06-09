using UnityEngine;
using UnityEngine.InputSystem;

public class SugarCoating : MonoBehaviour
{
	[SerializeField] private GameObject brush;
	//[SerializeField] private GameObject sugarCoating;

	private GameObject GM;

	bool OnMouse = false;

	private void OnMouseDown()
	{
		brush.SetActive(true);
		OnMouse = true;
	}
	private void OnMouseUp()
	{
		brush.SetActive(false);
		OnMouse = false;
		
		Vector3 mousePos = Input.mousePosition;
		mousePos.z = 0;

		Collider2D[] collider = Physics2D.OverlapPointAll(Camera.main.ScreenToWorldPoint(mousePos));
		
		if (collider != null)
		{
			foreach (Collider2D col in collider)
			{
				if (col.gameObject == GM.GetComponent<Stage7MasterScript>().nowStick)
				{
					if (GM.GetComponent<Stage7MasterScript>().fruitCount == 5 && GM.GetComponent<Stage7MasterScript>().coating == false)
					{
						GM.GetComponent<Stage7MasterScript>().coating = true;

						//GameObject A = Instantiate(sugarCoating, new Vector3(0, -2.5f, 0), Quaternion.identity);
						//A.transform.parent = GM.GetComponent<Stage7MasterScript>().nowStick.transform;

						for(int i = 0; i < 5; i++)
						{
							GM.GetComponent<Stage7MasterScript>().nowStick.GetComponent<StickManager>().fruit[i].GetComponent<FruitPrefabScript>().FruitUpdata();
						}
						GM.GetComponent<Stage7MasterScript>().nowStick.GetComponent<StickManager>().sugarCoating = true;
					}
					break;
				}
				else if(col.gameObject.transform.parent != null)
				{
					if (col.gameObject.transform.parent.gameObject == GM.GetComponent<Stage7MasterScript>().nowStick)
					{
						if (GM.GetComponent<Stage7MasterScript>().fruitCount == 5 && GM.GetComponent<Stage7MasterScript>().coating == false)
						{
							GM.GetComponent<Stage7MasterScript>().coating = true;

							//GameObject A = Instantiate(sugarCoating, new Vector3(0, -2.5f, 0), Quaternion.identity);
							//A.transform.parent = GM.GetComponent<Stage7MasterScript>().nowStick.transform;

							for (int i = 0; i < 5; i++)
							{
								GM.GetComponent<Stage7MasterScript>().nowStick.GetComponent<StickManager>().fruit[i].GetComponent<FruitPrefabScript>().FruitUpdata();
							}
							GM.GetComponent<Stage7MasterScript>().nowStick.GetComponent<StickManager>().sugarCoating = true;
						}
						break;
					}
				}
			}
		}
	}
	private void Update()
	{
		if (OnMouse)
		{
			Vector3 mousePos = Input.mousePosition;
			mousePos.z = Camera.main.nearClipPlane;
			brush.transform.position = Camera.main.ScreenToWorldPoint(mousePos);
		}
	}
	private void Awake()
	{
		GM = GameObject.Find("GM");
	}
}
