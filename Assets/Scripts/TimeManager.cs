using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    public static TimeManager instance;

    private List<FrameRecorder> playerRecorder, lastLoopRecorder;
    [SerializeField] private GameObject playerPrefab, phantomPlayerPrefab;
    private Transform playerTransf;
    private Rigidbody2D phantomRb;
    public bool isRecording = false;
    [SerializeField] private int actualLevel = 0, actualLoop = 0, frame = 0, actualScene;
    [SerializeField] private Vector2[] spawnLevels = new Vector2[5];
    private List<PushableOrigin> boxes = new List<PushableOrigin>();
    private float timePlaying = 0f;
    private bool isPlaying = true;
    [SerializeField] private AudioClip sfxResetLoop;

    // UI
    private float actualTime;
    [SerializeField] private float timeLevels = 10f;
    [SerializeField] private TMP_Text textTime;

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(instance);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        playerRecorder = new List<FrameRecorder>();
        lastLoopRecorder = new List<FrameRecorder>();
        playerTransf = GameObject.Find("Player").GetComponent<Transform>();
        actualTime = timeLevels;
    }

    void Update()
    {
        if (isRecording)
        {
            if(actualTime > 0)
            {
                actualTime -= Time.deltaTime;
            }
            else if(actualTime <= 0)
            {
                RestartLoop();
            }
            actualTime = Mathf.Clamp(actualTime, 0, timeLevels); // Para que nunca tenga un valor inferior a 0 y lo muestre en textTime
            textTime.text = actualTime.ToString("Time left: 00");
        }
        
        if (isPlaying)
        {
            timePlaying += Time.deltaTime;
        }
        
    }

    void FixedUpdate()
    {
        if (isRecording)
        {
            FrameRecorder actualFrame = new FrameRecorder(playerTransf.position, playerTransf.GetComponent<Rigidbody2D>().linearVelocity);
            playerRecorder.Add(actualFrame);
        }

        if(actualLoop >= 1 && isRecording && frame < lastLoopRecorder.Count - 1)
        {
            FrameRecorder phantomFrame = new FrameRecorder(lastLoopRecorder[frame].position, lastLoopRecorder[frame].velocity);
            phantomRb.position = phantomFrame.position;
            phantomRb.linearVelocity = phantomFrame.velocity;
            frame++;
        }
    }

    private void RestartLoop()
    {
        isRecording = false;
        Destroy(GameObject.FindGameObjectWithTag("Player"));
        Destroy(GameObject.FindGameObjectWithTag("Phantom"));

        GameObject playerIns = Instantiate(playerPrefab);
        playerIns.transform.position = spawnLevels[actualLevel];
        playerTransf = playerIns.transform;

        GameObject phantomIns  = Instantiate(phantomPlayerPrefab);
        phantomIns.transform.position = spawnLevels[actualLevel];
        phantomRb = phantomIns.GetComponent<Rigidbody2D>();

        lastLoopRecorder.Clear();
        lastLoopRecorder.AddRange(playerRecorder);
        playerRecorder.Clear();

        frame = 0;
        actualTime = timeLevels;

        if(boxes.Count >= 1)
        {
            foreach (PushableOrigin i in boxes)
            {
                i.ResetToOrigin();
            }
        }

        if(actualLevel == 3)
        {
            LevelFourPuzzleController.instance.AsignID();
            LevelFourPuzzleController.instance.ResetButtons();
        }

        AudioManager.instance.PlaySFX(sfxResetLoop);
        actualLoop++;
    }

    public void NextLevel()
    {
        if (actualLevel < 4)
        {
            SceneManager.LoadScene(actualLevel + 2);
            actualLoop = 0;
            isRecording = false;
            frame = 0;
            actualLevel++;
            lastLoopRecorder.Clear();
            playerRecorder.Clear();
            boxes.Clear();
        }
        else
        {
            Time.timeScale = 0;
            GameObject.Find("MenuButton").GetComponent<Button>().onClick.AddListener(GoToTheMainMenu);
            GameObject.Find("Panel_final").GetComponent<CanvasGroup>().alpha = 1;
            GameObject.Find("Tiempo_salir_bucle").GetComponent<TMP_Text>().text = timePlaying.ToString("You broke the loop in: 000 seconds");
        }
    }

    public void SetTimeToZero()
    {
        actualTime = 0f;
    }

    private void OnLevelWasLoaded(int level)
    {
        playerTransf = GameObject.Find("Player").GetComponent<Transform>();
        textTime = GameObject.Find("Time_left_text").GetComponent<TMP_Text>();
        actualTime = timeLevels;
        actualLevel = level - 1;
        GameObject[] boxesGO = GameObject.FindGameObjectsWithTag("Pushable");

        if(boxesGO.Length >= 1)
        {
            foreach (GameObject i in boxesGO)
            {
                boxes.Add(i.GetComponent<PushableOrigin>());
            }
        }
        
    }

    public void GoToTheMainMenu()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
        Destroy(gameObject);
    }
}

public class FrameRecorder
{
    public Vector2 position;
    public Vector2 velocity;

    public FrameRecorder() { } 

    public FrameRecorder(Vector2 newPos, Vector2 newVel) 
    {
        position = newPos;
        velocity = newVel;
    }
}
