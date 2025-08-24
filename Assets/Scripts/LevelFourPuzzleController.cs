using UnityEngine;
using TMPro;

public class LevelFourPuzzleController : MonoBehaviour
{
    public static LevelFourPuzzleController instance;

    private int[] solution = new int[3];
    private int[] texts = new int[3];
    private int[] playerAnswer = new int[3] {0,0,0};
    [SerializeField] private TMP_Text[] solutionText = new TMP_Text[3];
    [SerializeField] private PressurePlatePhantom[] buttons;
    [SerializeField] private DoorController door;

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        AsignFirstID();
    }

    private void AsignFirstID()
    {
        for (int i = 0; i < solution.Length; i++)
        {
            solution[i] = i + 1;
            texts[i] = solution[i];
            solutionText[i].text = texts[i].ToString("0");
        }
    }
    
    public void AsignID()
    {
        for(int i = 0; i < texts.Length; i++)
        {
            texts[i] -= 1;
            if(texts[i] == 0)
            {
                texts[i] = 3;
            }
            solutionText[i].text = texts[i].ToString("0");
        }

        for (int i = 0; i < solution.Length; i++)
        {
            solution[i] += 1;
            if (solution[i] == 4)
            {
                solution[i] = 1;
            }
        }
    }

    public void ButtonPressed(int idButton)
    {
        for(int i = 0; i < playerAnswer.Length; i++)
        {
            if (playerAnswer[i] == 0)
            {
                playerAnswer[i] = idButton;
                CheckCorrect();
                return;
            }
        }
    }

    private void CheckCorrect()
    {
        for(int i = 0; i < solution.Length; i++)
        {
            if(solution[i] != playerAnswer[i])
            {
                return;
            }
        }
        door.Open();
    }

    public void ResetButtons()
    {
        foreach(PressurePlatePhantom i in buttons)
        {
            i.boxColl.enabled = true;
        }

        for(int i = 0; i < playerAnswer.Length; i++)
        {
            playerAnswer[i] = 0;
        }
    }
}
