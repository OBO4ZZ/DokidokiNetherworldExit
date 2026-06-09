using UnityEngine;

public class TrashScript : MonoBehaviour
{
	private GameObject GM;
	private void Awake()
	{
		GM = GameObject.Find("GM");
	}
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.gameObject.tag == "Stick")
		{
			collision.gameObject.GetComponent<StickManager>().onTrash = true;
		}
	}
	private void OnTriggerExit2D(Collider2D collision)
	{
		if (collision.gameObject.tag == "Stick")
		{
			collision.gameObject.GetComponent<StickManager>().onTrash = false;
		}
	}

}
