using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class CalculationNode : BaseNode {
    public enum InputSlot {
        None,
        Left,
        Right,
    }

    protected string inputStringLeft;
    protected string inputStringRight;

    // 当たった対象のノード
    private CalculationNode targetNode;


    // 自分がどの計算ノードのスロットに入っているか
    public CalculationNode myParentCalcNode;
    public ExecuteNode myParentExeNode;

    /// <summary>
    /// 計算
    /// </summary>
    public abstract object Calc();

    /// <summary>
    /// 入れ子の計算式を文字列で返す
    /// </summary>
    public abstract string NestedCalc();

    /// <summary>
    /// Nodeを削除
    /// </summary>
    public abstract void RemoveNode(CalculationNode rmNode);

    /// <summary>
    /// 計算式を文字列で取得
    /// </summary>
    protected abstract string GetCalcString();

    public override void GrabNode() {
        base.GrabNode();

        // 親から外す & 親のレイアウトリストから削除
        if (myParentCalcNode) {
            // 親のレイアウトリストから自分を削除
            myParentCalcNode.HorizontalLayout.RemoveSlot(HorizontalLayout);

            myParentCalcNode.RemoveNode(this);
            myParentCalcNode = null;
        }
        else if (myParentExeNode) {
            myParentExeNode.HorizontalLayout.RemoveSlot(HorizontalLayout);

            myParentExeNode.RemoveNode(this);
            myParentExeNode = null;
        }
    }

    public override void ConnectNode() {
        if (!triggerTargetNode) return;
        NodeType targetNodeType;
        ExecuteNode exeNode = null;

        if (triggerTargetNode.TryGetComponent<CalculationNode>(out targetNode)) {
            // つなげようとしているノードの親計算ノードが自分だったらつなげない (自分のスロットにつなげないように)
            if (targetNode.myParentCalcNode == this) return;
            targetNodeType = targetNode.nodeType;
        }
        else if (triggerTargetNode.TryGetComponent<MoveNode>(out var moveNode)) {
            exeNode = moveNode;
            targetNodeType = moveNode.nodeType;
        }
        else {
            return;
        }

        // ノードのタイプによって処理別ける
        switch (targetNodeType) {
            case NodeType.Execute:
                ConnectToExecuteNode(exeNode);
                break;

            case NodeType.ConnectableParent: // if限定
                
                break;

            case NodeType.ArithmeticOperator:
                ConnectToArithmeticOperatorNode();
                break;

            case NodeType.TrueOrFalse:

                break;

            case NodeType.ComparisonOperator:
                ConnectToComparisonOperatorNode();
                break;

            case NodeType.ConjunctionOperator:
                ConnectToConjunctionOperatorNode();
                break;
        }

        targetNode = null;
        triggerTargetNode = null;
    }

    #region つなげる処理

    /// <summary>
    /// ExeNodeにつなげる
    /// </summary>
    private void ConnectToExecuteNode(ExecuteNode exeNode) {
        if (!this.gameObject.TryGetComponent<ArithmeticOperatorNode>(out var thisNode)) return;

        bool result = exeNode.AttachNode(thisNode);
        if (!result) return;

        myParentExeNode = exeNode;
    }

    /// <summary>
    /// ConnectableParentNodeにつなげる ifノードのみ
    /// </summary>
    private void ConnectToConnectableParentNode() {
        if (!this.gameObject.TryGetComponent<IfNode>(out var thisNode)) return;
    }

    /// <summary>
    /// ArithmeticOperatorNodeにつなげる
    /// </summary>
    private void ConnectToArithmeticOperatorNode() {
        if (!this.gameObject.TryGetComponent<ArithmeticOperatorNode>(out var thisNode)) return;

        bool result = targetNode.AttachNode(thisNode);
        if (!result) return;

        myParentCalcNode = targetNode;
    }
    /// <summary>
    /// TrueOrFalseNodeにつなげる
    /// </summary>
    private void ConnectToTrueOrFalseNode() {
        
    }
    /// <summary>
    /// ComparisonOperatorNodeにつなげる
    /// </summary>
    private void ConnectToComparisonOperatorNode() {
        if (!this.gameObject.TryGetComponent<ArithmeticOperatorNode>(out var thisNode)) return;

        bool result = targetNode.AttachNode(thisNode);
        if (!result) return;

        myParentCalcNode = targetNode;
    }
    /// <summary>
    /// ConjunctionOperatorNodeにつなげる
    /// </summary>
    private void ConnectToConjunctionOperatorNode() {
        if (!this.gameObject.TryGetComponent<TrueOrFalseNode>(out var thisNode)) return;

        bool result = targetNode.AttachNode(thisNode);
        if (!result) return;

        myParentCalcNode = targetNode;
    }

    #endregion
}
