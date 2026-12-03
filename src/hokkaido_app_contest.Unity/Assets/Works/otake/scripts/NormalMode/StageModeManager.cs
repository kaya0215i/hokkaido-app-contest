using UnityEngine;

public class StageModeManager : MonoBehaviour
{
    [SerializeField] GameObject ClearObject;
    [SerializeField] NodeManager nodeManager;
    public bool isClear; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ClearObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (isClear && !nodeManager.GetisStarted())
        {
            ClearObject.SetActive(true);
        }
    }
}
