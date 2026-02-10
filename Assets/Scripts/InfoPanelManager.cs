using UnityEngine;
using TMPro; // حتما این خطو اضافه کن!

public class InfoPanelManager : MonoBehaviour
{
    public static InfoPanelManager Instance;

    public GameObject panel;     // برای اشاره به پنل کلی (مثلاً: InfoPanel)
    public TMP_Text infoText;    // متن داخلی پنل

    void Awake()
    {
        Instance = this;
        panel.SetActive(false); // در شروع مخفی باشه
    }

    public void ShowInfo(string message)
    {
        infoText.text = message;  // متن رو بگذار
        panel.SetActive(true);    // نمایش پنل
    }

    public void HideInfo()
    {
        panel.SetActive(false);   // مخفی‌کردن پنل
    }
}
