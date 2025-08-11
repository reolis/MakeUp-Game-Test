using UnityEngine;
using UnityEngine.UI;

public class ChangeTab : MonoBehaviour
{
    public Button tab;
    public Sprite[] sprites;
    public GameObject[] rows;

    void Start()
    {
        tab = GetComponent<Button>();
    }

    public void Change()
    {
        SetImages();
    }

    private void SetImages()
    {
        if (rows != null && rows.Length > 0)
        {
            Transform parent = rows[0].transform.parent;
            int spriteIndex = 0;

            for (int rowIndex = 0; rowIndex < parent.childCount; rowIndex++)
            {
                Transform row = parent.GetChild(rowIndex);

                int imagesInRow = row.GetComponentsInChildren<Image>().Length;
                if (spriteIndex >= sprites.Length)
                {
                    row.gameObject.SetActive(false);
                    continue;
                }

                row.gameObject.SetActive(true);
                var images = row.GetComponentsInChildren<Image>();

                foreach (var image in images)
                {
                    if (spriteIndex < sprites.Length)
                    {
                        image.sprite = sprites[spriteIndex];
                        spriteIndex++;
                    }
                    else
                    {
                        image.sprite = null;
                    }
                }
            }
        }
    }
}