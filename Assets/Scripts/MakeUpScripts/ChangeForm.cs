using UnityEngine;
using UnityEngine.UI;

public class ChangeForm : MonoBehaviour
{
    public Image item;
    public Image brush;

    public Sprite brush1, brush2, brush3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        brush.sprite = brush2;
    }

    // Update is called once per frame
    void Update()
    {
        RectTransform brushRect = brush.GetComponent<RectTransform>();

        if (item.sprite.name.Contains("eyeshadow"))
        {
            brush.sprite = brush1;
            brushRect.sizeDelta = new Vector2(10f, 41.137f);
        }
        if (item.sprite.name.Contains("blush"))
        {
            brush.sprite = brush2;
            brushRect.sizeDelta = new Vector2(19.473f, 41.137f);
        }
        if (item.sprite.name.Contains("lipstick"))
        {
            brush.sprite = brush3;
        }
    }
}
