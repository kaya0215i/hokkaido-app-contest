using Cysharp.Threading.Tasks;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class AnimationNode : ExecuteNode
{
    [SerializeField] private AnimationContoroller TargetChera;
    [SerializeField] StageModeManager StageModeManager;
    [SerializeField] int Index;

    private void Start()
    {
       
    }
    public override UniTask Execute(Transform target, CancellationToken ct)
    {
        Debug.Log("é¿çs");
        TargetChera.ChengeAnimation(Index);
       

        if (Index == 2)
        {
            StageModeManager.isClear = true;
            Debug.Log("ê¨å˜");
        }

        return UniTask.CompletedTask;
    }

    public override void RemoveNode(CalculationNode rmNode)
    { }

    public override bool AttachNode(object node)
    {
        return true;
    }

}
