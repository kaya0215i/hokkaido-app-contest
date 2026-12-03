using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static CalculationNode;

public class HorizontalLayout : MonoBehaviour {
    private CalculationNode myNode;
    public RectTransform MyRectTransform { get; private set; }
    private Canvas canvas;

    private RectTransform leftInputField;
    private RectTransform rightInputField;
    private RectTransform operatorText;


    [SerializeField] HorizontalLayout leftSlotHorizontalLayout;
    [SerializeField] HorizontalLayout rightSlotHorizontalLayout;

    [SerializeField] private float nodeImageWidth;
    [SerializeField] private float paddingLR = 0f;
    [SerializeField] private float paddingL = 0f;
    private float childReductionRate = 0.9f;

    [SerializeField] private float operatorTextPaddingL = 0.1f;

    public BoxCollider2D nodeCollider;

    [SerializeField] private bool notSlot = false;
    [SerializeField] private bool onlyLeftSlot = false;
    [SerializeField] private bool isExeNode = false;
    [SerializeField] private float exePaddingL = 0f;

    [SerializeField] private bool isConnectableChildNode = false;
    private ConnectableParentNode connectableParentNode;

    private RectTransform middleImage;
    private RectTransform bottomImage;

    private void Awake() {
        myNode = this.GetComponentInParent<CalculationNode>();
        MyRectTransform = this.GetComponent<RectTransform>();
        canvas = this.transform.parent.GetComponent<Canvas>();
        if (!canvas) {
            canvas = this.transform.parent.parent.GetComponent<Canvas>();
        }

        nodeCollider = this.GetComponentInParent<BoxCollider2D>();

        if (isConnectableChildNode) {
            connectableParentNode = this.GetComponentInParent<ConnectableParentNode>();
        }
    }

    private void Start() {
        Image[] images = this.transform.parent.GetComponentsInChildren<Image>();

        foreach (RectTransform child in this.transform) {
            if (child.gameObject.name == "LeftInputSlot") {
                leftInputField = child;
            }
            else if (child.gameObject.name == "RightInputSlot") {
                rightInputField = child;
            }
            else if (child.gameObject.name == "OperatorText") {
                operatorText = child;
            }
        }

        if (isConnectableChildNode) {
            middleImage = this.transform.parent.GetChild(0).GetComponent<RectTransform>();
            bottomImage = this.transform.parent.GetChild(2).GetComponent<RectTransform>();
        }
    }

    private void Update() {
        WidthAdjustment();
        ConnectableChildHeightAdjustment();
    }

    /// <summary>
    /// 横の長さを調整
    /// </summary>
    private void WidthAdjustment() {
        if (notSlot) return;

        float operatorWidth = operatorText.rect.width * operatorText.localScale.x;
        float backImagewidth = GetWidth(InputSlot.Left) + operatorWidth + GetWidth(InputSlot.Right) + paddingLR * 2 + nodeImageWidth * 2 + paddingL /2 + operatorTextPaddingL;
        float currentWidth = nodeImageWidth;

        Vector2 pivotLeftCenter = MyRectTransform.position + new Vector3(-(backImagewidth * MyRectTransform.localScale.x / 2), 0, 0);
        if (isExeNode) {
            pivotLeftCenter = MyRectTransform.position + new Vector3(0, 0.08f);
            if (isConnectableChildNode) {
                pivotLeftCenter += new Vector2(0, -0.015f);
            }
        }

        // 背景画像の横の長さを調整
        MyRectTransform.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal,
                backImagewidth
            );

        if (isConnectableChildNode) {
            bottomImage.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal,
                backImagewidth
            );
        }

        // ノード自体のコライダーの大きさも変える
        nodeCollider.size = new Vector2(backImagewidth, nodeCollider.size.y);

        // 左の要素の横の長さを調整
        // 左のスロットにノードがあるとき
        if (!leftInputField.gameObject.activeSelf && leftSlotHorizontalLayout) {
            leftSlotHorizontalLayout.myNode.transform.position = pivotLeftCenter + new Vector2(GetWidth(InputSlot.Left) / 2, 0) + new Vector2(nodeImageWidth + exePaddingL, 0);
            currentWidth += exePaddingL;
        }
        else {
            currentWidth += paddingLR + paddingL;
            leftInputField.anchoredPosition = new Vector2(currentWidth, leftInputField.anchoredPosition.y);
        }

        // そのノードの横の長さとスケールをかけた値を追加
        currentWidth += GetWidth(InputSlot.Left);

        // 演算子テキスト
        // 真ん中の要素(演算子テキスト)の横の長さを調整
        operatorText.anchoredPosition = new Vector2(currentWidth + operatorTextPaddingL, operatorText.anchoredPosition.y);

        // 演算子テキストの横の長さとスケールをかけた値を追加
        currentWidth += operatorWidth;

        if (onlyLeftSlot) return;

        // 右の要素の横の長さを調整
        // 右のスロットにノードがあるとき
        if (!rightInputField.gameObject.activeSelf && rightSlotHorizontalLayout) {
            rightSlotHorizontalLayout.myNode.transform.position = pivotLeftCenter + new Vector2(currentWidth, 0) + new Vector2(GetWidth(InputSlot.Right) / 2, 0);
        }
        else {
            rightInputField.anchoredPosition = new Vector2(currentWidth, rightInputField.anchoredPosition.y);
        }
    }

    /// <summary>
    /// ifノードなどの縦の長さを調整
    /// </summary>
    private void ConnectableChildHeightAdjustment() {
        if (!isConnectableChildNode) return;
        middleImage.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, connectableParentNode.GetNodeHeight());

        bottomImage.anchoredPosition = new Vector2(bottomImage.anchoredPosition.x, middleImage.anchoredPosition.y) + new Vector2(0, -middleImage.rect.height + -0.3f);
    }

    /// <summary>
    /// 横の長さを取得
    /// </summary>
    private float GetWidth(InputSlot inputSlot) {
        if (inputSlot == InputSlot.Left) {
            // 左のスロットにノードがあるとき
            if (!leftInputField.gameObject.activeSelf && leftSlotHorizontalLayout) {
                // そのノードの横の長さとスケールをかけた値を追加
                return leftSlotHorizontalLayout.MyRectTransform.rect.width * leftSlotHorizontalLayout.MyRectTransform.localScale.x;
            }
            else if (leftInputField.gameObject.activeSelf && !leftSlotHorizontalLayout) {
                // InputFieldの横の長さとスケールをかけた値を追加
                return leftInputField.rect.width * leftInputField.localScale.x;
            }
        }
        else if (inputSlot == InputSlot.Right) {
            if (onlyLeftSlot) return default;

            // 右のスロットにノードがあるとき
            if (!rightInputField.gameObject.activeSelf && rightSlotHorizontalLayout) {
                // そのノードの横の長さとスケールをかけた値を追加
                return rightSlotHorizontalLayout.MyRectTransform.rect.width * rightSlotHorizontalLayout.MyRectTransform.localScale.x;
            }
            else if (rightInputField.gameObject.activeSelf && !rightSlotHorizontalLayout) {
                // InputFieldの横の長さとスケールをかけた値を追加
                return rightInputField.rect.width * rightInputField.localScale.x;
            }
        }
        return default;
    }

    /// <summary>
    /// スロットに追加
    /// </summary>
    public void AddSlot(HorizontalLayout addItem, InputSlot inputSlot) {
        // 使用中かどうか
        if (!leftSlotHorizontalLayout && inputSlot == InputSlot.Left) {
            // 保持
            leftSlotHorizontalLayout = addItem;

            // InputFieldのテキストを空にして非表示に
            leftInputField.GetComponent<AutoResizeInputField>()?.TextEmpty();
            leftInputField.gameObject.SetActive(false);
        }
        else if (!rightSlotHorizontalLayout && inputSlot == InputSlot.Right) {
            // 保持
            rightSlotHorizontalLayout = addItem;

            // InputFieldのテキストを空にして非表示に
            rightInputField.GetComponent<AutoResizeInputField>()?.TextEmpty();
            rightInputField.gameObject.SetActive(false);
        }
        else {
            return;
        }

        // 子のCanvasとコライダーのレイヤー調整
        addItem.ChildScaleAndLayerAdjustment(true, canvas.sortingOrder);
    }

    /// <summary>
    /// スロットから削除
    /// </summary>
    public void RemoveSlot(HorizontalLayout rmItem) {
        if (leftSlotHorizontalLayout && rmItem == leftSlotHorizontalLayout) {
            // 削除
            leftSlotHorizontalLayout = null;
            // InputField表示
            leftInputField.gameObject.SetActive(true);
        }
        else if (rightSlotHorizontalLayout && rmItem == rightSlotHorizontalLayout) {
            // 削除
            rightSlotHorizontalLayout = null;
            // InputField表示
            rightInputField.gameObject.SetActive(true);
        }
        else {
            return;
        }

        // 子のCanvasとコライダーのレイヤー調整
        rmItem.ChildScaleAndLayerAdjustment(false, canvas.sortingOrder);
    }

    /// <summary>
    /// 子のスケールとCanvasとコライダーのレイヤー調整
    /// </summary>
    public void ChildScaleAndLayerAdjustment(bool isAdd, int mySortingOrder) {
        // 追加時
        if (isAdd) {
            // 小さく
            myNode.transform.localScale *= childReductionRate;

            // Canvasのレイヤー番号を増やす(手前に)
            canvas.sortingOrder = mySortingOrder + 1;

            // コライダーの優先上げる
            myNode.orderInLayer = mySortingOrder + 1;
        }
        // 削除時
        else {
            // 大きく
            myNode.transform.localScale /= childReductionRate;

            if (myNode.IsGrabbed) {
                // Canvasのレイヤー番号を減らす(奥に)
                canvas.sortingOrder = 0;

                // コライダーの優先下げる
                myNode.orderInLayer = 0;
            }
            else {
                // Canvasのレイヤー番号を減らす(奥に)
                canvas.sortingOrder = mySortingOrder + 1;

                // コライダーの優先下げる
                myNode.orderInLayer = mySortingOrder + 1;
            }
        }

        // 左のスロットに入っていれば
        leftSlotHorizontalLayout?.ChildScaleAndLayerAdjustment(isAdd, canvas.sortingOrder);

        // 右のスロットに入っていれば
        rightSlotHorizontalLayout?.ChildScaleAndLayerAdjustment(isAdd, canvas.sortingOrder);
    }
}