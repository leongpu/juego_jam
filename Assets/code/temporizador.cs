using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    [Header("Tiempo inicial en segundos")]
    public float startTime = 30f;

    [Header("TextMeshPro del temporizador")]
    public TMP_Text timerText; // Arrastra aquí tu TextMeshPro desde el Inspector

    [Header("Escena a cargar al terminar")]
    public int sceneToLoad = 2;

    public float currentTime;
    public void AddTime(float extra)
{
    currentTime += extra;
}

    private void Start()
    {
        currentTime = startTime;
        UpdateTimerText();
    }

    private void Update()
    {
        currentTime -= Time.deltaTime; // Restamos tiempo real
        if (currentTime <= 0)
        {
            currentTime = 0;
            UpdateTimerText();
            SceneManager.LoadScene(sceneToLoad); // Cambiamos a la escena 2
        }
        else
        {
            UpdateTimerText();
        }
    }

    void UpdateTimerText()
    {
        // Mostramos segundos completos
        timerText.text = Mathf.Ceil(currentTime).ToString() + "s";
    }
}
