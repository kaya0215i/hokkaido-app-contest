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

    // どのスロットに当たっているか
    protected InputSlot TriggerInputSlot { get; private set; } = InputSlot.None;

    // 当たった対象のノード
    private CalculationNode targetNode;


    // 自分がどの計算ノードのスロットに入っているか
    public CalculationNode myParentCalcNode;

    // スロットのレイアウト変更用
    public HorizontalLayout HorizontalLayout { get; private set; }

    /// <summary>
    /// 計算
    /// </summary>
    public abstract object Calc();

    /// <summary>
    /// 入れ子の計算式を文字列で返す
    /// </summary>
    public abstract string NestedCalc();

    /// <summary>
    /// Nodeを割り当てる
    /// </summary>
    public abstract bool AttachNode(object node);

    /// <summary>
    /// Nodeを削除
    /// </summary>
    public abstract void RemoveNode(CalculationNode rmNode);

    /// <summary>
    /// 計算式を文字列で取得
    /// </summary>
    protected abstract string GetCalcString();

    protected override void Start() {
        base.Start();

        HorizontalLayout = this.GetComponentInChildren<HorizontalLayout>();

        this.GetComponentsInChildren<ColliderChecker2D>().First(_ => _.gameObject.name == "LeftInputSlot")
            .onTriggerStay2D.AddListener((source, other) => OnSlotTriggerEnter(source, other, InputSlot.Left));
        this.GetComponentsInChildren<ColliderChecker2D>().First(_ => _.gameObject.name == "RightInputSlot")
            .onTriggerStay2D.AddListener((source, other) => OnSlotTriggerEnter(source, other, InputSlot.Right));

        this.GetComponentsInChildren<ColliderChecker2D>().First(_ => _.gameObject.name == "LeftInputSlot")
            .onTriggerExit2D.AddListener((source, other) => OnSlotTriggerExit(source, other, InputSlot.Left));
        this.GetComponentsInChildren<ColliderChecker2D>().First(_ => _.gameObject.name == "RightInputSlot")
            .onTriggerExit2D.AddListener((source, other) => OnSlotTriggerExit(source, other, InputSlot.Right));
    }

    public override void GrabNode() {
        base.GrabNode();

        // 親から外す & 親のレイアウトリストから削除
        if (myParentCalcNode) {
            // 親のレイアウトリストから自分を削除
            myParentCalcNode.HorizontalLayout.RemoveSlot(HorizontalLayout);

            myParentCalcNode.RemoveNode(this);
            myParentCalcNode = null;
        }
    }

    /// <summary>
    /// スロットに触れたときのコールバック
    /// </summary>
    public void OnSlotTriggerEnter(GameObject source, Collider2D other, InputSlot inputSlot) {
        // 当てられた側なら
        if (IsGrabbed) return;
        if (TriggerInputSlot != InputSlot.None) return;

        if (inputSlot == InputSlot.Left) {
            TriggerInputSlot = InputSlot.Left;
        }
        else if (inputSlot == InputSlot.Right) {
            TriggerInputSlot = InputSlot.Right;
        }
    }
    /// <summary>
    /// スロットから出たときのコールバック
    /// </summary>
    public void OnSlotTriggerExit(GameObject source, Collider2D other, InputSlot inputSlot) {
        // 当てられた側なら
        if (IsGrabbed) return;
        if (TriggerInputSlot == InputSlot.None) return;

        if (inputSlot == InputSlot.Left) {
            TriggerInputSlot = InputSlot.None;
        }
        else if (inputSlot == InputSlot.Right) {
            TriggerInputSlot = InputSlot.None;
        }
    }

    public override void ConnectNode() {
        if (!triggerTargetNode) return;
        targetNode = triggerTargetNode.GetComponent<CalculationNode>();

        // つなげようとしているノードの親計算ノードが自分だったらつなげない (自分のスロットにつなげないように)
        if (targetNode.myParentCalcNode == this) return;

        NodeType targetNodeType = targetNode.nodeType;

        // ノードのタイプによって処理別ける
        switch (targetNodeType) {
            case NodeType.ConnectableParent: // if限定
                
                break;

            case NodeType.ArithmeticOperator:
                ConnectToArithmeticOperatorNode();
                break;

            case NodeType.TrueOrFalse:

                break;

            case NodeType.ComparisonOperator:

                break;

            case NodeType.ConjunctionOperator:

                break;
        }

        targetNode = null;
        triggerTargetNode = null;
    }

    #region つなげる処理

    /// <summary>
    /// ConnectableParentNodeにつなげる ifノードのみ
    /// </summary>
    private void ConnectToConnectableParentNode() {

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

    }
    /// <summary>
    /// ConjunctionOperatorNodeにつなげる
    /// </summary>
    private void ConnectToConjunctionOperatorNode() {

    }

    #endregion
}
