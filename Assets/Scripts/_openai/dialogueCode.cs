//using UnityEngine;
//using UnityEngine.UI;
//using TMPro;
//public class dialogueCode : MonoBehaviour
//{

    //[SerializeField] private GameObject Panel;
    //[SerializeField] private GameObject Player;
    //[SerializeField] private GameObject Place;
    //[SerializeField] private Button Btn;
    //public TMP_InputField inputField;
    //[SerializeField] TMP_Text txt;

    //private void OnTriggerEnter(Collider other)
    //{
        //if (other.CompareTag("Player"))
        //{
            //Btn.gameObject.SetActive(true);
            //ActivePanel();
        //}
    //}
    //private void OnTriggerExit(Collider other)
    //{
        //if (other.CompareTag("Player"))
        //{
            //Btn.gameObject.SetActive(false);
            //ExitPanel();    
        //}
    //}


    //public  void ActivePanel()
    //{
        //inputField.text = "";
        //txt.text = "";
        //Btn.gameObject.SetActive(false);
        //Panel.gameObject.SetActive(true);
        //Player.gameObject.SetActive(false);
    //}
    //public void ExitPanel()
    //{
        //Player.transform.position = Place.transform.position;
        //Btn.gameObject.SetActive(false);
        //Panel.gameObject.SetActive(false);
        //Player.gameObject.SetActive(true);
    //}

//}


using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using StarterAssets;
using UnityEngine.InputSystem;

public class dialogueCode : MonoBehaviour
{
    [SerializeField] private GameObject Panel;
    [SerializeField] private GameObject Player;
    [SerializeField] private GameObject Place;
    [SerializeField] private Button Btn; 
    public TMP_InputField inputField;
    [SerializeField] TMP_Text txt;

    private ThirdPersonController controller;
    private StarterAssetsInputs inputScript;
    private PlayerInput playerInput;

    private void Start()
    {
        controller = Player.GetComponent<ThirdPersonController>();
        inputScript = Player.GetComponent<StarterAssetsInputs>();
        playerInput = Player.GetComponent<PlayerInput>();

       /* Btn.onClick.AddListener(() =>
        {
            ExitPanel();
        });*/
    }


    private void OnTriggerEnter(Collider other)
    {
       
        if (other.gameObject == Player)
        {
            Btn.gameObject.SetActive(true);
  
        }
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
     private void OnTriggerExit(Collider other)
    {
        /*if (other.CompareTag("Player"))
        {
            ActivePanel();
        }
        */
        if (other.gameObject == Player)
        {
            Btn.gameObject.SetActive(false);
  
        }
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ActivePanel()
    {
        inputField.text = "";
        txt.text = "";
        Panel.SetActive(true);
       
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        

        if (controller != null)
            controller.enabled = false;

        if (inputScript != null)
            inputScript.enabled = false;

        if (playerInput != null)
            playerInput.enabled = false;
        Player.SetActive(false);

    
        EventSystem.current.SetSelectedGameObject(inputField.gameObject);
        inputField.ActivateInputField();
        Btn.gameObject.SetActive(false);
    }

    public void ExitPanel()
    {
        Player.transform.position = Place.transform.position;
        Panel.SetActive(false);
        Btn.gameObject.SetActive(false);

        
        if (controller != null)
            controller.enabled = true;

        if (inputScript != null)
            inputScript.enabled = true;

        if (playerInput != null)
            playerInput.enabled = true;
            Player.SetActive(true);
    }
}
