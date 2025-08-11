using UnityEngine;
using UnityEngine.UI;

public class GetItem : MonoBehaviour
{
    public Button btnItem;
    public GameObject brush;
    public static bool isShadows = false, isBlush = false, isLipstick = false;
    public static bool isReady = false;
    public static string itemName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        btnItem = GetComponent<Button>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GetItemByClick()
    {
        if (btnItem != null)
        {
            isShadows = false;
            isBlush = false;
            isLipstick = false;

            var type = btnItem.image.sprite.name.ToLower();

            if (type.Contains("eyeshadow")) isShadows = true;
            if (type.Contains("blush")) isBlush = true;
            if (type.Contains("lipstick")) isLipstick = true;

            RectTransform rect = brush.GetComponent<RectTransform>();
            Vector2 size = rect.rect.size * rect.lossyScale;
            Vector3 itemCenter = btnItem.transform.position;
            brush.transform.position = itemCenter + new Vector3(size.x / 2, -size.y / 2, 0);
            brush.transform.rotation = Quaternion.Euler(0f, 0f, 45f);

            itemName = type;
            Debug.Log($"Item is getting: {type}");
        }
    }
}
