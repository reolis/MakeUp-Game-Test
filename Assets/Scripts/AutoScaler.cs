using UnityEngine;
using UnityEngine.UI;

public class AutoScaler : MonoBehaviour
{
    public CanvasScaler canvasScaler;
    public Vector2 referenceResolution = new Vector2(1080, 1920);

    public RectTransform[] uiElements;

    private float aspectRatio;

    void Start()
    {
        aspectRatio = (float)Screen.width / Screen.height;

        if (canvasScaler != null)
        {
            canvasScaler.referenceResolution = referenceResolution;

            if (aspectRatio >= 2.0f)
                canvasScaler.matchWidthOrHeight = 0;
            else if (aspectRatio < 1.5f)
                canvasScaler.matchWidthOrHeight = 1;
            else
                canvasScaler.matchWidthOrHeight = 0.5f;
        }

        /*foreach (RectTransform element in uiElements)
        {
            if (element != null)
            {
                float scaleFactor = Screen.height / referenceResolution.y;
                element.localScale = Vector3.one * scaleFactor;
            }
        }*/
    }
}