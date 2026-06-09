using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Stage7MasterScript : MonoBehaviour
{
	public bool coinMinus;
	public int coins = 0;
    public int fruitCount = 0;
	public GameObject nowStick;
	public GameObject selectStick;
	public GameObject selectTray;
	public GameObject selectGuest;

	public bool coating = false;
    public bool onMouse = false;

	[SerializeField] private int clearCoin;
	[SerializeField] private int[] clearCondition = new int[3];
	[SerializeField] private float timeLimit;
	[SerializeField] private GameObject stick;
	[SerializeField] private TextMeshProUGUI coinsText;
	[SerializeField] private Slider timerSlider;
	[SerializeField] private DifficultyManager difficultyManager;
	[SerializeField] private SceneFlowManager sceneFlowManager;

	private float timer;
	private bool gameEnd = false;

	private Vector3 beforePos;
	void Awake()
    {
		SetCoin();
		NewStick();
		timer = Time.time;
		timerSlider.maxValue = timeLimit;
		timerSlider.value = timeLimit;
	}
    public void NewStick()
    {
		nowStick = Instantiate(stick);
        fruitCount = 0;
        coating = false;
	}
	private void Update()
	{
		timerSlider.value = timeLimit - (Time.time - timer);
		if (!gameEnd&&timerSlider.value <= 0)
		{
			gameEnd = true;
			Defeat();
		}
		coinsText.text = coins.ToString();
		if (!gameEnd && coins > clearCoin)
		{
			gameEnd = true;
			Victory();
			return;
		}
		if (onMouse)
		{
			Vector3 mousePos = Input.mousePosition;
			mousePos.z = Camera.main.nearClipPlane;
			
			selectStick.transform.position = Camera.main.ScreenToWorldPoint(mousePos);
		}
		SelectStick();
	}
	private void SelectStick()
	{
		if (Input.GetMouseButtonDown(0))
		{
			Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			RaycastHit2D hit;
			hit = Physics2D.Raycast(mousePos, Vector2.zero);

			if (hit.collider != null)
			{
				print(hit.collider.tag);
				if (hit.transform.gameObject.tag == "Tanghulu")
				{
					selectStick = hit.transform.parent.gameObject;
					if (!onMouse) beforePos = selectStick.transform.position;
					if (selectStick.GetComponent<StickManager>().onTray == false || selectStick.GetComponent<StickManager>().freeze) onMouse = true;
				}
				else if (hit.transform.gameObject.tag == "Stick")
				{
					selectStick = hit.transform.gameObject;
					if (!onMouse) beforePos = selectStick.transform.position;
					if (selectStick.GetComponent<StickManager>().onTray == false||selectStick.GetComponent<StickManager>().freeze) onMouse = true;
				}
				else
				{
					selectStick = null;
				}
			}
		}
		else if (Input.GetMouseButtonUp(0))
		{
			if(selectStick != null && onMouse)
			{
				if (selectStick.GetComponent<StickManager>().GetComponent<StickManager>().onOrder == true && selectStick.GetComponent<StickManager>().freeze)
				{
					if(selectGuest.GetComponent<GuestScript>().OrderJudgment(selectStick) == false)selectStick.transform.position = beforePos;
				}
				else if (selectStick.GetComponent<StickManager>().onTray && selectStick.GetComponent<StickManager>().sugarCoating == true && !selectTray.GetComponent<TrayScript>().frozenButton.GetComponent<FrozenScript>().onFrozen&&!selectStick.GetComponent<StickManager>().freeze)
				{
					bool nullIndex = false;
					for(int i = 0; i < 3; i++)
					{
						if(selectTray.GetComponent<TrayScript>().trayIndex[i] == null)
						{
							nullIndex = true;
							selectTray.GetComponent<TrayScript>().trayIndex[i] = selectStick;
							selectStick.transform.position = selectTray.GetComponent<TrayScript>().trayPosition;
							selectStick.transform.position += new Vector3(i * 1.25f, 0);
							break;
						}
					}
					if(nullIndex)NewStick();
					else selectStick.transform.position = new Vector3(0, -3f, 0);
				}
				else if (selectStick.GetComponent<StickManager>().GetComponent<StickManager>().onTrash == true)
				{
					Destroy(selectStick);
					if(selectStick == nowStick)NewStick();
				}
				else if (selectStick.GetComponent<StickManager>().freeze)
				{
					selectStick.transform.position = beforePos;
				}
				else
				{
					selectStick.transform.position = new Vector3(0, -3f, 0);
				}
			}
			selectStick = null;
			onMouse = false;
		}
	}
	private void SetCoin()
	{
		
		switch (difficultyManager.Stage7)
		{
			
			case DifficultyManager.Difficulty.Easy:
				clearCoin = clearCondition[0];
				break;
			case DifficultyManager.Difficulty.Normal:
				clearCoin = clearCondition[1];
				break;
			case DifficultyManager.Difficulty.Hard:
				clearCoin = clearCondition[2];
				break;
			default:
				clearCoin = clearCondition[1];
				break;
		}
	}
	private void Victory()
	{
		sceneFlowManager.OnVictory();
    }
	private void Defeat()
	{
        sceneFlowManager.OnDefeat();
    }
}
