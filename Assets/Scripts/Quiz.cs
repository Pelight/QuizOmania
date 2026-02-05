using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class Quiz : MonoBehaviour
{
    [Header("Вопрос")]
    [SerializeField] TextMeshProUGUI question_text;
    [SerializeField] List<Question_SO> questions = new List<Question_SO>();
    Question_SO currentQuestion;

    [Header("Ответы")]
    [SerializeField] GameObject[] anwser_button;
    bool hasAnwseredEarly = true;

    [Header("Спрайты ответов")]
    [SerializeField] Sprite defaultSprite;
    [SerializeField] Sprite selectedSprite;
    [SerializeField] Sprite correctSprite;
    TextMeshProUGUI button_text;
    Image buttonImage;
    int indexRightAnwser;
    
    [Header("Таймер")]
    [SerializeField] Image timer_image;
    Timer timer;
    
    [Header("Счет")]
    [SerializeField] TextMeshProUGUI score_text;
    ScoreKeeper scoreKeeper;
    [Header("Полоска прогресса")]
    [SerializeField] Slider progressBar;
    public bool isComplete;
    
    void Awake()
    {
        timer = FindFirstObjectByType<Timer>();
        scoreKeeper = FindFirstObjectByType<ScoreKeeper>();
        progressBar.value = 0;
        progressBar.maxValue = questions.Count;
    }
    void Update()
    {
        timer_image.fillAmount = timer.fillTimer;
        if (timer.loadNextQuestion)
        {
            if(progressBar.value == progressBar.maxValue)
            {
                isComplete = true;
            }
            hasAnwseredEarly = false;
            GetNextQuestion();
            timer.loadNextQuestion = false;
        }
        else if (!hasAnwseredEarly && !timer.isAnwseringQuestion)
        {
            ShowCorrectAnwser(-1);
            ButtonState(false);
        }
    }
    void GetRandomNextQuestion()
    {
        int index = Random.Range(0,questions.Count);
        currentQuestion = questions[index];
        if (questions.Contains(currentQuestion))
        {
            questions.Remove(currentQuestion);    
        }
        
    }
    public void OnAnwserSelected(int index)
    {
        hasAnwseredEarly = true;
        ButtonState(false);
        buttonImage = anwser_button[index].GetComponent<Image>();
        buttonImage.sprite = selectedSprite;
        ShowCorrectAnwser(index);
        timer.CancelTimer();
    }
    void ShowCorrectAnwser(int index)
    {
        
        if(index == currentQuestion.GetIndexCorrect())
        {
            question_text.text = "Правильно!";
            buttonImage = anwser_button[index].GetComponent<Image>();
            buttonImage.sprite = correctSprite;
            scoreKeeper.IncrementCorrectAnswer();
        }
        else
        {
            indexRightAnwser = currentQuestion.GetIndexCorrect();
            question_text.text = "Мне жаль, но правильный ответ: \n" + currentQuestion.GetAnwser(indexRightAnwser);
            buttonImage = anwser_button[indexRightAnwser].GetComponent<Image>();
            buttonImage.sprite = correctSprite;
        }
        
    }
    void GetNextQuestion()
    {
        if(questions.Count>0){
            ButtonState(true);
            ResetSpriteButton();
            GetRandomNextQuestion();
            DisplayQuestion();
            progressBar.value++;
            scoreKeeper.IncrementSeenQuestions();
        }
    }
    void DisplayQuestion()
    {
        if(scoreKeeper.GetCountSeenQuestions() != 0){score_text.text = "Счёт: " + scoreKeeper.CalculateScore() + "%";}
        question_text.text = currentQuestion.GetQuestion();
        ButtonState(true);
        for(int i = 0; i < anwser_button.Length; i++)
        {
        button_text = anwser_button[i].GetComponentInChildren<TextMeshProUGUI>();
        button_text.text = currentQuestion.GetAnwser(i);  
        }   
    }
    void ButtonState(bool state)
    {
        for(int i = 0; i < anwser_button.Length; i++)
        {
            Button button = anwser_button[i].GetComponent<Button>();
            button.interactable = state;
        }
    }
    void ResetSpriteButton()
    {
        for(int i = 0; i < anwser_button.Length; i++)
        {
            buttonImage = anwser_button[i].GetComponent<Image>();
            buttonImage.sprite = defaultSprite;
        }
    }
}
