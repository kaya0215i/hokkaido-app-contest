using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class ConnectableParentNode : ExecuteNode {
    // 子につなげるノードのオフセット座標
    public Vector2 childNodeOffsetPos;
    public Vector2 connectableChildNodeOffsetPos;

    private Vector2 baseConnectNodeOffsetPos;
    private Vector2 baseConnectableNodeOffsetPos;

    /// <summary>
    /// 子ノードリスト
    /// </summary>
    [SerializeField] protected List<ExecuteNode> childNodeList = new List<ExecuteNode>();

    // 下につなげられるか
    public bool isNotConnectableUnder = false;

    protected override void Start() {
        base.Start();

        baseConnectNodeOffsetPos = connectNodeOffsetPos;
        baseConnectableNodeOffsetPos = connectableNodeOffsetPos;

        ConnectNodeOffsetPosUpdate();
    }

    private void LateUpdate() {
        // オフセット座標を更新
        ConnectNodeOffsetPosUpdate();
    }

    /// <summary>
    /// つながっている一番下のノード取得
    /// </summary>
    public ExecuteNode GetLastNode() {
        return childNodeList.LastOrDefault();
    }

    /// <summary>
    /// Nodeセット
    /// </summary>
    public void AddChildNodeList(ExecuteNode setExeNode) {
        List<ExecuteNode> exeNodeList = new List<ExecuteNode>();
        // 追加するノードの下についているノードを全取得
        setExeNode.SetConnectNodeList(ref exeNodeList);

        // リストに格納して親ノードを設定
        foreach (var exeNode in exeNodeList) {
            childNodeList.Add(exeNode);
            exeNode.myParentNode = this;
        }
    }

    /// <summary>
    /// Node削除
    /// </summary>
    public void RemoveChildNodeList(ExecuteNode rmExeNode) {
        if (!childNodeList.Contains(rmExeNode)) return;

        // 消すノードのインデックス番号取得
        int index = childNodeList.IndexOf(rmExeNode);
        
        // その番号から後のノードを全部削除
        childNodeList.RemoveRange(index, childNodeList.Count - index);        
    }

    /// <summary>
    /// 子ノードの数によって下につなげるノードのオフセット座標を更新
    /// </summary>
    private void ConnectNodeOffsetPosUpdate() {
        connectNodeOffsetPos = baseConnectNodeOffsetPos + new Vector2(0, -GetNodeHeight() + 0.6f);
        connectableNodeOffsetPos = baseConnectableNodeOffsetPos + new Vector2(0, -GetNodeHeight() + 0.6f);
    }

    /// <summary>
    /// 子ノードの数を取得
    /// </summary>
    public int GetChildNodeCount() {
        return childNodeList.Count;
    }

    /// <summary>
    /// 子ノード含めた全体の高さ取得
    /// </summary>
    public float GetNodeHeight() {
        float exeNodeHeight = 0.6f;
        float conNodeHeight = 1.15f;
        
        int exeChildCount = 0;
        int conChildCount = 0;
        float conChildHeight = 0;

        foreach (var childNode in childNodeList) {
            if (childNode.TryGetComponent<ConnectableParentNode>(out var node)) {
                conChildHeight += node.GetNodeHeight() + conNodeHeight;
                conChildCount++;
            }
            else {
                exeChildCount++;
            }
        }

        if (exeChildCount < 1 && conChildCount < 1) {
            if (this.nodeType == NodeType.Execute) {
                exeChildCount = 1;
            }
            else if (this.nodeType == NodeType.ConnectableParent) {
                conChildHeight = exeNodeHeight;
            }
        }

        return exeChildCount * exeNodeHeight + conChildHeight;
    }
}
