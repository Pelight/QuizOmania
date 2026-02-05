using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] float TimeToCompleteQuestion = 30f;
    [SerializeField] float TimeToShowCorrectAnwser = 5f;
    public bool isAnwseringQuestion;
    public bool loadNextQuestion;
    public float fillTimer;
    float timerValue;
    
    void Update() {
        UpdateTimer();
    }
    public void CancelTimer()
    {
        timerValue = 0;
    }
    void UpdateTimer()
    {
        timerValue -= Time.deltaTime;
        if (isAnwseringQuestion)
        {
            if(timerValue > 0)
            {
                fillTimer = timerValue / TimeToCompleteQuestion;
            }
            if(timerValue <= 0)
            {
                isAnwseringQuestion = false;
                timerValue = TimeToShowCorrectAnwser;
            }
        }
        else
        {
            if(timerValue > 0)
            {
                fillTimer = timerValue / TimeToShowCorrectAnwser;
            }
            if(timerValue <= 0 )
            {
                isAnwseringQuestion = true;
                timerValue = TimeToCompleteQuestion;
                loadNextQuestion = true;
            }
        }
    }
}
