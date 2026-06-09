using System.Collections;
using UnityEngine;

public class Stage3_Heal : MonoBehaviour
{
    [SerializeField] private float healMoveSpeed;

    private const float objectDestoryDelay = 5f;

    private void Awake()
    {
        GetComponent<Rigidbody2D>().linearVelocityX = healMoveSpeed;

        StartCoroutine(Destroy());
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Stage3_Tanker temp;

        if(collision.TryGetComponent(out temp))
        {
            temp.IncreaseHealth();
            Destroy(gameObject);
        }
    }

    private IEnumerator Destroy()
    {
        yield return new WaitForSeconds(objectDestoryDelay);
        Destroy(gameObject);
    }
}
