using UnityEngine;

public class POIClick : MonoBehaviour
{
    [TextArea]
    public string infoText; // متنی که با کلیک نمایش داده می‌شود

    void OnMouseDown()
    {
        if (InfoPanelManager.Instance != null)
        {
            InfoPanelManager.Instance.ShowInfo(infoText);
        }
    }
}
