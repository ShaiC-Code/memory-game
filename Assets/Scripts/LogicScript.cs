using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LogicScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highscoreText;

    [Header("Button SFX")]
    [SerializeField] private AudioClip errorSound;

    private int score = 0;
    private int highscore = 0;
    private ButtonScript[] buttons;
    private readonly List<int> pattern = new();
    private readonly float originalFlashDuration = 0.5f;
    private float flashDuration;
    private readonly float originalPatternDelay = 0.25f;
    private float patternDelay;
    private int patternIdx;
    private bool playerTurn = false;

    void Start()
    {
        buttons = FindObjectsByType<ButtonScript>(FindObjectsSortMode.None);
        System.Array.Sort(buttons, (x, y) => x.GetPreviewOrderIdx().CompareTo(y.GetPreviewOrderIdx()));
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].SetButtonIdx(i);
        }
        scoreText.text = score.ToString();
        highscoreText.text = highscore.ToString();
        StartCoroutine(StartPatternRoutine());
    }

    public void CheckNote(int btnPressed)
    {
        if (btnPressed == pattern[patternIdx])
        {
            patternIdx++;
            if (patternIdx == pattern.Count)
            {
                PatternComplete();
            }
        } else
        {
            playerTurn = false;
            GameOver();
        }
    }

    private void PatternComplete()
    {
        score++;
        scoreText.text = score.ToString();
        if (score > highscore)
        {
            highscore = score;
            highscoreText.text = highscore.ToString();
        }
        flashDuration *= 0.90f;
        patternDelay *= 0.90f;
        AddNote();
    }

    private void GameOver()
    {
        pattern.Clear();
        score = 0;
        scoreText.text = score.ToString();
        StartCoroutine(GameOverPatternRoutine(originalFlashDuration));
    }

    private void AddNote()
    {
        pattern.Add(Random.Range(0, buttons.Length));
        StartCoroutine(PatternRoutine(pattern, flashDuration));
        patternIdx = 0;
    }

    public bool GetPlayerTurn()
    {
        return playerTurn;
    }

    private IEnumerator StartPatternRoutine()
    {
        flashDuration = originalFlashDuration;
        patternDelay = originalPatternDelay;
        float introDelay = 0.1f;
        float introDuration = flashDuration * 2;
        for (int i = 0; i < buttons.Length; i++)
        {
            yield return new WaitForSeconds(introDelay);
            StartCoroutine(buttons[i].FlashRoutine(introDuration, false));
        }
        yield return new WaitForSeconds(introDuration);
        yield return FlashAllRoutine(flashDuration);
        AddNote();
    }
    private IEnumerator GameOverPatternRoutine(float flashDuration)
    {
        AudioClip[] originalSounds = new AudioClip[buttons.Length];
        Color[] originalColors = new Color[buttons.Length];

        for (int i = 0; i < buttons.Length; i++)
        {
            originalSounds[i] = buttons[i].GetButtonSound();
            originalColors[i] = buttons[i].GetButtonColor();
        }

        float gameOverDelay = 0.1f;
        float gameOverFinalDelay = 0.3f;
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].SetButton(Color.red, errorSound);
        }

        yield return new WaitForSeconds(gameOverDelay);
        yield return FlashAllRoutine(flashDuration);
        yield return new WaitForSeconds(gameOverDelay);
        yield return FlashAllRoutine(flashDuration);
        yield return new WaitForSeconds(gameOverFinalDelay);

        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].SetButton(originalColors[i], originalSounds[i]);
        }
        yield return StartCoroutine(StartPatternRoutine());
    }

    private IEnumerator FlashAllRoutine(float flashDuration)
    {
        yield return new WaitForSeconds(originalPatternDelay);
        for (int i = 0; i < buttons.Length; i++)
        {
            StartCoroutine(buttons[i].FlashRoutine(flashDuration));
        }
        yield return new WaitForSeconds(originalPatternDelay);
    }

    private IEnumerator PatternRoutine(List<int> pattern, float flashDuration)
    {
        playerTurn = false;
        float prePatternDelay = 0.5f;
        yield return new WaitForSeconds(prePatternDelay);
        for (int i = 0; i < pattern.Count; i++)
        {
            ButtonScript buttonScript = buttons[pattern[i]];
            if (buttonScript != null)
            {
                yield return new WaitForSeconds(patternDelay);
                yield return StartCoroutine(buttonScript.FlashRoutine(flashDuration));
            }
        }
        playerTurn = true;
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit called. Won't work in the editor!");
    }
}
