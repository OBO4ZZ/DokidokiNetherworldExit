using System;
using System.Collections;
using UnityEngine;

using Random = UnityEngine.Random;

public class Stage6_Enemy : MonoBehaviour
{
    [Header("Level Sprites")]
    [SerializeField] private Sprite level1Sprite;
    [SerializeField] private Sprite level2Sprite;
    [SerializeField] private Sprite level3Sprite;
    [SerializeField] private Sprite level4Sprite;

    [Header("Enemy Stat")]
    [SerializeField] private float speed;
    [SerializeField] private float mutationChangeDelay;
    [SerializeField, Range(0, 1)] private float mutationChangeProbability;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rigidBody;
    private LevelType level;

    private bool isEntered = false;

    public LevelType Level
    {
        get { return level; }
    }

    public enum LevelType
    {
        One, Two, Three, Four
    }

    public void Initialize(Transform target)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rigidBody = GetComponent<Rigidbody2D>();

        BindLevel();
        
        Vector3 toPos = target.transform.position - transform.position;
        toPos.Normalize();
        toPos *= speed;

        rigidBody.linearVelocity = toPos;
    }

    private void BindLevel()
    {
        int random = Random.Range(0, 3);
        switch (random)
        {
            case 0:
                spriteRenderer.sprite = level2Sprite;
                level = LevelType.Two;
                break;
            case 1:
                spriteRenderer.sprite = level3Sprite;
                level = LevelType.Three;
                break;
            case 2:
                spriteRenderer.sprite = level4Sprite;
                level = LevelType.Four;
                if (Random.Range(0f, 1f) < mutationChangeProbability)
                    StartCoroutine(Mutation());
                break;
        }
    }

    private IEnumerator Mutation()
    {
        yield return new WaitForSeconds(mutationChangeDelay);
        spriteRenderer.sprite = level1Sprite;
        level = LevelType.One;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<Stage6_Enemy>() == null)
        {
            if (!isEntered) isEntered = true;
            else Destroy(gameObject);
        }
    }
}
