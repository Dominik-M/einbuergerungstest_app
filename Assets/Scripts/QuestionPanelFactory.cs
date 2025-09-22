using System;
using UnityEngine;
using UnityEngine.UI;

public class QuestionPanelFactory : MonoBehaviour
{
    public GameObject questPanelPrefab;

    void Start()
    {
        foreach (Question q in Question.getAllQuestions())
        {
            Debug.Log("Create QuestionPanel for ID: " + q.ID + ", Category: " + q.GetCategory());
            Debug.Log("Title: " + q.titleText);
            GameObject instance = Instantiate(questPanelPrefab);
            instance.transform.SetParent(transform);
            Text text = instance.transform.Find("Text").GetComponent<Text>();
            text.text = q.titleText;
            text = instance.transform.Find("RightAnswer").GetComponent<Text>();
            try
            {
                text.text = "Antwort: " + q.answers[q.rightAnswerIdx];
            }
            catch (Exception)
            {
                Debug.LogWarning("Right Answer not found for idx=" + q.rightAnswerIdx);

            }
        }
    }

}
