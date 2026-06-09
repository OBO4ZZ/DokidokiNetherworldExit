using UnityEngine;

public class Ymove : MonoBehaviour
{
	private GameObject GM;
	private float length;
	private float distance;
	private float speed;
	private Vector2 mousePos;
	private Rigidbody2D body;

	private void Awake()
	{
		GM = GameObject.Find("GM");
		length = this.transform.localScale.y;
		body = GetComponent<Rigidbody2D>();
	}
	private void OnMouseDown()
	{
		if (GM.GetComponent<Stage4Manager>().GameEnd == false)GM.GetComponent<Stage4Manager>().CarSfx.Play();
	}
	private void OnMouseDrag()
	{
		body.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;

		mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
		distance = Mathf.Abs(this.transform.position.y - mousePos.y);
		//this.transform.position += new Vector3((mousePos.x - this.transform.position.x) * Speed, 0);
		if (distance <= 0.05)
		{
			speed = 0;
		}
		else speed = distance * GM.GetComponent<Stage4Manager>().Speed;
		if (this.transform.position.y > mousePos.y)
		{
			body.linearVelocity = Vector2.down * speed;
		}
		else if (this.transform.position.y < mousePos.y)
		{
			body.linearVelocity = Vector2.up * speed;
		}
	}
	private void OnMouseUp()
	{
		body.constraints = RigidbodyConstraints2D.FreezeAll;

		body.linearVelocity = Vector2.zero;
		if (this.gameObject.tag == "Player")
		{
			if(this.transform.position.y >= 2) GM.GetComponent<Stage4Manager>().Victory();
		}
		Sorting();
	}
	private void Sorting()
	{
		if (length % 2 == 0)
		{
			this.transform.position = new Vector3(this.transform.position.x, Mathf.Round(this.transform.position.y));
		}
		else
		{
			this.transform.position = new Vector3(this.transform.position.x, Mathf.Floor(this.transform.position.y) + 0.5f);
		}
	}
}
