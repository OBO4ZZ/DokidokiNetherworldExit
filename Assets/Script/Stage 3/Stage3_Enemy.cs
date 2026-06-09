using System;
using System.Collections;
using UnityEngine;

public class Stage3_Enemy : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private Direction direction;
    [SerializeField] private float aliveDuration;

    private Rigidbody2D rigidBody;

    [Serializable]
    public enum Direction { Left, Right }

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        
        switch (direction)
        {
            case Direction.Left:
                rigidBody.linearVelocityX = -speed;
                break;
            case Direction.Right:
                rigidBody.linearVelocityX = speed;
                break;
            default:
                Debug.LogError("Direction enum has been changed");
                break;
        }

        StartCoroutine(DestroyWithDelay());
    }

    private IEnumerator DestroyWithDelay()
    {
        yield return new WaitForSeconds(aliveDuration);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Stage3_Heal temp;
        if (!collision.TryGetComponent(out temp))
        {
            StopCoroutine(DestroyWithDelay());

            Stage3_Player tempPlayer;
            if(collision.TryGetComponent(out tempPlayer)) tempPlayer.ReduceHealth();

            Stage3_Tanker tempTanker;
            if(collision.TryGetComponent(out tempTanker)) tempTanker.ReduceHealth();

            Destroy(gameObject);
        }
    }
}
