using Cysharp.Threading.Tasks;
using System;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using static CalculationNode;

public class DelayNode : ExecuteNode {
    public float delayTime = 0;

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
        delayTime = 0;

        // レイアウト変更リストに追加
        HorizontalLayout.AddSlot(inputCalcNodeLeft.HorizontalLayout, InputSlot.Left);

        return true;
    }

    public override async UniTask Execute(Transform target, CancellationToken ct) {
        await UniTask.Delay(TimeSpan.FromSeconds(delayTime), cancellationToken: ct);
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
                    delayTime = 0;
                    return;
                }

                delayTime = resultFloat;

                break;

            case InputSlot.Right:
                if (!isSuccess) {
                    delayTime = 0;
                    return;
                }

                delayTime = resultFloat;

                break;
        }
    }
}
