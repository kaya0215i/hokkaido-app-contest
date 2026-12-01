using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class IfNode : ConnectableParentNode {
    public TrueOrFalseNode calcNode;

    public override bool AttachNode(object node) {
        throw new System.NotImplementedException();
    }

    public override async UniTask Execute(Transform target, CancellationToken ct) {
        // calcNodeのインスタンスがある。かつCalcメソッドの返り値がTrueなら
        if (calcNode && (bool)calcNode.Calc()) {
            foreach (var childNode in childNodeList) {
                // キャンセルされてるなら例外
                ct.ThrowIfCancellationRequested();

                // nullチェック
                if (!childNode) continue;

                // 実行
                await childNode.Execute(target, ct);
            }
        }

        return;
    }

    public override void RemoveNode(CalculationNode rmNode) {
        throw new System.NotImplementedException();
    }
}
