using UnityEngine;
using UnityEngine.UI;
using Assets.Scripts;

public class StartGame : MonoBehaviour
{
    public Canvas makeUpCanvas;
    public Image shadows1, shadows2, blush, lipstick, acne;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ProcessScripts.SetAlpha(shadows1, 0f);
        ProcessScripts.SetAlpha(shadows2, 0f);
        ProcessScripts.SetAlpha(blush, 0f);
        ProcessScripts.SetAlpha(lipstick, 0f);
        ProcessScripts.SetAlpha(acne, 255f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
