using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Stage2_Doll : MonoBehaviour
{
    [Header("Object Setting")]
    [SerializeField] private Image dollImage;

    [Header("Probability Setting")]
    [SerializeField, Range(0, 1)] private float isUnknownProbability;
    [SerializeField, Range(0, 1)] private float isBoomProbability;

    [Header("Boom Setting")]
    [SerializeField] private float boomExplosionDelay;

    [Header("Sprite Setting")]
    [SerializeField] private Sprite leftSprite;
    [SerializeField] private Sprite rightSprite;
    [SerializeField] private Sprite downLeftSprite;
    [SerializeField] private Sprite downRightSprite;
    [SerializeField] private Sprite unknownSprite;

    [HideInInspector] public Stage2_Manager Manager;
    [HideInInspector] public Stage2_AudioManager AudioManager;

    private DollType type;
    private bool isShow;

    private Coroutine explosionCoroutine;

    private readonly float deleteRate = 0.3f;
    
    public DollType Type
    {
        get { return type; }
    }

    public bool IsShow
    {
        set
        { 
            isShow = value;
            ApplyDollType(dollImage, type, isShow);
        }
    }

    private void Awake()
    {
        RandomDollType(ref type, isUnknownProbability, isBoomProbability);
        ApplyDollType(dollImage, type, isShow);
    }

    private void RandomDollType(ref DollType _type, float _isUnknownProbability, float _isBoomProbability)
    {
        float isUnknownRandom = Random.Range(0.0f, 1.0f);
        if (isUnknownRandom < _isUnknownProbability)
        {
            IsShow = false;
            float isBoomRandom = Random.Range(0.0f, 1.0f);
            if (isBoomRandom < _isBoomProbability)
            {
                int directionRandom = Random.Range(0, 2);

                switch (directionRandom)
                {
                    case 0:
                        _type = DollType.DownLeft;
                        break;
                    case 1:
                        _type = DollType.DownRight;
                        break;
                }
            }
            else
            {
                int directionRandom = Random.Range(0, 2);
                switch (directionRandom)
                {
                    case 0:
                        _type = DollType.Left;
                        break;
                    case 1:
                        _type = DollType.Right;
                        break;
                }
            }
        }
        else
        {
            IsShow = true;
            int directionRandom = Random.Range(0, 2);
            switch (directionRandom)
            {
                case 0:
                    _type = DollType.Left;
                    break;
                case 1:
                    _type = DollType.Right;
                    break;
            }
        }
    }

    private void ApplyDollType(Image target, DollType targetType, bool targetIsShow)
    {
        if(targetIsShow)
        {
            switch(targetType)
            {
                case DollType.Left:
                    target.sprite = leftSprite;
                    break;
                case DollType.Right:
                    target.sprite = rightSprite;
                    break;
                case DollType.DownLeft:
                    target.sprite = downLeftSprite;
                    explosionCoroutine = StartCoroutine(Explosion());
                    break;
                case DollType.DownRight:
                    target.sprite = downRightSprite;
                    explosionCoroutine = StartCoroutine(Explosion());
                    break;
            }
        }
        else
        {
            target.sprite = unknownSprite;
        }
    }

    public void Clear(bool isSucces)
    {
        if(isSucces)
        {
            switch (type)
            {
                case DollType.Left:
                    gameObject.transform.DOMoveX(gameObject.transform.position.x - 1600, deleteRate);
                    StartCoroutine(Destroy());
                    break;
                case DollType.Right:
                    gameObject.transform.DOMoveX(gameObject.transform.position.x + 1600, deleteRate);
                    StartCoroutine(Destroy());
                    break;
                default:
                    gameObject.transform.DOMoveY(gameObject.transform.position.y - 600, deleteRate);
                    StartCoroutine(Destroy());
                    StopCoroutine(explosionCoroutine);
                    break;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator Destroy()
    {
        yield return new WaitForSeconds(deleteRate);
        Destroy(gameObject);
    }

    private IEnumerator Explosion()
    {
        AudioManager.PlaySiren();

        yield return new WaitForSeconds(boomExplosionDelay);

        AudioManager.PlayBomb();
        Manager.DefeatGame();
    }

    public enum DollType
    {
        Left, Right, DownLeft, DownRight
    }
}
