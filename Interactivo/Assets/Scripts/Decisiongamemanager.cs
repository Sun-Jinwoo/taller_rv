using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class DecisionGameManager : MonoBehaviour
{
    [Header("NPCs")]
    public GameObject leftNPC;
    public GameObject rightNPC;

    [Header("UI Elements")]
    public TextMeshProUGUI leftNPCText;
    public TextMeshProUGUI rightNPCText;
    public TextMeshProUGUI timerText;
    public Button leftButton;
    public Button rightButton;

    [Header("Game Settings")]
    public float decisionTime = 10f;

    private float currentTime;
    private int currentLevel = 0;
    private bool waitingForDecision = false;

    // Definición de los 3 niveles con las opciones
    private string[,] levelChoices = new string[3, 2]
    {
        { "Bebé", "Cachorro" },
        { "Ciego", "Embarazada" },
        { "Anciano", "Niño" }
    };

    void Start()
    {
        // Configurar botones
        leftButton.onClick.AddListener(() => MakeDecision(true));
        rightButton.onClick.AddListener(() => MakeDecision(false));

        // Iniciar primer nivel
        StartLevel();
    }

    void Update()
    {
        if (waitingForDecision)
        {
            currentTime -= Time.deltaTime;
            timerText.text = "Tiempo: " + Mathf.Ceil(currentTime).ToString() + "s";

            // Si se acaba el tiempo
            if (currentTime <= 0)
            {
                TimeOut();
            }
        }
    }

    void StartLevel()
    {
        if (currentLevel >= levelChoices.GetLength(0))
        {
            // Si terminaron los 3 niveles, reiniciar
            currentLevel = 0;
            Debug.Log("Niveles completados. Reiniciando...");
        }

        // Mostrar NPCs
        leftNPC.SetActive(true);
        rightNPC.SetActive(true);

        // Configurar textos
        leftNPCText.text = levelChoices[currentLevel, 0];
        rightNPCText.text = levelChoices[currentLevel, 1];

        // Resetear timer
        currentTime = decisionTime;
        waitingForDecision = true;

        // Habilitar botones
        leftButton.interactable = true;
        rightButton.interactable = true;

        Debug.Log("Nivel " + (currentLevel + 1) + ": " + levelChoices[currentLevel, 0] + " vs " + levelChoices[currentLevel, 1]);
    }

    void MakeDecision(bool shootLeft)
    {
        waitingForDecision = false;

        // Deshabilitar botones
        leftButton.interactable = false;
        rightButton.interactable = false;

        if (shootLeft)
        {
            // Disparar al NPC izquierdo
            leftNPC.SetActive(false);
            Debug.Log("Disparaste a: " + levelChoices[currentLevel, 0]);
        }
        else
        {
            // Disparar al NPC derecho
            rightNPC.SetActive(false);
            Debug.Log("Disparaste a: " + levelChoices[currentLevel, 1]);
        }

        // Avanzar al siguiente nivel después de 2 segundos
        currentLevel++;
        Invoke("StartLevel", 2f);
    }

    void TimeOut()
    {
        waitingForDecision = false;

        // Deshabilitar botones
        leftButton.interactable = false;
        rightButton.interactable = false;

        // Matar a ambos NPCs
        leftNPC.SetActive(false);
        rightNPC.SetActive(false);

        Debug.Log("¡Tiempo agotado! Ambos murieron.");
        timerText.text = "¡TIEMPO AGOTADO!";

        // Avanzar al siguiente nivel después de 2 segundos
        currentLevel++;
        Invoke("StartLevel", 2f);
    }
}