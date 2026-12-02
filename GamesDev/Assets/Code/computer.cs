using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class ComputerTerminal : MonoBehaviour
{
    public GameObject endScreen;
    public GameObject interactionPrompt;

    public float endDelay = 3f;

    private KeycardInventory playerInventory;
    private bool demoCompleted = false;

    void Start()
    {
        endScreen.SetActive(false);
        interactionPrompt.SetActive(false);
    }

    void Update()
    {
        if (playerInventory != null && !demoCompleted)
        {
            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                UseComputer();
            }
        }
    }

    void UseComputer()
    {
        demoCompleted = true;
        interactionPrompt.SetActive(false);
        StartCoroutine(EndDemo());
    }

    IEnumerator EndDemo()
    {
        yield return new WaitForSeconds(endDelay);

        endScreen.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        KeycardInventory player =
            other.GetComponentInParent<KeycardInventory>();

        if (player != null && !demoCompleted)
        {
            playerInventory = player;
            interactionPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (playerInventory != null &&
            other.GetComponentInParent<KeycardInventory>() 
            == playerInventory)
        {
            playerInventory = null;
            interactionPrompt.SetActive(false);
        }
    }
}