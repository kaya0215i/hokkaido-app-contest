using DG.Tweening;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.Rendering.Universal;

public class CawManager : MonoBehaviour
{
    [SerializeField] GameObject Left;
    [SerializeField] GameObject Right;

    [SerializeField] GameObject LeftDown;
    [SerializeField] GameObject RightDown;

    Vector2 LeftUpPos;
    Vector2 RightUpPos;

    Vector2 LeftDownPos;
    Vector2 RightDownPos;

    bool DownLeft;
    bool DownRight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LeftDownPos = LeftDown.transform.position;
        RightDownPos = RightDown.transform.position;

        LeftUpPos = Left.transform.position;
        RightUpPos = Right.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool CheckCow()
    {
        if (DownLeft)
        {
            return true;
        }

        return false;
    }
          


    public void milk()
    {
        if(DownLeft)
        {
            Left.transform.DOMove(LeftUpPos,1);
            Right.transform.DOMove(RightDownPos,1);
            DownRight = true;
            DownLeft = false;
        }

        if(DownRight)
        {
            Left.transform.DOMove(LeftDownPos, 1);
            Right.transform.DOMove(RightUpPos, 1);
            DownRight = false;
            DownLeft = true;
        }
    }
}
