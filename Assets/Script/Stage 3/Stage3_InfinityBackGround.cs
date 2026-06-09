using System.Collections;
using UnityEngine;

public class Stage3_InfinityBackGround : MonoBehaviour
{
    [SerializeField] private float fillOverInterval;
    [SerializeField] private float fillOverDistance;
    [SerializeField] private float moveSpeed;

    private void Awake()
    {
        StartCoroutine(FillOver());
    }

    private void Update()
    {
        transform.position = new Vector3(transform.position.x - moveSpeed * Time.deltaTime, transform.position.y, transform.position.z);
    }

    private IEnumerator FillOver()
    {
        yield return new WaitForSeconds(fillOverInterval);

        Transform temp = Instantiate(gameObject).GetComponent<Transform>();
        temp.position = new Vector3(fillOverDistance, temp.position.y, temp.position.z);

        StartCoroutine(FillOver());
    }
}
