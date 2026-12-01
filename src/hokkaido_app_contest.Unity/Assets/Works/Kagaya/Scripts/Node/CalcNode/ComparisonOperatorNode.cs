using NCalc;
using System;
using System.Linq;
using TMPro;
using UnityEngine;

/// <summary>
/// 比較演算ノード
/// </summary>
public class ComparisonOperatorNode : TrueOrFalseNode {
    public enum ComparisonOperatorType {
        Equal, // ==
        NotEqual, // !=
        GreaterThan, // >
        GreaterThanOrEqual, // >=
        LessThan, // <
        LessThanOrEqual, // <=
    }

    [SerializeField] private ComparisonOperatorType comparisonOperatorType;

    /// <summary>
    /// 入力値_左
    /// </summary>
    [SerializeField] private float inputLeft;
    /// <summary>
    /// 入力値_右
    /// </summary>
    [SerializeField] private float inputRight;

    /// <summary>
    /// InputCalcNode_左
    /// </summary>
    [SerializeField] private ArithmeticOperatorNode inputCalcNodeLeft;
    /// <summary>
    /// InputCalcNode_右
    /// </summary>
    [SerializeField] private ArithmeticOperatorNode inputCalcNodeRight;

    protected override void Start() {
        base.Start();

        // InputField入力時のイベント設定
        var inputFields = this.transform.GetComponentsInChildren<TMP_InputField>();
        inputFields.FirstOrDefault(_ => _.gameObject.name == "LeftInputSlot").onValueChanged.AddListener((text) => OnValueChangedInputSlot(text, InputSlot.Left));
        inputFields.FirstOrDefault(_ => _.gameObject.name == "RightInputSlot").onValueChanged.AddListener((text) => OnValueChangedInputSlot(text, InputSlot.Right));
    }

    public override object Calc() {
        inputStringLeft = inputLeft.ToString();
        inputStringRight = inputRight.ToString();

        // inputCalcNodeLeft にインスタンスがあればそのNestedCalcメソッドを実行
        if (inputCalcNodeLeft) {
            inputStringLeft = inputCalcNodeLeft.NestedCalc();
        }

        // inputCalcNodeRight にインスタンスがあればそのNestedCalcメソッドを実行
        if (inputCalcNodeRight) {
            inputStringRight = inputCalcNodeRight.NestedCalc();
        }

        // 文字列内の式を計算
        string calcString = GetCalcString();
        var expr = new Expression(calcString);
        bool result = (bool)expr.Evaluate();

        string logTxt = $"{calcString}\n" +
            $"{result}";

        Debug.Log(logTxt);

        return result;
    }

    public override string NestedCalc() {
        inputStringLeft = inputLeft.ToString();
        inputStringRight = inputRight.ToString();

        // inputCalcNodeLeft にインスタンスがあればそのNestedCalcメソッドを実行
        if (inputCalcNodeLeft) {
            inputStringLeft = inputCalcNodeLeft.NestedCalc();
        }

        // inputCalcNodeRight にインスタンスがあればそのNestedCalcメソッドを実行
        if (inputCalcNodeRight) {
            inputStringRight = inputCalcNodeRight.NestedCalc();
        }

        // 計算式を文字列で返す
        return GetCalcString();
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
                    inputLeft = 0;
                    return;
                }

                inputLeft = resultFloat;

                break;

            case InputSlot.Right:
                if (!isSuccess) {
                    inputRight = 0;
                    return;
                }

                inputRight = resultFloat;

                break;
        }
    }

    public override void GrabNode() {
        base.GrabNode();

        DisableSlotCollider();
    }

    public override void ReleseNode() {
        base.ReleseNode();

        EnableSlotCollider();
    }

    /// <summary>
    /// 左右のスロットコライダーを有効化
    /// </summary>
    public void EnableSlotCollider() {
        if (inputCalcNodeLeft) {
            inputCalcNodeLeft.HorizontalLayout.nodeCollider.enabled = true;

            // 子も
            inputCalcNodeLeft.EnableSlotCollider();
        }
        if (inputCalcNodeRight) {
            inputCalcNodeRight.HorizontalLayout.nodeCollider.enabled = true;

            // 子も
            inputCalcNodeRight.EnableSlotCollider();
        }
    }

    /// <summary>
    /// 左右のスロットコライダーを無効化
    /// </summary>
    public void DisableSlotCollider() {
        if (inputCalcNodeLeft) {
            inputCalcNodeLeft.HorizontalLayout.nodeCollider.enabled = false;

            // 子も
            inputCalcNodeLeft.DisableSlotCollider();
        }
        if (inputCalcNodeRight) {
            inputCalcNodeRight.HorizontalLayout.nodeCollider.enabled = false;

            // 子も
            inputCalcNodeRight.DisableSlotCollider();
        }
    }

    public override bool AttachNode(object node) {
        if (!(ArithmeticOperatorNode)node) {
            return false;
        }

        switch (TriggerInputSlot) {
            case InputSlot.None:
                Debug.LogError("InputSlotがNone");
                break;

            case InputSlot.Left:
                inputCalcNodeLeft = (ArithmeticOperatorNode)node;
                inputLeft = 0;

                // レイアウト変更リストに追加
                HorizontalLayout.AddSlot(inputCalcNodeLeft.HorizontalLayout, InputSlot.Left);


                break;

            case InputSlot.Right:
                inputCalcNodeRight = (ArithmeticOperatorNode)node;
                inputRight = 0;

                // レイアウト変更リストに追加
                HorizontalLayout.AddSlot(inputCalcNodeRight.HorizontalLayout, InputSlot.Right);

                break;
        }

        return true;
    }

    public override void RemoveNode(CalculationNode rmNode) {
        if (inputCalcNodeLeft == rmNode) {
            inputCalcNodeLeft = null;
        }
        else if (inputCalcNodeRight == rmNode) {
            inputCalcNodeRight = null;
        }
    }

    protected override string GetCalcString() {
        string calcString = "";
        switch (comparisonOperatorType) {
            case ComparisonOperatorType.Equal:
                calcString = $"{inputStringLeft} == {inputStringRight}";
                break;
            case ComparisonOperatorType.NotEqual:
                calcString = $"{inputStringLeft} != {inputStringRight}";
                break;
            case ComparisonOperatorType.GreaterThan:
                calcString = $"{inputStringLeft} > {inputStringRight}";
                break;
            case ComparisonOperatorType.GreaterThanOrEqual:
                calcString = $"{inputStringLeft} >= {inputStringRight}";
                break;
            case ComparisonOperatorType.LessThan:
                calcString = $"{inputStringLeft} < {inputStringRight}";
                break;
            case ComparisonOperatorType.LessThanOrEqual:
                calcString = $"{inputStringLeft} <= {inputStringRight}";
                break;
        }
        return calcString;
    }
}
