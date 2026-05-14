using System.Collections;
using System.ComponentModel.Design;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class Question
{
    public string QuestionText;
    public string[] Options;
    public int correctAnswerIndex;
}


[System.Serializable]
public class BoneQuiz {
    public Sprite XrayImage;
    public Question[] questions;
}



public class GameManager : MonoBehaviour
{
    public Button PlayButton;
    public TMP_Text QuestionText;
    public Button[] OptionButtons;
    public TMP_Text ScoreText;
    public Image XrayImage;
    public GameObject doctorInfoPanel;

    public BoneQuiz[] boneQuizzes;

    private BoneQuiz currentQuiz;
    private int score = 0;
    private int correctAnswerIndex;
    private int currentQuestionIndex;
    private int currentQuizIndex =0;

    void Start()
    {
        HideUI();
        PlayButton.onClick.AddListener(StartQuiz);
    }

    void HideUI() {
        QuestionText.gameObject.SetActive(false);
        foreach (Button btn in OptionButtons)
        {
            btn.gameObject.SetActive(false);
        }
        ScoreText.gameObject.SetActive(false);
        XrayImage.gameObject.SetActive(false);
        doctorInfoPanel.SetActive(false);
    }

    void StartQuiz()
    {
        PlayButton.gameObject.SetActive(false);
        doctorInfoPanel.SetActive(false);

        QuestionText.gameObject.SetActive(true);
        foreach (Button btn in OptionButtons)
        {
            btn.gameObject.SetActive(true);
        }
        ScoreText.gameObject.SetActive(true);

        int randomIndex = Random.Range(0, boneQuizzes.Length);
        currentQuiz = boneQuizzes[randomIndex];

        currentQuestionIndex = 0;

        StartCoroutine(ShowXrayForSeconds(1.5f));
    }

    IEnumerator ShowXrayForSeconds(float seconds) {
        XrayImage.gameObject.SetActive(true);
        XrayImage.sprite = currentQuiz.XrayImage;

        foreach (Button btn in OptionButtons) {
            btn.gameObject.SetActive(false);
        }

        yield return new WaitForSeconds(seconds);

        XrayImage.gameObject.SetActive(false);

        foreach (Button btn in OptionButtons)
        {
            btn.gameObject.SetActive(true);
        }
        LoadQuestion();
    }

    void LoadQuestion()
    {
        Question q = currentQuiz.questions[currentQuestionIndex];
        QuestionText.text = q.QuestionText;
        XrayImage.sprite = currentQuiz.XrayImage;

        for (int i = 0; i < OptionButtons.Length; i++)
        {
            OptionButtons[i].GetComponentInChildren<TMP_Text>().text = q.Options[i];
            int index = i;
            OptionButtons[i].onClick.RemoveAllListeners();
            OptionButtons[i].onClick.AddListener(() => CheckAnswer(index));
        }
        correctAnswerIndex = q.correctAnswerIndex;
    }

    void CheckAnswer(int index)
    {
        if (index == correctAnswerIndex)
        {
            score++;
            ScoreText.text = "Score: " + score;
        }

        currentQuestionIndex++;
        if (currentQuestionIndex < currentQuiz.questions.Length)
        {
            LoadQuestion();
        }
        else
        {
            QuestionText.text = "Quiz Finished";
            XrayImage.gameObject.SetActive(false);
            foreach (Button btn in OptionButtons)
            {
                btn.gameObject.SetActive(false);
            }
        }
    }
}
