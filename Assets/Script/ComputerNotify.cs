using UnityEngine;

public class ComputerNotify : MonoBehaviour
{
    void Start()
    {
        // Keep cursor visible
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public GameObject notificationPanel; // Assign in Inspector

    void OnMouseDown()
    {
        Debug.Log("Computer clicked!");
        notificationPanel.SetActive(true); // Show the panel when clicked
    }


}
