using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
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

    protected virtual void Awake() { }

    protected virtual void Start() {
        if (nodeType == NodeType.None) {
            Debug.LogError($"NodeTypeが設定されていません。{this.gameObject}");
        }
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
}
