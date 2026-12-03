using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;

public abstract class ExecuteNode : BaseNode {
    // 下につなげるノードのオフセット座標
    public Vector2 connectNodeOffsetPos;
    public Vector2 connectableNodeOffsetPos;

    // 当たった対象のノード
    private ExecuteNode targetNode;

    // 自分がどの親ノードの子に入っているか
    public ConnectableParentNode myParentNode;

    // 自分がどのノードの下についているか
    public ExecuteNode myConnectTopNode;
    // 自分の下にどのノードがついているか
    public ExecuteNode myConnectBottomNode;

    /// <summary>
    /// 実行メソッド
    /// </summary>
    public abstract UniTask Execute(Transform target, CancellationToken ct);

    /// <summary>
    /// Nodeを削除
    /// </summary>
    public abstract void RemoveNode(CalculationNode rmNode);

    protected virtual void Update() {
        if (myConnectTopNode) {
            if (this.nodeType == NodeType.ConnectableParent) {
                this.transform.position = (Vector2)myConnectTopNode.transform.position + myConnectTopNode.connectableNodeOffsetPos;
            }
            else {
                this.transform.position = (Vector2)myConnectTopNode.transform.position + myConnectTopNode.connectNodeOffsetPos;
            }
        }
        else if (myParentNode) {
            if (this.nodeType == NodeType.ConnectableParent) {
                this.transform.position = (Vector2)myParentNode.transform.position + myParentNode.connectableChildNodeOffsetPos;
            }
            else {
                this.transform.position = (Vector2)myParentNode.transform.position + myParentNode.childNodeOffsetPos;
            }
        }
    }

    public override void GrabNode() {
        base.GrabNode();

        if (myParentNode) {
            myParentNode.RemoveChildNodeList(this);
            myParentNode = null;

            List<ExecuteNode> exeNodeList = new List<ExecuteNode>();
            SetConnectNodeList(ref exeNodeList);

            foreach (var exeNode in exeNodeList) {
                exeNode.myParentNode = null;
            }
        }

        if (myConnectTopNode) {
            myConnectTopNode.myConnectBottomNode = null;
            myConnectTopNode = null;
        }
    }

    /// <summary>
    /// つながっているノードの中で一番下のノード取得
    /// </summary>
    public ExecuteNode GetLastConnectNode() {
        if (myConnectBottomNode) {
            return myConnectBottomNode.GetLastConnectNode();
        }
        else {
            return this;
        }
    }

    /// <summary>
    /// 下につながっているノードをリストに格納
    /// </summary>
    public void SetConnectNodeList(ref List<ExecuteNode> nodeList) {
        nodeList.Add(this);
        myConnectBottomNode?.SetConnectNodeList(ref nodeList);
    }

    public override void ConnectNode() {
        if (this.GetComponent<StartNode>()) return;
        if (!triggerTargetNode) return;
        if (!triggerTargetNode.TryGetComponent<ExecuteNode>(out targetNode)) return;

        NodeType targetNodeType = targetNode.nodeType;

        // ノードのタイプによって処理別ける
        switch (targetNodeType) {
            case NodeType.Execute:
                ConnectToExecuteNode();
                break;
            case NodeType.ConnectableParent:
                // 右によってたら子に
                if (targetNode.transform.position.x < this.transform.position.x ||
                    targetNode.GetComponent<StartNode>()) {
                    ConnectToConnectableParentNode();
                }
                // 左なら下に
                else {
                    ConnectToExecuteNode();
                }
                break;
        }

        targetNode = null;
        triggerTargetNode = null;
    }

    #region つなげる処理

    /// <summary>
    /// ExecuteNodeにつなげる
    /// </summary>
    private void ConnectToExecuteNode(bool isSerchParentNode = true) {
        // 親ノードがあれば
        if (targetNode.myParentNode && isSerchParentNode) {
            targetNode = targetNode.myParentNode;
            ConnectToConnectableParentNode();
        }
        // 下につながっているノードがあれば
        else if (targetNode.myConnectBottomNode) {
            targetNode = targetNode.GetLastConnectNode();
        }

        myConnectTopNode = targetNode;
        targetNode.myConnectBottomNode = this;
    }
    /// <summary>
    /// ConnectableParentNodeにつなげる
    /// </summary>
    private void ConnectToConnectableParentNode() {
        var connectableParentNode = targetNode.GetComponent<ConnectableParentNode>();
        
        // つながってる一番下のノードを取得
        var lastNode = connectableParentNode.GetLastNode();
        // 子に追加
        connectableParentNode.AddChildNodeList(this);

        // 子の一番下のノードの下につなげる
        if (lastNode) {
            targetNode = lastNode;
            ConnectToExecuteNode(false);
        }
    }
    #endregion
}
