using UnityEngine;

public class FrozenScript : MonoBehaviour
{
    [SerializeField] private GameObject tray;
    [SerializeField] private GameObject glass;
    [SerializeField] private AudioSource switchSfx;
    [SerializeField] private AudioSource completionSfx;
	public bool onFrozen = false;
	public GameObject instansGlass;
	private Vector3 returnPos;
	private float timer = 0f;
	public void OnMouseUp()
	{
		if (tray.GetComponent<TrayScript>().trayIndex != null)
		{
			switchSfx.Play();
			onFrozen = true;
			timer = Time.time;
			instansGlass = Instantiate(glass, tray.transform.position, Quaternion.identity);
			returnPos = this.transform.position;
			this.gameObject.transform.position = new Vector3(0, -100f, 0);
		}
	}
	private void Update()
	{
		if(instansGlass != null)
		{
			if (Time.time - timer > 5f)
			{
				completionSfx.Play();
				Destroy(instansGlass);
				for (int i = 0; i < 3; i++)
				{
					if (tray.GetComponent<TrayScript>().trayIndex[i] != null)
					{
						onFrozen = false;
						tray.GetComponent<TrayScript>().trayIndex[i].GetComponent<StickManager>().freeze = true;
						for(int j = 0; j < 5; j++)
						{
							tray.GetComponent<TrayScript>().trayIndex[i].GetComponent<StickManager>().fruit[j].GetComponent<FruitPrefabScript>().FruitUpdata();
						}
					}
					this.gameObject.transform.position = returnPos;
				}
			}
		}
	}
}
