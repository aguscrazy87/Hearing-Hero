using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SequenceGameManager : MonoBehaviour
{
    public ArrowVisual upArrow, downArrow, leftArrow, rightArrow;
    public TMP_Text infoText;

    // 🎵 Sonidos direccionales
    public AudioSource upSound;
    public AudioSource downSound;
    public AudioSource leftSound;
    public AudioSource rightSound;

    private Dictionary<int, ArrowVisual> arrowVisuals;
    private List<int> sequence = new List<int>();
    private int currentInputIndex = 0;
    private bool waitingForPlayerInput = false;
    private bool gameStarted = false;

    void Start()
    {
        arrowVisuals = new Dictionary<int, ArrowVisual>
        {
            { 0, upArrow },
            { 1, downArrow },
            { 2, leftArrow },
            { 3, rightArrow }
        };

        infoText.text = "Presiona cualquier tecla para comenzar";
    }

    void Update()
    {
        if (!gameStarted && Input.anyKeyDown)
        {
            StartGame();
            return;
        }

        if (!waitingForPlayerInput) return;

        if (Input.GetKeyDown(KeyCode.UpArrow)) HandlePlayerInput(0);
        else if (Input.GetKeyDown(KeyCode.DownArrow)) HandlePlayerInput(1);
        else if (Input.GetKeyDown(KeyCode.LeftArrow)) HandlePlayerInput(2);
        else if (Input.GetKeyDown(KeyCode.RightArrow)) HandlePlayerInput(3);
    }

    void StartGame()
    {
        gameStarted = true;
        sequence.Clear();
        currentInputIndex = 0;
        infoText.text = "Observa la secuencia";
        AddToSequence();
        StartCoroutine(PlaySequence());
    }

    void AddToSequence()
    {
        int next = Random.Range(0, 4);
        sequence.Add(next);
    }

    IEnumerator PlaySequence()
    {
        waitingForPlayerInput = false;
        yield return new WaitForSeconds(1f);

        foreach (int key in sequence)
        {
            HighlightArrow(key);
            yield return new WaitForSeconds(0.5f);
        }

        currentInputIndex = 0;
        waitingForPlayerInput = true;
        infoText.text = "Repite la secuencia";
    }

    void HighlightArrow(int key)
    {
        if (arrowVisuals.TryGetValue(key, out ArrowVisual arrow))
        {
            arrow.Highlight();

            // Reproducir sonido según la dirección
            switch (key)
            {
                case 0: if (upSound) upSound.Play(); break;
                case 1: if (downSound) downSound.Play(); break;
                case 2: if (leftSound) leftSound.Play(); break;
                case 3: if (rightSound) rightSound.Play(); break;
            }
        }
    }

    void HandlePlayerInput(int key)
    {
        if (key == sequence[currentInputIndex])
        {
            HighlightArrow(key);
            currentInputIndex++;

            if (currentInputIndex >= sequence.Count)
            {
                waitingForPlayerInput = false;
                infoText.text = "Correcto";
                AddToSequence();
                StartCoroutine(NextRound());
            }
        }
        else
        {
            infoText.text = "Fallaste, presiona cualquier tecla para reiniciar.";
            gameStarted = false;
        }
    }

    IEnumerator NextRound()
    {
        yield return new WaitForSeconds(1.5f);
        infoText.text = "Observa la secuencia";
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(PlaySequence());
    }
}


