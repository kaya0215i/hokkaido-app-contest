using Cysharp.Threading.Tasks;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using static CalculationNode;

public class MoveNode : ExecuteNode {
    public Vector3 moveValue;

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
        if (!(ArithmeticOperatorNode)node) {
            return false;
        }

        inputCalcNodeLeft = (ArithmeticOperatorNode)node;
        moveValue = Vector3.zero;

        // レイアウト変更リストに追加
        HorizontalLayout.AddSlot(inputCalcNodeLeft.HorizontalLayout, InputSlot.Left);

        return true;
    }

    public override UniTask Execute(Transform target, CancellationToken ct) {
        if (inputCalcNodeLeft) {
            moveValue = new Vector3((float)inputCalcNodeLeft.Calc(), 0, 0);
        }
        target.Translate(moveValue);
        return UniTask.CompletedTask;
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
                    moveValue = Vector3.zero;
                    return;
                }

                moveValue = new Vector3(resultFloat, 0, 0);

                break;

            case InputSlot.Right:
                if (!isSuccess) {
                    moveValue = Vector3.zero;
                    return;
                }

                moveValue = new Vector3(resultFloat, 0, 0);

                break;
        }
    }
}
