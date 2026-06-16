using System.Collections;
using System.Collections.Generic;
using System.Text;
using Unity.VisualScripting;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LogicScript : MonoBehaviour
{
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highscoreText;
    private int score = 0;
    private int highscore = 0;
    private AudioClip errorSound;
    private ButtonScript redBtn;
    private ButtonScript blueBtn;
    private ButtonScript yellowBtn;
    private ButtonScript greenBtn;
    private List<int> pattern = new();
    private float originalFlashDuration = 0.5f;
    private float flashDuration;
    private float originalPatternDelay = 0.25f;
    private float patternDelay;
    private int patternIdx;
    private bool playerTurn = false;

    void Start()
    {
        redBtn = SpawnButton(new Vector3(0f, 0.25f, 0), Quaternion.Euler(0, 0, 0), Color.red, Resources.Load<AudioClip>("Audio/note2"), 0);
        blueBtn = SpawnButton(new Vector3(0.25f, 0f, 0), Quaternion.Euler(0, 0, 270), Color.blue, Resources.Load<AudioClip>("Audio/note3"), 1);
        yellowBtn = SpawnButton(new Vector3(0f, -0.25f, 0), Quaternion.Euler(0, 0, 180), Color.yellow, Resources.Load<AudioClip>("Audio/note4"), 2);
        greenBtn = SpawnButton(new Vector3(-0.25f, 0f, 0), Quaternion.Euler(0, 0, 90), Color.green, Resources.Load<AudioClip>("Audio/note1"), 3);
        errorSound = Resources.Load<AudioClip>("Audio/note5");
        scoreText.text = score.ToString();
        highscoreText.text = highscore.ToString();
        StartCoroutine(StartPatternRoutine());
    }

    private ButtonScript SpawnButton(Vector3 position, Quaternion rotation, Color btnColor, AudioClip btnSound, int buttonIdx)
    {
        GameObject newButton = Instantiate(buttonPrefab, position, rotation);
        ButtonScript newButtonScript = newButton.GetComponent<ButtonScript>();
        newButtonScript.SetButton(btnColor, btnSound, buttonIdx);
        return newButtonScript;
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
        StartCoroutine(GameOverPatternRoutine(flashDuration));
    }

    private void AddNote()
    {
        pattern.Add(Random.Range(0, 4));
        StartCoroutine(PatternRoutine(pattern, flashDuration));
        patternIdx = 0;
    }

    public bool GetPlayerTurn()
    {
        return playerTurn;
    }

    private ButtonScript GetButtonScript(int buttonIdx)
    {
        switch (buttonIdx)
        {
            case 0:
                return redBtn;
            case 1:
                return blueBtn;
            case 2:
                return yellowBtn;
            case 3:
                return greenBtn;
            default:
                return null;
        }
    }

    private IEnumerator StartPatternRoutine()
    {
        flashDuration = originalFlashDuration;
        patternDelay = originalPatternDelay;
        float introDelay = 0.1f;
        float introDuration = flashDuration * 2;
        yield return new WaitForSeconds(patternDelay);
        StartCoroutine(redBtn.FlashRoutine(introDuration, false));
        yield return new WaitForSeconds(introDelay);
        StartCoroutine(blueBtn.FlashRoutine(introDuration, false));
        yield return new WaitForSeconds(introDelay);
        StartCoroutine(yellowBtn.FlashRoutine(introDuration, false));
        yield return new WaitForSeconds(introDelay);
        yield return StartCoroutine(greenBtn.FlashRoutine(introDuration, false));
        yield return FlashAllRoutine(flashDuration);
        AddNote();
    }
    private IEnumerator GameOverPatternRoutine(float flashDuration)
    {
        AudioClip[] originalSounds = {
            redBtn.GetButtonSound(),
            blueBtn.GetButtonSound(),
            yellowBtn.GetButtonSound(),
            greenBtn.GetButtonSound()
        };

        float gameOverDelay = 0.05f;
        redBtn.SetButton(Color.red, errorSound, redBtn.GetButtonIdx());
        blueBtn.SetButton(Color.red, errorSound, blueBtn.GetButtonIdx());
        yellowBtn.SetButton(Color.red, errorSound, yellowBtn.GetButtonIdx());
        greenBtn.SetButton(Color.red, errorSound, greenBtn.GetButtonIdx());

        yield return new WaitForSeconds(gameOverDelay);
        yield return FlashAllRoutine(flashDuration);
        yield return new WaitForSeconds(gameOverDelay);
        yield return FlashAllRoutine(flashDuration);
        yield return new WaitForSeconds(gameOverDelay);

        redBtn.SetButton(Color.red, originalSounds[0], redBtn.GetButtonIdx());
        blueBtn.SetButton(Color.blue, originalSounds[1], blueBtn.GetButtonIdx());
        yellowBtn.SetButton(Color.yellow, originalSounds[2], yellowBtn.GetButtonIdx());
        greenBtn.SetButton(Color.green, originalSounds[3], greenBtn.GetButtonIdx());
        yield return StartCoroutine(StartPatternRoutine());
    }

    private IEnumerator FlashAllRoutine(float flashDuration)
    {
        yield return new WaitForSeconds(originalPatternDelay);
        StartCoroutine(redBtn.FlashRoutine(flashDuration));
        StartCoroutine(blueBtn.FlashRoutine(flashDuration));
        StartCoroutine(yellowBtn.FlashRoutine(flashDuration));
        StartCoroutine(greenBtn.FlashRoutine(flashDuration));
        yield return new WaitForSeconds(originalPatternDelay);
    }

    private IEnumerator PatternRoutine(List<int> pattern, float flashDuration)
    {
        playerTurn = false;
        float prePatternDelay = 0.5f;
        yield return new WaitForSeconds(prePatternDelay);
        for (int i = 0; i < pattern.Count; i++)
        {
            ButtonScript buttonScript = GetButtonScript(pattern[i]);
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
        Debug.Log("Quit called — won't work in the editor!");
    }
}
