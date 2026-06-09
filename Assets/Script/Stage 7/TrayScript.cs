using UnityEngine;

public class TrayScript : MonoBehaviour
{
	public int trayCount = 0;
	public GameObject[] trayIndex = new GameObject[3];
	public GameObject frozenButton;
	public Vector2 trayPosition;

	[SerializeField] private GameObject GM;

	private void Awake()
	{
		GM = GameObject.Find("GM");

		trayPosition = this.transform.position;
		trayPosition -= new Vector2(1.25f, 0);
	}
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if(!frozenButton.GetComponent<FrozenScript>().onFrozen)
		{
			if (collision.gameObject.tag == "Stick")
			{
				if (trayCount != 3 && frozenButton.GetComponent<FrozenScript>().instansGlass == null)
				{
					GM.GetComponent<Stage7MasterScript>().selectTray = this.gameObject;
					collision.gameObject.GetComponent<StickManager>().onTray = true;
				}
			}
		}
	}
	private void OnTriggerExit2D(Collider2D collision)
	{
		if(GM == null) return;

		if(GM.GetComponent<Stage7MasterScript>().selectTray != null)
		{
			if (collision.gameObject.tag == "Stick" && collision.gameObject.GetComponent<StickManager>().onTray == true && this.gameObject == GM.GetComponent<Stage7MasterScript>().selectTray)
			{
				collision.gameObject.GetComponent<StickManager>().onTray = false;
			}
		}
	}
}
