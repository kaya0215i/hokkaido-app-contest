using DG.Tweening;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class UserController : MonoBehaviour {
    private UserInputActions _actions;

    // つかめるオブジェクトのレイヤー
    private LayerMask targetLayerMask;

    // つかんでいるノード
    private BaseNode grabbingNode;
    // つかんでいるノードとのオフセット
    private Vector2 grabOffset;

    // 最初の動きか
    private bool isFirstMove = true;

    // ドラッグ中
    [SerializeField] private bool isDrag;

    // どれくらいの間隔からドラッグ判定にするか
    [SerializeField] private float thresholdDis = 0.5f;

    // 1つ前のフレームのタップした位置
    private Vector2? beforePointerPos = null;

    private void Start() {
        // つかめるオブジェクトにノードを追加
        targetLayerMask = targetLayerMask.Add("Node");

        // インプットアクションを有効に
        _actions = new UserInputActions();
        _actions.Enable();

        _actions.User.Interact.started += TouchNode;
        _actions.User.Interact.canceled += ReleseNode;
    }

    private  void OnDestroy() {
        _actions?.Dispose();
    }

    private void Update() {
        CheckDragPointer();
        MoveNode();
    }

    /// <summary>
    /// ポインターをドラッグしているか
    /// </summary>
    private void CheckDragPointer() {
        if (_actions.User.Interact.IsPressed()) {
            float pointerPosDis = 0f;

            // 値が入っているか
            if (beforePointerPos.HasValue) {
                pointerPosDis = Vector2.Distance(beforePointerPos.Value, GetPointerPos());
            }
            else {
                beforePointerPos = GetPointerPos();
            }

            if(pointerPosDis >= thresholdDis) {
                isDrag = true;
            }
        }
        else {
            beforePointerPos = null;
            isDrag = false;
        }
    }

    /// <summary>
    /// ノードを動かす
    /// </summary>
    private void MoveNode() {
        // ノードつかんでいるならマウスの/タッチしている位置に移動
        if (grabbingNode && isDrag && _actions.User.Interact.IsPressed()) {
            if (isFirstMove) {
                GrabAndReleseNode();

                isFirstMove = false;
            }

            // grabbingNode.transform.position = GetPointerPos() + grabOffset;
            grabbingNode.transform.DOMove(GetPointerPos() + grabOffset, 0.05f);
        }
    }

    /// <summary>
    /// ノードに触れる
    /// </summary>
    private void TouchNode(InputAction.CallbackContext ctxt) {
        if (ctxt.started) {
            Vector2 worldPoint = GetPointerPos();
            RaycastHit2D[] hits = Physics2D.RaycastAll(worldPoint, Camera.main.transform.forward.normalized, 100, targetLayerMask);
            // 優先度が高い順に並べ替えてから距離が近い順に並べ替える
            RaycastHit2D hit = hits.OrderByDescending(hit => hit.collider.GetComponent<BaseNode>().orderInLayer).ThenBy(hit => hit.distance).FirstOrDefault();

            if (hit &&
                hit.transform.CompareTag("Node")) {
                // ノードの情報保持
                grabbingNode = hit.transform.GetComponent<BaseNode>();
                // オフセット保持
                grabOffset = (Vector2)grabbingNode.transform.position - worldPoint;
            }
        }
    }

    /// <summary>
    /// ノードをつかむ
    /// </summary>
    private void GrabAndReleseNode() {
        Debug.Log($"つかむ > Node：{grabbingNode.transform.name}");

        // つかむ
        grabbingNode.GrabNode();

        // 衝突判定のためのRigidbodyを付与
        Rigidbody2D nodeRb = grabbingNode.gameObject.AddComponent<Rigidbody2D>();
        nodeRb.bodyType = RigidbodyType2D.Kinematic;
    }

    /// <summary>
    /// ノードを離す
    /// </summary>
    private void ReleseNode(InputAction.CallbackContext ctxt) {
        if (ctxt.canceled) {
            // ノードの情報を捨てる
            if (grabbingNode) {
                Debug.Log($"離す > Node：{grabbingNode.transform.name}");

                // ノードを離して Rigidbody削除
                grabbingNode.ReleseNode();
                Destroy(grabbingNode.gameObject.GetComponent<Rigidbody2D>());

                // ノードをつなげる処理へ
                grabbingNode.ConnectNode();

                grabbingNode = null;

                isFirstMove = true;
            }
            grabOffset = Vector2.zero;
        }
    }

    /// <summary>
    /// 押しているスクリーン座標取得
    /// </summary>
    private Vector2 GetPointerPos() {
        return Camera.main.ScreenToWorldPoint(_actions.User.Pointer.ReadValue<Vector2>());
    }
}
