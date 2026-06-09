using Unity.VisualScripting;
using UnityEngine;

public class NoteManager : MonoBehaviour
{
	public KeyCode noteKey;
	
	[SerializeField]private RhythmChart Chart;
    private float noteSpeed;

	private void Awake()
	{
		noteSpeed = Chart.NoteSpeed;

	}
	void Update()
    {
		this.gameObject.transform.position += Vector3.left * noteSpeed* Time.deltaTime;
    }
}
