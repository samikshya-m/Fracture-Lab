using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using Unity.VisualScripting; // For Button

public class HospitalDialogueClick : MonoBehaviour
{
    public GameObject goToXrayButtonPrefab;
    private GameObject goToXrayButtonInstance;
    private bool dialogueFinished = false;

    [Header("NPC Bubbles")]
    public TextMeshProUGUI patientText;
    public TextMeshProUGUI receptionistText;

    [Header("Transition UI")]
    public GameObject blackScreenPanel;   
    public TextMeshProUGUI xrayText;

    [Header("After Transition")]
    public Camera ReceptionCamera;
    public Camera XrayRoomCamera;

    [Header("For Main Game")]
    public Camera display3Camera;
    public Camera mainGameCamera;
    public GameObject notePanel;
    public GameObject doctorInfoPanel;
    public GameObject playButton;

    private string[] lines = {
        "Patient: Hello!",
        "Receptionist: Hi,What happened?",
        "Patient: I had a really bad accident.",
        "Receptionist: okay, i am gonna need you to fill this form first.",
        "Patient: okay!",
        "Receptionist: can you please go to x ray room for a full body checkup.",
        "Patient: Alright."
    };

    private int currentLine = 0;

    void Start()
    {
        HideAll();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) NextLine();

        if (Input.GetMouseButton(0))
        {
            Ray ray = display3Camera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("XrayMachine"))
                {
                    XrayRoomCamera.enabled = false;
                    mainGameCamera.enabled = true;
                    notePanel.SetActive(false);
                    doctorInfoPanel.SetActive(true);
                    playButton.SetActive(true);
                }
            }
        }
    }

    public void NextLine()
    {
        if (dialogueFinished) return; // stop if already finished

        HideAll();

        if (currentLine >= lines.Length)
        {
            ShowGoToXrayButton();
            dialogueFinished = true; // mark dialogue as finished
            return;
        }

        string line = lines[currentLine];
        Debug.Log("Line " + currentLine + ": " + line);

        TextMeshProUGUI speakingText;
        Transform bubbleCanvas;

        if (line.StartsWith("Patient:"))
        {
            speakingText = patientText;
            bubbleCanvas = patientText.transform.parent;
        }
        else
        {
            speakingText = receptionistText;
            bubbleCanvas = receptionistText.transform.parent;
        }

        speakingText.text = line.Substring(line.IndexOf(':') + 1).Trim();
        bubbleCanvas.gameObject.SetActive(true);

        currentLine++;
    }

    void HideAll()
    {
        if (patientText) patientText.transform.parent.gameObject.SetActive(false);
        if (receptionistText) receptionistText.transform.parent.gameObject.SetActive(false);
    }

    public void GoToXrayRoom()
    {
        StartCoroutine(ShowXrayTransition());
        Debug.Log("Button clicked!");
    }

    IEnumerator ShowXrayTransition()
    {
        if (goToXrayButtonInstance != null)
            goToXrayButtonInstance.SetActive(false);
        blackScreenPanel.SetActive(true);
        xrayText.gameObject.SetActive(true);

        yield return new WaitForSeconds(1.5f);

        blackScreenPanel.SetActive(false);
        xrayText.gameObject.SetActive(false);

        ReceptionCamera.enabled = false;
        XrayRoomCamera.enabled = true;

       

        notePanel.SetActive(false);
        doctorInfoPanel.SetActive(false);
        playButton.SetActive(false);

        ShowNote();

        Debug.Log("Now inside the X-ray Room!");
        // Optional: teleport patient or load new scene here
        // SceneManager.LoadScene("XrayRoom");
    }

    void ShowGoToXrayButton()
    {
        Debug.Log("Button prefab instantiated!");
        if (goToXrayButtonPrefab == null)
        {
            Debug.LogError("GoToXrayButtonPrefab is not assigned in the Inspector!");
            return;
        }

        GameObject canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            Debug.LogError("No Canvas found in the scene! Make sure you have one named 'Canvas'.");
            return;
        }

        goToXrayButtonInstance = Instantiate(goToXrayButtonPrefab, canvas.transform);
        goToXrayButtonInstance.GetComponentInChildren<TMPro.TMP_Text>().text = "Go to X-Ray Room";
        goToXrayButtonInstance.GetComponent<Button>().onClick.AddListener(() => GoToXrayRoom());
    }

    void ShowNote()
    {
        notePanel.SetActive(true);
    }
}