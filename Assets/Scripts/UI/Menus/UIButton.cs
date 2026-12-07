using UnityEngine;
using UnityEngine.SceneManagement;


public class UIButton : MonoBehaviour
{
    [Header ("Sound")]
    public AudioSource audioSource;
    public AudioClip skeleton;
    public GameObject picture;

    public void Start()
    {
        if (picture != null)
            picture.SetActive(false);
        
    }
   
    public void OnPlayAgainButtonClicked()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f;
        
    }

    public void OnMainMenuButton()
    {
    SceneManager.LoadSceneAsync("MainMenu");    
    }

    public void Play()
    {
        SceneManager.LoadSceneAsync("CastleGate");
        Time.timeScale = 1f;
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Quit");
    }

    public void PlaySound()
    {
        audioSource.PlayOneShot(skeleton);
        picture.SetActive(true);
    }
}
