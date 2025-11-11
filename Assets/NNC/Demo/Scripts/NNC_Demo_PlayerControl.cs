using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class NNC_Demo_PlayerControl : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float moveSpeed = 5f;

    [Header("Mouse Look")]
    public bool IsInputBlocked = false;
    [SerializeField] float mouseSensitivity = 2f;
    [SerializeField] Transform cameraTransform;
    private float verticalRotation = 0f;

    public event Action OnLeftClick;

    
    private NNC_Companion companion;

    private void Start()
    {
        OnLeftClick += InteractCheck;
    }

    void Update()
    {
        if (IsInputBlocked)
            return;

        PlayerMovement();
        PlayerMouseLook();

        if (Input.GetMouseButtonDown(0)) // Left click
        {
            OnLeftClick?.Invoke();
        }
    }

    private void PlayerMovement()
    {
        float moveX = Input.GetAxis("Horizontal"); // A/D or Left/Right
        float moveZ = Input.GetAxis("Vertical");   // W/S or Up/Down

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        transform.position += move * moveSpeed * Time.deltaTime;
    }

    private void PlayerMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        transform.Rotate(Vector3.up * mouseX);

        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f);

        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        }
    }

    private void InteractCheck()
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 5f)) // 5f = interaction range
        {
            GameObject target = hit.collider.gameObject;

            // Check by tag
            if (target.CompareTag("Companion"))
            {
                companion = target.GetComponent<NNC_Companion>();
                companion.OnInteract();
            }
        }
    }

    [SerializeField] float maxHealth = 100;
    private float currentHealth;

    public float CurrentHealth => currentHealth;


    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth < 0)
            currentHealth = 0;
    }

    public float GetHealthPercentage()
    {
        return currentHealth / maxHealth;
    }

}
