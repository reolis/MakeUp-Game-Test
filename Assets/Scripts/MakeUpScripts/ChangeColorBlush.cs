using System.Linq;
using Assets.Scripts;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.UI;

public class ChangeColorBlush : MonoBehaviour
{
    public Image item1;

    Sprite[] blush = new Sprite[9];
    public Sprite b1_1, b1_2, b1_3, b1_4, b1_5, b1_6, b1_7, b1_8, b1_9;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        blush = new Sprite[] { b1_1, b1_2, b1_3, b1_4, b1_5, b1_6, b1_7, b1_8, b1_9 };
    }

    // Update is called once per frame
    void Update()
    {
        if (GetItem.isBlush)
        {
            for (int i = 0; i < blush.Length; i++)
            {
                if (blush[i] == null) continue;

                var name = blush[i].name;
                if (name == GetItem.itemName)
                {
                    item1.sprite = blush[i];

                    Debug.Log($"Color change on {name}");
                    break;
                }
            }
        }
    }
}