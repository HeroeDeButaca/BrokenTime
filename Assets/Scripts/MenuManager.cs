using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup menuCanvas, creditsCanvas;
    void Start()
    {
        MenuCanvasControl(true);
        CreditsCanvasControl(false);
    }

    public void MenuCanvasControl(bool activate)
    {
        menuCanvas.alpha = activate ? 1 : 0;
        menuCanvas.blocksRaycasts = activate;
    }

    public void CreditsCanvasControl(bool activate)
    {
        creditsCanvas.alpha = activate ? 1 : 0;
        creditsCanvas.blocksRaycasts = activate;
    }

    public void CloseGame()
    {
        Application.Quit();
    }

    public void Level1()
    {
        SceneManager.LoadScene(1);
    }

    public void LoadPage(string url)
    {
        Application.OpenURL(url);
    }
}
