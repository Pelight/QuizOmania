using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

[CreateAssetMenu(fileName = "Question", menuName = "Question_SO")]
public class Question_SO : ScriptableObject
{
    [TextArea(2,6)]
    [SerializeField] string question;
    [SerializeField] string[] anwser = new string[4];
    [SerializeField] int indexCorrect;
    public string GetQuestion()
    {
        return question;
    }

    public string GetAnwser(int index)
    {
        return anwser[index];
    }

    public int GetIndexCorrect()
    {
        return indexCorrect;
    }    
    
}
