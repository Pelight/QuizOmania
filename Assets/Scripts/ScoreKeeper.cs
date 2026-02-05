using System;
using UnityEngine;

public class ScoreKeeper : MonoBehaviour
{
    int countCorrectAnswers = 0;
    int countSeenQuestions = 0;
    public int GetCountCorrectAnswers()
    {
        return countCorrectAnswers;
    }
    public void IncrementCorrectAnswer()
    {
        countCorrectAnswers++;
    }
    public int GetCountSeenQuestions()
    {
        return countSeenQuestions;
    }
    public void IncrementSeenQuestions()
    {
        countSeenQuestions++;
    }
    
    public int CalculateScore()
    {
        return Mathf.RoundToInt(countCorrectAnswers / (float)countSeenQuestions * 100);
    }
}
