using UnityEngine;

public class DisplaySetup : MonoBehaviour
{
    public Camera ReceptionCamera;
    public Camera camera2;
    public Camera XrayRoomCamera;
    public Camera ComputerCamera;
    public Camera MainGameCamera;
    void Start()
    {

        Display.displays[0].Activate();
        Debug.Log("Display 0 (Main) activated");

        // Force all cameras to render to Display 1 for debugging
        ReceptionCamera.targetDisplay = 0;
        camera2.targetDisplay = 0;
        XrayRoomCamera.targetDisplay = 0;
        ComputerCamera.targetDisplay = 0;
        MainGameCamera.targetDisplay = 0;

        // Enable only ReceptionCamera at start
        ReceptionCamera.enabled = true;
        camera2.enabled = false;
        XrayRoomCamera.enabled = false;
        ComputerCamera.enabled = false;
        MainGameCamera.enabled = false;

        Debug.Log("ReceptionCamera enabled, others disabled for debug mode");

    }


}
