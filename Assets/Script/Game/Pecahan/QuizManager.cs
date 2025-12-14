using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
    public static QuizManager instance;

    [System.Serializable]
    public class QuizQuestion
    {
        public Sprite questionImage;  
        public Sprite[] options;      
        public int correctOptionIndex;
    }

    public GameObject correct_feed, wrong_feed;
    public List<QuizQuestion> questions;
    public GameObject quizPanel;
    public Image questionImage;  
    public Button[] optionButtons;

    private List<int> askedQuestions = new List<int>();
    private int currentQuestionIndex;
    private int quizCount = 0;
    private int maxQuizCount = 2;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void StartQuiz()
    {
        if (quizCount >= maxQuizCount)
        {
            GameManagerPecahan.instance.EndGame();
            return;
        }

        Car.instance.PauseCar(); // pause mobil
        GameManagerPecahan.instance.PauseGameplay();  // pause gameplay, timer tetap jalan
        quizPanel.SetActive(true);
        currentQuestionIndex = GetRandomQuestionIndex();
        ShowQuestion(currentQuestionIndex);
        quizCount++;
    }

    int GetRandomQuestionIndex()
    {
        int index;
        do
        {
            index = Random.Range(0, questions.Count);
        } while (askedQuestions.Contains(index));

        askedQuestions.Add(index);
        return index;
    }

    void ShowQuestion(int index)
    {
        var q = questions[index];
        
        // Set gambar soal 
        if (questionImage != null && q.questionImage != null)
        {
            questionImage.sprite = q.questionImage;
        }
        else
        {
            Debug.LogWarning("QuestionImage atau sprite soal kosong!");
        }

        for (int i = 0; i < optionButtons.Length; i++)
        {
            if (i < q.options.Length)  // Memastikan tidak melebihi array options
            {
                Image optionImage = optionButtons[i].GetComponent<Image>(); 
                if (optionImage != null && q.options[i] != null)
                {
                    optionImage.sprite = q.options[i];
                    // Reset color ke white agar sprite terlihat full
                    optionImage.color = Color.white;
                }
                else
                {
                    Debug.LogWarning($"Image di optionButton {i} kosong atau sprite opsi {i} null!");
                }
            }
            
            int optionIndex = i; // capture for closure
            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => OnAnswerSelected(optionIndex));
        }
    }


    void OnAnswerSelected(int selectedIndex)
    {
        if (selectedIndex == questions[currentQuestionIndex].correctOptionIndex)
        {
            correct_feed.SetActive(false);
            correct_feed.SetActive(true);
            GameManagerPecahan.instance.AddScore(10); // 10 poin per jawaban benar
        }
        else
        {
            wrong_feed.SetActive(false);
            wrong_feed.SetActive(true);
        }

        quizPanel.SetActive(false);

        GameManagerPecahan.instance.ResumeGameplay();
        Car.instance.ResumeCar();

        // Jika sudah 2 quiz, akhiri game
        if (quizCount >= maxQuizCount)
        {
            GameManagerPecahan.instance.EndGame();
        }
    }
}
