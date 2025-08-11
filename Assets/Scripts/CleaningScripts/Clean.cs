using Assets.Scripts;
using UnityEngine;
using UnityEngine.UI;

public class Clean : MonoBehaviour
{
    public Button btnClean;
    public Image shadows1, shadows2;
    public Image blush;
    public Image lipstick;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        btnClean = GetComponent<Button>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CleanAll()
    {
        ProcessScripts.SetAlpha(shadows1, shadows2, 0f);
        ProcessScripts.SetAlpha(blush, 0f);
        ProcessScripts.SetAlpha(lipstick, 0f);
    }
}
