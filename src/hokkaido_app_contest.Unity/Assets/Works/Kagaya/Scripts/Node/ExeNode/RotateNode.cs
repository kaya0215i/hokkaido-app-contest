using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class RotateNode : ExecuteNode {
    public Vector3 rotateValue;

    public override bool AttachNode(object node) {
        throw new System.NotImplementedException();
    }

    public override UniTask Execute(Transform target, CancellationToken ct) {
        target.Rotate(rotateValue);
        return UniTask.CompletedTask;
    }

    public override void RemoveNode(CalculationNode rmNode) {
        throw new System.NotImplementedException();
    }
}
