using Cysharp.Threading.Tasks;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using static CalculationNode;

public class ForLoopNode : ConnectableParentNode {
    public int loopNum = 1;

    /// <summary>
    /// InputCalcNode_左
    /// </summary>
    [SerializeField] private ArithmeticOperatorNode inputCalcNodeLeft;

    protected override void Start() {
        base.Start();

        // InputField入力時のイベント設定
        var inputFields = this.transform.GetComponentsInChildren<TMP_InputField>();
        inputFields.FirstOrDefault(_ => _.gameObject.name == "LeftInputSlot").onValueChanged.AddListener((text) => OnValueChangedInputSlot(text, InputSlot.Left));
    }

    public override bool AttachNode(object node) {
        if (node is not ArithmeticOperatorNode) {
            return false;
        }

        inputCalcNodeLeft = (ArithmeticOperatorNode)node;
        loopNum = 0;

        // レイアウト変更リストに追加
        HorizontalLayout.AddSlot(inputCalcNodeLeft.HorizontalLayout, InputSlot.Left);

        return true;
    }

    public override async UniTask Execute(Transform target, CancellationToken ct) {
        if (inputCalcNodeLeft) {
            // calcNodeにインスタンスがあればそのCalcメソッドを実行
            loopNum = (int)(float)inputCalcNodeLeft.Calc();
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
        inputCalcNodeLeft = null;
    }

    /// <summary>
    /// 入力スロット入力完了時
    /// </summary>
    public void OnValueChangedInputSlot(string text, InputSlot inputSlot) {
        // float変換
        bool isSuccess = float.TryParse(text, out float resultFloat);

        switch (inputSlot) {
            case InputSlot.Left:
                if (!isSuccess) {
                    loopNum = 0;
                    return;
                }

                loopNum = (int)resultFloat;

                break;

            case InputSlot.Right:
                if (!isSuccess) {
                    loopNum = 0;
                    return;
                }

                loopNum = (int)resultFloat;

                break;
        }
    }
}
