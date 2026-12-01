using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class ForLoopNode : ConnectableParentNode {
    public int loopNum = 1;

    public ArithmeticOperatorNode calcNode;

    public override bool AttachNode(object node) {
        throw new System.NotImplementedException();
    }

    public override async UniTask Execute(Transform target, CancellationToken ct) {
        if (calcNode) {
            // calcNodeにインスタンスがあればそのCalcメソッドを実行
            loopNum = (int)(float)calcNode.Calc();
        }

        for (int i = 0; i < loopNum; i++) {
            foreach (var childNode in childNodeList) {
                // キャンセルされてるなら例外
                ct.ThrowIfCancellationRequested();

                // nullチェック
                if (!childNode) continue;

                // 実行
                await childNode.Execute(target, ct);
            }
            // 次のフレームまで待機
            await UniTask.NextFrame();
        }
    }

    public override void RemoveNode(CalculationNode rmNode) {
        throw new System.NotImplementedException();
    }
}
