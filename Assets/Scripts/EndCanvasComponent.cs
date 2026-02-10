using System.Collections;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndCanvasComponent : MonoBehaviour
{
    [SerializeField]
    GameObject EndingText, ReplayButton, QuitButton;

    GameObject InteractCanvas;

    private void Start()
    {
        ReplayButton.GetComponent<Button>().onClick.AddListener(Reload);
        QuitButton.GetComponent<Button>().onClick.AddListener(AppQuit);
        InteractCanvas = GameObject.Find("HUD");
    }

    public void AppQuit()
    {
        Application.Quit();
    }

    public void Reload()
    {
        SceneManager.LoadScene("OutdoorsScene");
    }

    public void ToFinish(bool win)
    {
        string nextText = win ? "You Win" : "You Lose";
        EndingText.GetComponent<TMP_Text>().text = nextText;
        StartCoroutine(StopTime());
    }

    IEnumerator StopTime()
    {
        yield return new WaitForSeconds(1.0f);
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0.0f;
        InteractCanvas.SetActive(false);
    }
}
