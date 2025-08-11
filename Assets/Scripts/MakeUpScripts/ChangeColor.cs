using System.Linq;
using Assets.Scripts;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.UI;

public class ChangeColor : MonoBehaviour
{
    public Image item1;
    public Image item2;

    Sprite[] shadows1 = new Sprite[9];
    public Sprite s1_1, s1_2, s1_3, s1_4, s1_5, s1_6, s1_7, s1_8, s1_9;

    Sprite[] shadows2 = new Sprite[9];
    public Sprite s2_1, s2_2, s2_3, s2_4, s2_5, s2_6, s2_7, s2_8, s2_9;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shadows1 = new Sprite[] { s1_1, s1_2, s1_3, s1_4, s1_5, s1_6, s1_7, s1_8, s1_9 };
        shadows2 = new Sprite[] { s2_1, s2_2, s2_3, s2_4, s2_5, s2_6, s2_7, s2_8, s2_9 };
    }

    // Update is called once per frame
    void Update()
    {
        if (GetItem.isShadows)
        {
            SetColor();
        }
    }

    private void SetColor()
    {
        for (int i = 0; i < shadows1.Length; i++)
        {
            if (shadows1[i] == null || shadows2[i] == null) continue;

            var name = shadows1[i].name;
            if (name.Contains("eyeshadow_"))
            {
                if (name == GetItem.itemName)
                {
                    item1.sprite = shadows1[i];
                    item2.sprite = shadows2[i];

                    Debug.Log($"Color change on {name}");
                    break;
                }
            }
        }
    }
}
