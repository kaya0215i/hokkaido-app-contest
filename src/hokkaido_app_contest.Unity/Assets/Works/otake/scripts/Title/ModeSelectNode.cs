using Cysharp.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Threading;
using UnityEngine;
using UnityEngine.Windows;

public class ModeSelectNode : ExecuteNode
{

    public override UniTask Execute(Transform target, CancellationToken ct)
    {
        string tag = target.gameObject.tag;
        if(tag == "normal")
        {
            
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
