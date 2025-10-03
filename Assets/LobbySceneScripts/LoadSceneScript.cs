using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LoadSceneScript : MonoBehaviour{
    public AudioSource audioSource;
    public AudioClip buttonPressSound;
    public float countdownTime = 3f;

    [Header("Referències UI")]
    public TMP_Text countdownText; // Assigna el TextMeshPro des de l'inspector

    private bool isCountingDown = false;

    // Aquest mètode s'ha de cridar quan el botó és activat
    public void OnButtonPressed()
    {
        audioSource.PlayOneShot(buttonPressSound);
        if (!isCountingDown)
        {
            StartCoroutine(CountdownAndLoadScene());
        }
    }

    private IEnumerator CountdownAndLoadScene()
    {
        isCountingDown = true;
        float timeLeft = countdownTime;

        while (timeLeft > 0)
        {
            countdownText.text = Mathf.Ceil(timeLeft).ToString();
            yield return new WaitForSeconds(1f);
            timeLeft -= 1f;
        }

        countdownText.text = "0";
        SceneManager.LoadScene(1);
    }
}
