using UnityEngine;
//using UnityEngine.UI; 
// 1. CAMBIADO: Ya no usamos UnityEngine.UI, ahora usamos TMPro
using TMPro; 

public class TimerController : MonoBehaviour
{
    // Arrastra tu objeto "TimeNum" aquí en el Inspector
    //public Text timerText; 
    // Si usas TextMeshPro, cambia "Text" por "TMP_Text"
    public TMP_Text timerText; 

    // El tiempo inicial en segundos (2:00 minutos)
    public float totalTimeInSeconds = 120f;

    private float currentTime;
    private bool isTimerRunning = false;

    // Se llama al inicio
    void Start()
    {
        // Al empezar, reinicia el reloj a su estado inicial
        ResetTimerToDefault();
    }

    // Se llama en cada frame
    void Update()
    {
        // Si el reloj no está corriendo, no hagas nada
        if (!isTimerRunning)
        {
            return;
        }

        // Si está corriendo, resta el tiempo
        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
        }
        else
        {
            // El tiempo llegó a cero
            currentTime = 0;
            isTimerRunning = false;
            Debug.Log("¡Se acabó el tiempo!");
            // Aquí podrías poner lógica de "Juego Terminado"
        }

        // Actualiza el texto en la pantalla
        UpdateTimerDisplay(currentTime);
    }

    // --- Esta es la función CLAVE que llamarán tus botones ---
    public void StartOrResetTimer()
    {
        // Reinicia la cuenta a 2 minutos
        currentTime = totalTimeInSeconds;
        // Activa el reloj
        isTimerRunning = true;
        // Actualiza la pantalla inmediatamente
        UpdateTimerDisplay(currentTime);
    }

    // Función para mostrar el tiempo en formato M:SS
    void UpdateTimerDisplay(float timeToDisplay)
    {
        if (timeToDisplay < 0)
        {
            timeToDisplay = 0;
        }

        // Calcula minutos y segundos
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);

        // Formatea el string como "Reloj: M:SS"
        timerText.text = string.Format("Reloj: {0:0}:{1:00}", minutes, seconds);
    }
 
    // Función para reiniciar el temporizador a su valor por defecto
    void ResetTimerToDefault()
    {
        currentTime = totalTimeInSeconds;
        isTimerRunning = false;
        UpdateTimerDisplay(currentTime);
    }
}