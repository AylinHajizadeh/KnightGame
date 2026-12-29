using UnityEngine;
using UnityEngine.UI;

public class VolumeBar : MonoBehaviour
{
    public RectTransform bar;        
    public float fillWidth = 0.85f;    
    public float fillHeight = 0.35f;   
    Image[] blocks = new Image[10];
    static int level = 10;             

    void Start()   
    {
        float step = bar.rect.width * fillWidth / 10;
        for (int i = 0; i < 10; i++)
        {
            var block = new GameObject("Block", typeof(Image));
            block.transform.SetParent(bar, false);
            var rect = block.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(step * 0.75f, bar.rect.height * fillHeight);
            rect.anchoredPosition = new Vector2((i - 4.5f) * step, 0);
            blocks[i] = block.GetComponent<Image>();
        }
        Show();
    }

    public void Plus()  { level = Mathf.Min(level + 1, 10); Show(); }
    public void Minus() { level = Mathf.Max(level - 1, 0);  Show(); }

    void Show()
    {
        AudioListener.volume = level / 10f;   
        for (int i = 0; i < 10; i++)
        {
            blocks[i].color = new Color(0.1f, 0.5f, 1f);  
            blocks[i].enabled = i < level;               
        }
    }
}