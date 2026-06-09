using NUnit.Framework;
using UnityEngine;

[CreateAssetMenu(fileName = "Stage4_SortingData", menuName = "Scriptable Objects/Stage4_SortingData", order = int.MaxValue)]
public class Stage4_SortingData : ScriptableObject
{
    public int CarNum;
    public Vector3[] CarPos;
    public GameObject[] CarPrefab;

	private void Awake()
	{
		CarNum = CarPos.Length;
	}
}
