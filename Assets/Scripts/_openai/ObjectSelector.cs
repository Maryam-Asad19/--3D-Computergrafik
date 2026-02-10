using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using StarterAssets;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Cinemachine;


public class ObjectSelector : MonoBehaviour
{
    public Camera mainCamera;           // دوربین اصلی صحنه
    public GameObject infoPanel;        // پنل UI که باید نمایش داده بشه
    public string selectableTag = "Selectable";  // فقط آبجکت‌هایی با این Tag انتخاب‌پذیر باشن

    private GameObject selectedObject;

  void Update()
{
    if (Mouse.current.leftButton.wasPressedThisFrame)
    {
        // اول بررسی کن که روی UI کلیک نشده
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return; // کاربر روی دکمه یا فیلد چت کلیک کرده، پس هیچی اجرا نشه
        }

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePos); // به جای Camera.main
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            // فقط ادامه بده اگر آبجکت تگ خاص داره
            if (hit.collider.CompareTag(selectableTag))
            {
                selectedObject = hit.collider.gameObject;
                ShowPanel();
                Debug.Log("✅ Object Selected: " + selectedObject.name);
            }
        }
    }
}

    void ShowPanel()
{
    if (infoPanel == null)
    {
        Debug.LogError("⚠️ InfoPanel is not assigned!");
        return;
    }

    if (selectedObject == null)
    {
        Debug.LogError("⚠️ selectedObject is null!");
        return;
    }

    infoPanel.SetActive(true);
    Cursor.visible = true;
    Cursor.lockState = CursorLockMode.None;

    Debug.Log("✅ Selected Object: " + selectedObject.name);
}

}
