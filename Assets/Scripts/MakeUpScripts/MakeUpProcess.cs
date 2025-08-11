using Assets.Scripts;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class MakeUpProcess : MonoBehaviour, IDragHandler
{
    public Image brush;
    public Image shadows1;
    public Image shadows2;
    public Image blush;
    public Image lipstick;

    public Canvas makeUpCanvas;

    public RectTransform canvasRectTransform;
    public RectTransform rectTransform;
    float threshold = 1f;
    float fadeSpeed = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        var type = brush.sprite.name.ToLower();

        if (type.Contains("eye"))
        {
            HandleFade(shadows2.rectTransform, shadows1, shadows2);
            Debug.Log("Shadows in process...");
        }
        if (type.Contains("blush"))
        {
            HandleFade(blush.rectTransform, blush);
            Debug.Log("Blush in process...");
        }
        if (type.Contains("lipstick"))
        {
            HandleFade(lipstick.rectTransform, lipstick);
            Debug.Log("Lipstick in process...");
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 localPoint;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRectTransform, eventData.position, Camera.main, out localPoint))
        {
            Vector2 clampedPosition = ClampToWindow(localPoint);
            rectTransform.anchoredPosition = clampedPosition;
        }
    }

    // Метод для корректного управления кистью
    private Vector2 ClampToWindow(Vector2 pos)
    {
        Vector2 minPosition = new Vector2(
            canvasRectTransform.rect.xMin + rectTransform.rect.width * rectTransform.pivot.x,
            canvasRectTransform.rect.yMin + rectTransform.rect.height * rectTransform.pivot.y);

        Vector2 maxPosition = new Vector2(
            canvasRectTransform.rect.xMax - rectTransform.rect.width * (1 - rectTransform.pivot.x),
            canvasRectTransform.rect.yMax - rectTransform.rect.height * (1 - rectTransform.pivot.y));

        float x = Mathf.Clamp(pos.x, minPosition.x, maxPosition.x);
        float y = Mathf.Clamp(pos.y, minPosition.y, maxPosition.y);

        return new Vector2(x, y);
    }

    public void HandleFade(RectTransform targetPos, Image fadeImage, Image fadeImage2)
    {
        float alpha = fadeImage.color.a;

        Vector3 brushWorldPos = rectTransform.position;
        Vector3 targetWorldPos = targetPos.position;

        float distance = Vector2.Distance(targetWorldPos, brushWorldPos);

        if (distance <= threshold)
            alpha += fadeSpeed * Time.deltaTime;

        alpha = Mathf.Clamp01(alpha);

        ProcessScripts.SetAlpha(fadeImage, fadeImage2, alpha);

        if (alpha > 0.99f)
            Debug.Log($"{fadeImage.name} step done!");
    }

    public void HandleFade(RectTransform targetPos, Image fadeImage)
    {
        float alpha = fadeImage.color.a;

        Vector3 brushWorldPos = rectTransform.position;
        Vector3 targetWorldPos = targetPos.position;

        float distance = Vector2.Distance(targetWorldPos, brushWorldPos);

        if (distance <= threshold)
            alpha += fadeSpeed * Time.deltaTime;

        alpha = Mathf.Clamp01(alpha);

        ProcessScripts.SetAlpha(fadeImage, alpha);

        if (alpha > 0.99f)
            Debug.Log($"{fadeImage.name} step done!");
    }
}
