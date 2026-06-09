using UnityEngine;

public class Xmove : MonoBehaviour
{
	private GameObject GM;
	private float distance;
	private float speed;
	private float length;
	private Vector2 mousePos;
	private Rigidbody2D body;

	private void Awake()
	{
		GM = GameObject.Find("GM");
		length = this.transform.localScale.x;
		body = GetComponent<Rigidbody2D>();
	}

	private void OnMouseDown()
	{
		if (GM.GetComponent<Stage4Manager>().GameEnd == false)GM.GetComponent<Stage4Manager>().CarSfx.Play();
	}
	private void OnMouseDrag()
	{
		body.constraints = RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
		mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
		distance = Mathf.Abs(this.transform.position.x - mousePos.x);
		//this.transform.position += new Vector3((mousePos.x - this.transform.position.x) * Speed, 0);
		if(distance <= 0.05)
		{
			speed = 0;
		}
		else speed = distance * GM.GetComponent<Stage4Manager>().Speed;
		if (this.transform.position.x > mousePos.x)
		{
			body.linearVelocity = Vector2.left * speed;
		}
		else if(this.transform.position.x < mousePos.x)
		{
			body.linearVelocity = Vector2.right * speed;
		}
	}
	private void OnMouseUp()
	{
		body.constraints = RigidbodyConstraints2D.FreezeAll;
		body.linearVelocity = Vector2.zero;
		speed = 0;
		Sorting();
	}
	private void Sorting()
	{
		if (length % 2 == 0)
		{
			this.transform.position = new Vector3(Mathf.Round(this.transform.position.x), this.transform.position.y);
		}
		else
		{
			this.transform.position = new Vector3(Mathf.Floor(this.transform.position.x) + 0.5f, this.transform.position.y);
		}
	}

}
