using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class GuestScript : MonoBehaviour
{
	public int[,] orderIndex;
	public GameObject order;
	public GameObject[] sample;
	[SerializeField] private int[] guestOutTime = new int[3];
	[SerializeField] private GameObject[] fruit = new GameObject[4];
	[SerializeField] private GameObject[] speech = new GameObject[3];
	[SerializeField] private GameObject stick;
	[SerializeField] private GameObject sugar;
	[SerializeField] private Sprite[] guestSprite = new Sprite[2];
	private GameObject GM;
	private float timer;
	private void Awake()
	{
		GM = GameObject.Find("GM");
		timer = Time.time;
		SpawnOrder();
		order = Instantiate(speech[orderIndex.GetLength(0) - 1], new Vector2(this.transform.position.x - 2.5f, 3f), Quaternion.identity);
		sample = new GameObject[orderIndex.GetLength(0)];
		SpawnSample(orderIndex.GetLength(0));
		order.transform.parent = this.transform;
	}
	public bool OrderJudgment(GameObject stick)
	{
		bool judgement = true;
		bool ox = true;
		for(int i = 0; i < orderIndex.GetLength(0); i++)
		{
	
			for(int j = 0; j < 5; j++)
			{
				if(stick.GetComponent<StickManager>().fruitNum[j] != orderIndex[i, j])ox = false;
			}
			if (ox)
			{
				for (int j = 0; j < 5; j++)
				{
					orderIndex[i, j] = 5;
				}
				Destroy(sample[i]);
				Destroy(stick);
				sample[i] = null;

				bool nullOx = true;
				for (int j = 0; j < orderIndex.GetLength(0); j++)
				{
					if (sample[j] != null) nullOx = false;
				}
				if (nullOx)
				{
					Destroy(this.gameObject);
					Destroy(order);
					//CoinSFX.Play();
					GM.GetComponent<GuestManagerScript>().timer = Time.time;
					GM.GetComponent<Stage7MasterScript>().coins += 3000 * orderIndex.GetLength(0);
				}
				judgement = true;
				break;
			}
			else
			{
				judgement = false;
				ox = true;
			}
		}
		return judgement;
	}
	private void SpawnOrder()
	{
		int count = Random.Range(1, 4);
		orderIndex = new int[count, 5];

		for (int i = 0; i < count; i++)
		{
			int kind = Random.Range(0, 5);
			if (kind == 0)
			{
				for (int j = 0; j < 5; j++)
				{
					int fruit = Random.Range(0, 4);
					orderIndex[i, j] = fruit;
				}
			}
			else if (kind == 1)
			{
				for (int j = 0; j < 5; j++)
				{
					orderIndex[i, j] = 0;
				}
			}
			else if (kind == 2)
			{
				for (int j = 0; j < 5; j++)
				{
					orderIndex[i, j] = 1;
				}
			}
			else if (kind == 3)
			{
				for (int j = 0; j < 5; j++)
				{
					orderIndex[i, j] = 2;
				}
			}
			else if (kind == 4)
			{
				for (int j = 0; j < 5; j++)
				{
					orderIndex[i, j] = 3;
				}
			}
		}
	}
	private void SpawnSample(int C)
	{
		for (int i = 0; i < C; i++)
		{
			sample[i] = Instantiate(stick, new Vector3(0, 100f, 0f), Quaternion.identity);
			sample[i].tag = "Untagged";
			for (int j = 0;j < 5; j++)
			{
				GameObject A = Instantiate(fruit[orderIndex[i,j]], new Vector3(0, (100f- 1.75f) + (j + 1) * 0.75f), Quaternion.identity);
				A.GetComponent<FruitPrefabScript>().FruitUpdata();
				A.GetComponent<FruitPrefabScript>().FruitUpdata();
				A.transform.parent = sample[i].transform;
				A.tag = "Untagged";
			}
			sample[i].AddComponent<Rigidbody2D>();
			sample[i].GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
		}
		if (C == 1)
		{
			sample[0].transform.position = order.transform.position;
			sample[0].transform.localScale = new Vector3(0.04255927f, 2.137842f, 1);
			sample[0].transform.parent = order.transform;
		}
		else if (C == 2)
		{
			for(int i = 0;i < 2; i++)
			{
				Vector3 pos = order.transform.position - new Vector3(0.35f, 0, 0);
				sample[i].transform.position = pos + new Vector3(i * 0.7f,0, 0);
				sample[i].transform.localScale = new Vector3(0.04255927f, 2.137842f, 1);
				sample[i].transform.parent = order.transform;
			}
		}
		else if (C == 3)
		{
			for (int i = 0; i < 3; i++)
			{
				Vector3 pos = order.transform.position - new Vector3(0.7f, 0, 0);
				sample[i].transform.position = pos + new Vector3(i * 0.7f, 0, 0);
				sample[i].transform.localScale = new Vector3(0.04255927f, 2.137842f, 1);
				sample[i].transform.parent = order.transform;
			}
		}
		order.transform.parent = this.transform;
	}
	private void Update()
	{
		if (Time.time - timer > guestOutTime[0] && Time.time - timer < guestOutTime[1])
		{
			this.gameObject.GetComponent<SpriteRenderer>().sprite = guestSprite[0];
		}
		else if (Time.time - timer > guestOutTime[1] && Time.time - timer < guestOutTime[2])
		{
			this.gameObject.GetComponent<SpriteRenderer>().sprite = guestSprite[1];
		}
		else if (Time.time - timer > guestOutTime[2])
		{
			Destroy(order);
			Destroy(this.gameObject);
			GM.GetComponent<GuestManagerScript>().timer = Time.time;
			if(GM.GetComponent<Stage7MasterScript>().coinMinus)GM.GetComponent<Stage7MasterScript>().coins -= 3000 * orderIndex.GetLength(0);
		}
	}
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.gameObject.tag == "Stick")
		{
			if (collision.gameObject.GetComponent<StickManager>().freeze)
			{
				collision.gameObject.GetComponent<StickManager>().onOrder = true;
				GM.GetComponent<Stage7MasterScript>().selectGuest = this.transform.gameObject;
			}
		}
	}
	private void OnTriggerExit2D(Collider2D collision)
	{
		if (collision.gameObject.tag == "Stick")
		{
			if (collision.gameObject.GetComponent<StickManager>().freeze)
			{
				if (GM.GetComponent<Stage7MasterScript>().selectGuest == this.gameObject) collision.gameObject.GetComponent<StickManager>().onOrder = false;

			}
		}
	}
}
