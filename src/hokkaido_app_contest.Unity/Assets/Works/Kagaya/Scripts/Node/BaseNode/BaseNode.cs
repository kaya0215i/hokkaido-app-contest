using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using static CalculationNode;
using static Unity.VisualScripting.Member;

public abstract class BaseNode : MonoBehaviour {
    public enum NodeType {
        None,
        Execute,
        ConnectableParent,
        ArithmeticOperator,
        TrueOrFalse,
        ComparisonOperator,
        ConjunctionOperator,
    }

    public NodeType nodeType = NodeType.None;

    public bool IsGrabbed { get; private set; } = false;

    // ぶつかった相手のノード
    protected BaseNode triggerTargetNode;

    // コライダーの優先度
    public int orderInLayer = 0;

    // どのスロットに当たっているか
    protected InputSlot TriggerInputSlot { get; private set; } = InputSlot.None;

    // スロットのレイアウト変更用
    public HorizontalLayout HorizontalLayout { get; protected set; }

    /// <summary>
    /// Nodeを割り当てる
    /// </summary>
    public abstract bool AttachNode(object node);

    protected virtual void Awake() { }

    protected virtual void Start() {
        if (nodeType == NodeType.None) {
            Debug.LogError($"NodeTypeが設定されていません。{this.gameObject}");
        }

        HorizontalLayout = this.GetComponentInChildren<HorizontalLayout>();

        this.GetComponentsInChildren<ColliderChecker2D>().FirstOrDefault(_ => _.gameObject.name == "LeftInputSlot")?
            .onTriggerStay2D.AddListener((source, other) => OnSlotTriggerEnter(source, other, InputSlot.Left));
        this.GetComponentsInChildren<ColliderChecker2D>().FirstOrDefault(_ => _.gameObject.name == "RightInputSlot")?
            .onTriggerStay2D.AddListener((source, other) => OnSlotTriggerEnter(source, other, InputSlot.Right));

        this.GetComponentsInChildren<ColliderChecker2D>().FirstOrDefault(_ => _.gameObject.name == "LeftInputSlot")?
            .onTriggerExit2D.AddListener((source, other) => OnSlotTriggerExit(source, other, InputSlot.Left));
        this.GetComponentsInChildren<ColliderChecker2D>().FirstOrDefault(_ => _.gameObject.name == "RightInputSlot")?
            .onTriggerExit2D.AddListener((source, other) => OnSlotTriggerExit(source, other, InputSlot.Right));
    }

    /// <summary>
    /// このノードをつかむ
    /// </summary>
    public virtual void GrabNode() {
        IsGrabbed = true;
    }

    /// <summary>
    /// ノードを離す
    /// </summary>
    public virtual void ReleseNode() {
        IsGrabbed = false;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        // ノードに当たったら
        // つかまれていたら
        if (!other.transform.CompareTag("Node") || !IsGrabbed) return;

        // 自分の子ノードだったら当たり判定無視 (ExeNode限定)
        if (this.TryGetComponent<ExecuteNode>(out var sourceExeNode) &&
            other.gameObject.TryGetComponent<ExecuteNode>(out var otherExeNode)) {
            // 自分の子ノードを取得
            List<ExecuteNode> childNodeList = new List<ExecuteNode>();
            sourceExeNode.SetConnectNodeList(ref childNodeList);
            // 子だったら判定無視
            if (childNodeList.Contains(otherExeNode)) {
                Debug.Log("二重入れ子");
                return;
            }

            // 自分の子につなげようとしたら無視
            if(otherExeNode.myParentNode == sourceExeNode) {
                Debug.Log("自分の子");
                return;
            }
        }

        Debug.Log("衝突");

        // 当たった相手のオブジェクトを保持
        triggerTargetNode = other.GetComponent<BaseNode>();
    }

    private void OnTriggerExit2D(Collider2D other) {
        // ノードに当たったら
        // つかまれていたら
        if (!triggerTargetNode) return;
        if (!other.transform.CompareTag("Node") || !IsGrabbed || other.transform.gameObject != triggerTargetNode.gameObject) return;
        triggerTargetNode = null;
    }

    /// <summary>
    /// ノード同士をつなげる
    /// </summary>
    public abstract void ConnectNode();

    protected virtual void OnDestroy() {
        this.transform.DOKill();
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
}
