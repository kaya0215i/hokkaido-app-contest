using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AutoResizeInputField : MonoBehaviour {
    private TMP_InputField inputField;
    private RectTransform inputImage;
    [SerializeField] private float minWidth = 0.75f;
    [SerializeField] private float padding = 0.5f;
    private RectTransform myRectTransform;

    private BoxCollider2D myBoxCollider2D;

    RectTransform caretRect;

    private Vector2 defaultTextPosition;
    private Vector2 defaultCaretPosition;

    private void Awake() {
        inputField = GetComponent<TMP_InputField>();

        myRectTransform = GetComponent<RectTransform>();
        myBoxCollider2D = GetComponent<BoxCollider2D>();

        defaultTextPosition = inputField.textComponent.rectTransform.anchoredPosition;
    }

    private void OnEnable() {
        inputField.onValueChanged.AddListener(Resize);
    }

    private void Start() {
        caretRect = inputField.transform.Find("Text Area/Caret") as RectTransform;

        inputImage = this.transform.GetChild(0).GetComponent<RectTransform>();

        defaultCaretPosition = caretRect.anchoredPosition;

        Resize(inputField.text);
    }

    private void LateUpdate() {
        caretRect.anchoredPosition = defaultCaretPosition;
        inputField.textComponent.rectTransform.anchoredPosition = defaultTextPosition;
    }

    /// <summary>
    /// 入力されている文字数によってInputFieldの幅を変える
    /// </summary>
    private void Resize(string text) {
        TMP_Text textComponent = inputField.textComponent;

        textComponent.ForceMeshUpdate();

        float textWidth = textComponent.GetPreferredValues(
            string.IsNullOrEmpty(text) ? "" : text
        ).x;

        float width = Mathf.Max(minWidth, textWidth + padding);

        myRectTransform.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            width
        );
        inputImage.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
        width
            );

        // Pivotを考慮したColliderの中心
        myBoxCollider2D.offset = new Vector2(
            (0.5f - myRectTransform.pivot.x) * width,
            (0.5f - myRectTransform.pivot.y) * myRectTransform.rect.height
        );

        myBoxCollider2D.size = new Vector2(
            width,
            0.56f
        );
    }

/// <summary>
/// テキストを空に
/// </summary>
public void TextEmpty() {
        inputField.text = string.Empty;
        Resize(inputField.text);
    }

    private void OnDisable() {
        inputField.onValueChanged.RemoveListener(Resize);
    }
}