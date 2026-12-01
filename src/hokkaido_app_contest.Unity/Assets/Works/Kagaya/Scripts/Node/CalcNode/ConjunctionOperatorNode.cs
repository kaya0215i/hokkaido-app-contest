using NCalc;
using System.Linq;
using TMPro;
using UnityEngine;

/// <summary>
/// 論理演算ノード
/// </summary>
public class ConjunctionOperatorNode : TrueOrFalseNode {
    public enum ConjunctionOperatorType {
        And, // &&
        Or, // ||
        Not, // !
    }

    [SerializeField] private ConjunctionOperatorType conjunctionOperatorType;

    /// <summary>
    /// InputCalcNode_左
    /// </summary>
    [SerializeField] private TrueOrFalseNode inputOperatorNodeLeft;
    /// <summary>
    /// InputCalcNode_右
    /// </summary>
    [SerializeField] private TrueOrFalseNode inputOperatorNodeRight;

    public override object Calc() {
        if (conjunctionOperatorType == ConjunctionOperatorType.Not) {
            // 左のスロットがnullだったらFalse
            if (!inputOperatorNodeLeft) {
                return false;
            }
            // 入れ子のNestedCalcメソッドを実行
            inputStringLeft = inputOperatorNodeLeft.NestedCalc();
        }
        else {
            // どちらかがnullだったらFalse
            if (!inputOperatorNodeLeft || !inputOperatorNodeRight) {
                return false;
            }

            // 入れ子のNestedCalcメソッドを実行
            inputStringLeft = inputOperatorNodeLeft.NestedCalc();
            inputStringRight = inputOperatorNodeRight.NestedCalc();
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
        if (conjunctionOperatorType == ConjunctionOperatorType.Not) {
            // 左のスロットがnullだったらFalse
            if (!inputOperatorNodeLeft) {
                return "false";
            }

            // 入れ子のNestedCalcメソッドを実行
            inputStringLeft = inputOperatorNodeLeft.NestedCalc();
        }
        else {
            // どちらかがnullだったらFalse
            if (!inputOperatorNodeLeft || !inputOperatorNodeRight) {
                return "false";
            }

            // 入れ子のNestedCalcメソッドを実行
            inputStringLeft = inputOperatorNodeLeft.NestedCalc();
            inputStringRight = inputOperatorNodeRight.NestedCalc();
        }

        // 計算式を文字列で返す
        return GetCalcString();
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
        if (inputOperatorNodeLeft) {
            inputOperatorNodeLeft.HorizontalLayout.nodeCollider.enabled = true;

            if (inputOperatorNodeLeft.TryGetComponent<ConjunctionOperatorNode>(out var childComponent)) {

                // 子も
                childComponent.EnableSlotCollider();
            }
        }
        if (inputOperatorNodeRight) {
            inputOperatorNodeRight.HorizontalLayout.nodeCollider.enabled = true;

            if (inputOperatorNodeRight.TryGetComponent<ConjunctionOperatorNode>(out var childComponent)) {

                // 子も
                childComponent.EnableSlotCollider();
            }
        }
    }

    /// <summary>
    /// 左右のスロットコライダーを無効化
    /// </summary>
    public void DisableSlotCollider() {
        if (inputOperatorNodeLeft) {
            inputOperatorNodeLeft.HorizontalLayout.nodeCollider.enabled = false;

            if (inputOperatorNodeLeft.TryGetComponent<ConjunctionOperatorNode>(out var childComponent)) {

                // 子も
                childComponent.DisableSlotCollider();
            }
        }
        if (inputOperatorNodeRight) {
            inputOperatorNodeRight.HorizontalLayout.nodeCollider.enabled = false;

            if (inputOperatorNodeRight.TryGetComponent<ConjunctionOperatorNode>(out var childComponent)) {

                // 子も
                childComponent.DisableSlotCollider();
            }
        }
    }

    public override bool AttachNode(object node) {
        if (!(TrueOrFalseNode)node) {
            return false;
        }

        switch (TriggerInputSlot) {
            case InputSlot.None:
                Debug.LogError("InputSlotがNone");
                break;

            case InputSlot.Left:
                inputOperatorNodeLeft = (TrueOrFalseNode)node;

                // レイアウト変更リストに追加
                HorizontalLayout.AddSlot(inputOperatorNodeLeft.HorizontalLayout, InputSlot.Left);
                break;

            case InputSlot.Right:
                inputOperatorNodeRight = (TrueOrFalseNode)node;

                // レイアウト変更リストに追加
                HorizontalLayout.AddSlot(inputOperatorNodeRight.HorizontalLayout, InputSlot.Right);
                break;
        }

        return true;
    }

    public override void RemoveNode(CalculationNode rmNode) {
        if (inputOperatorNodeLeft == rmNode) {
            inputOperatorNodeLeft = null;
        }
        else if (inputOperatorNodeRight == rmNode) {
            inputOperatorNodeRight = null;
        }
    }

    protected override string GetCalcString() {
        string calcString = "";
        switch (conjunctionOperatorType) {
            case ConjunctionOperatorType.And:
                calcString = $"{inputStringLeft} && {inputStringRight}";
                break;
            case ConjunctionOperatorType.Or:
                calcString = $"{inputStringLeft} || {inputStringRight}";
                break;
            case ConjunctionOperatorType.Not:
                calcString = $"!({inputStringLeft})";
                break;
        }
        return calcString;
    }
}
