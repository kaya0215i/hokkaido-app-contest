using Cysharp.Threading.Tasks;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class AnimationContoroller : MonoBehaviour
{
    Animator animator;
    int animeIndex;
    int currentIndex;
    [SerializeField]StageModeManager stageModeManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animeIndex = -1;
        currentIndex = -1;
    }

    public void Reset()
    {
        Debug.Log("リセットします");
        animeIndex = -1;
        currentIndex = -1;
    }
    // Update is called once per frame
    void Update()
    {
        if (animeIndex != currentIndex)
        {
            Debug.Log($"anime:{animeIndex},cure{currentIndex}");
            if (currentIndex == animeIndex - 1)
            {
                Debug.Log("へんこう");
                //animator.SetFloat("", animeIndex);
                if (animeIndex == 2)
                {
                    stageModeManager.isClear = true;
                }

            }
            else
            {
                //TODO  :失敗時のアニメーション再生
               // animator.SetBool("",true);

                stageModeManager.isClear = false;
    
                Debug.Log("失敗");
              
            }
            currentIndex = animeIndex;
        }
    }

    public async void ChengeAnimation(int Index)
    {
        animeIndex = Index;
        //await Task.Delay(1000);

        //if (currentIndex == animeIndex - 1)
        //{
        //    Debug.Log("へんこう");
        //    //animator.SetFloat("", animeIndex);

        //    stageModeManager.isClear = true;

        //}
        //else
        //{
        //    //TODO  :失敗時のアニメーション再生
        //    // animator.SetBool("",true);

        //    stageModeManager.isClear = false;

        //    Debug.Log("失敗");

        //}

        //currentIndex = animeIndex;
    }
}
