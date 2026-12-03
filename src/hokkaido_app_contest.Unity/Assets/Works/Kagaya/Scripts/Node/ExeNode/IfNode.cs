using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using static CalculationNode;

public class IfNode : ConnectableParentNode {
    /// <summary>
    /// InputCalcNode_左
    /// </summary>
    [SerializeField] private TrueOrFalseNode inputCalcNodeLeft;

    public override bool AttachNode(object node) {
        if (node is not TrueOrFalseNode) {
            return false;
        }

        inputCalcNodeLeft = (TrueOrFalseNode)node;

        // レイアウト変更リストに追加
        HorizontalLayout.AddSlot(inputCalcNodeLeft.HorizontalLayout, InputSlot.Left);

        return true;
    }

    public override async UniTask Execute(Transform target, CancellationToken ct) {
        // calcNodeのインスタンスがある。かつCalcメソッドの返り値がTrueなら
        if (inputCalcNodeLeft && (bool)inputCalcNodeLeft.Calc()) {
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
        inputCalcNodeLeft = null;
    }
}
