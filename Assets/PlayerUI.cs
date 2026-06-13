using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    public Image bloodScreen;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bloodScreen.color = new Color(0, 0, 0, 0);
    }

    public void FlashBloodScreen(float severity)
    {
        bloodScreen.color = new Color(0, 0, 0, 255);
    }
}
