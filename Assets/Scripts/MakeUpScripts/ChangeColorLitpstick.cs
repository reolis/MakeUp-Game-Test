using System.Linq;
using Assets.Scripts;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;
using UnityEngine.UI;

public class ChangeColorLipstick : MonoBehaviour
{
    public Image item1;

    Sprite[] lipstick = new Sprite[6];
    public Sprite l1_1, l1_2, l1_3, l1_4, l1_5, l1_6;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lipstick = new Sprite[] { l1_1, l1_2, l1_3, l1_4, l1_5, l1_6 };
    }

    // Update is called once per frame
    void Update()
    {
        if (GetItem.isLipstick)
        {
            for (int i = 0; i < lipstick.Length; i++)
            {
                if (lipstick[i] == null) continue;

                var name = lipstick[i].name;
                if (name == GetItem.itemName)
                {
                    item1.sprite = lipstick[i];

                    Debug.Log($"Color change on {name}");
                    break;
                }
            }
        }
    }
}