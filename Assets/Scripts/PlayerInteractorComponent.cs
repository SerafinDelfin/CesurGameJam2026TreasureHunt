using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractorComponent : MonoBehaviour
{
    [SerializeField]
    InputActionReference Interact;

    [SerializeField]
    GameObject HUD;
    GameObject chest;

    private void Start()
    {
        Interact.action.performed += OnInteract;
        Interact.action.Enable();
    }
    private void OnDisable()
    {
        Interact.action.performed -= OnInteract;
    }
    private void OnInteract(InputAction.CallbackContext context)
    {
        if (chest == null) return;
        chest.GetComponent<ChestComponent>().Open();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("GoodChest") || other.CompareTag("BadChest"))
        {
            chest = other.gameObject;
            HUD.SetActive(true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("GoodChest") || other.CompareTag("BadChest"))
        {
            chest = null;
            HUD.SetActive(false);
        }
    }
}
