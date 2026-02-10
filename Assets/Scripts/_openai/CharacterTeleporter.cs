using UnityEngine;

public class CharacterTeleporter : MonoBehaviour
{
    public GameObject character;           // آبجکت کاراکتر (مثلاً PlayerArmature)
    public Transform targetLocation;  
    public Transform StartLocation;     // مکانی که کاراکتر باید بره (در Cesium یا هر جای دیگه)
    public GameObject infoPanel; // پنل UI که باید نمایش داده بشه
    public void TeleportCharacter()
    {
        if (character != null && targetLocation != null)
        {
            CharacterController controller = character.GetComponent<CharacterController>();

            if (controller != null)
            {
                controller.enabled = false; // غیرفعال کن تا بدون خطا جابجا شه
                character.transform.position = targetLocation.position;
                controller.enabled = true;  // دوباره فعال کن
            }
            else
            {
                character.transform.position = targetLocation.position;
            }

            Debug.Log("🧍 کاراکتر به مکان جدید منتقل شد: " + targetLocation.name);
        }
        else
        {
            Debug.LogError("⚠️ character یا targetLocation تعریف نشده!");
        }
    }

    public void TeleportCharacterToStart()
    {
        if (character != null && StartLocation != null)
        {
            CharacterController controller = character.GetComponent<CharacterController>();

            if (controller != null)
            {
                controller.enabled = false; // غیرفعال کن تا بدون خطا جابجا شه
                character.transform.position = StartLocation.position;
                infoPanel.SetActive(false); // پنل UI رو مخفی کن        
                controller.enabled = true;  // دوباره فعال کن
            }
            else
            {
                character.transform.position = StartLocation.position;
            }

            Debug.Log("🧍 کاراکتر به مکان جدید منتقل شد: " + StartLocation.name);
        }
        else
        {
            Debug.LogError("⚠️ character یا StartLocation تعریف نشده!");
        }
    }
    
}
