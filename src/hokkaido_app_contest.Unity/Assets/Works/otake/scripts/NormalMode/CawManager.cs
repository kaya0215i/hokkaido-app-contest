using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class CawManager : MonoBehaviour
{
    [SerializeField] GameObject Left;
    [SerializeField] GameObject Right;

    bool DownLeft;
    bool DownRight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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

    }
}
