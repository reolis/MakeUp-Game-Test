using Assets.Scripts;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CreamProcess : MonoBehaviour, IDragHandler, IEndDragHandler
{
    public GameObject cream;
    public Image acne;
    public RectTransform canvasRectTransform;
    public RectTransform rectTransform;
    float threshold = 5f;
    float fadeSpeed = 0.5f;

    Vector3 startPosCream;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosCream = cream.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (acne.color.a > 0)
        {
            HandleFade(acne.rectTransform, acne);
            Debug.Log("Cleaning in progress...");
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 localPoint;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRectTransform, eventData.position, Camera.main, out localPoint))
        {
            Vector2 clampedPosition = ClampToWindow(localPoint);
            rectTransform.anchoredPosition = clampedPosition;
            cream.transform.rotation = Quaternion.Euler(0f, 0f, -45f);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        rectTransform.position = startPosCream;
        cream.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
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

    public void HandleFade(RectTransform targetPos, Image fadeImage)
    {
        float alpha = fadeImage.color.a;

        Vector3 brushWorldPos = rectTransform.position;
        Vector3 targetWorldPos = targetPos.position;

        float distance = Vector2.Distance(targetWorldPos, brushWorldPos);

        if (distance <= threshold)
            alpha -= fadeSpeed * Time.deltaTime;

        alpha = Mathf.Clamp01(alpha);

        ProcessScripts.SetAlpha(fadeImage, alpha);

        if (alpha < 0.01f)
            Debug.Log($"{fadeImage.name} fade out done!");
    }
}