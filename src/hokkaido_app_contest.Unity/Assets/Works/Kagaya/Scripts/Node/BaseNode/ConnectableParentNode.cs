using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class ConnectableParentNode : ExecuteNode {
    // 子につなげるノードのオフセット座標
    public Vector2 childNodeOffsetPos;

    // 下につなげるノードのオフセット座標を保存用
    private Vector2 connectNodeOffsetPosBase;

    /// <summary>
    /// 子ノードリスト
    /// </summary>
    [SerializeField] protected List<ExecuteNode> childNodeList = new List<ExecuteNode>();

    // 下につなげられるか
    public bool isConnectableUnder = false;

    protected override void Start() {
        base.Start();
        // オフセット座標保持
        connectNodeOffsetPosBase = connectNodeOffsetPos;
    }

    protected override void Update() {
        base.Update();

        if (childNodeList.FirstOrDefault()) {
            childNodeList.First().transform.position = (Vector2)this.transform.position + childNodeOffsetPos;
        }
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

        // オフセット座標を更新
        ConnectNodeOffsetPosUpdate();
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

        // オフセット座標を更新
        ConnectNodeOffsetPosUpdate();
    }

    /// <summary>
    /// 子ノードの数によって下につなげるノードのオフセット座標を更新
    /// </summary>
    private void ConnectNodeOffsetPosUpdate() {
        connectNodeOffsetPos = (childNodeList.Count + 1) * connectNodeOffsetPosBase;
    }
}
