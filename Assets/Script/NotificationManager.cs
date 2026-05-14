using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class NotificationManager : MonoBehaviour
{
    public GameObject popupNotification;
    public TMP_Text popupText;
    public GameObject patientListContainer;
    public GameObject patientButtonPrefab;

    public void AddPatient(string patientName) {
        popupNotification.SetActive(true);
        //popupText.text = "A Patient has been added!";


        GameObject newButton = Instantiate(patientButtonPrefab, patientListContainer.transform);
        newButton.GetComponentInChildren<TMP_Text>().text = patientName;
        newButton.GetComponent<Button>().onClick.AddListener(() => OpenPatientDocument(patientName));
    }


    public void ClosePopup() {
        popupNotification.SetActive(false);
    }

    public void ShowNotificationPanel(string message)
    {
        popupNotification.SetActive(true);
        popupText.text = message;
    }

    IEnumerator HidePopup() {
        yield return new WaitForSeconds(26f);
        popupNotification.SetActive(false);
    }

    void OpenPatientDocument(string patientName) {
        Debug.Log("Opening document for " + patientName);

    }
}
