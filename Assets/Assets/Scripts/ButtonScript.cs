using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering.Universal;

public class ButtonScript : MonoBehaviour
{
    private GameObject controller;
    private Color buttonColor;
    private AudioClip soundClip;
    private int buttonIdx;

    [Header("Visual Components")]
    [SerializeField] private SpriteRenderer buttonSpriteRenderer;
    [SerializeField] private Light2D buttonLight;
    [SerializeField] private GameObject buttonFocusHighlight;

    [Header("Audio")]
    [SerializeField] private AudioSource buttonSound;

    [Header("Settings")]
    [SerializeField] private float flashDuration = 0.1f;

    void Start()
    {
        controller = GameObject.FindGameObjectWithTag("GameController");
    }

    public void SetButton(Color btnColor, AudioClip btnSound, int idx)
    {
        buttonColor = btnColor;
        soundClip = btnSound;
        buttonSpriteRenderer.color = buttonColor;
        buttonLight.color = buttonColor;
        buttonSound.clip = soundClip;
        buttonIdx = idx;
    }

    public Color GetButtonColor()
    {
        return buttonColor;
    }

    public AudioClip GetButtonSound()
    {
        return soundClip;
    }

    public int GetButtonIdx()
    {
        return buttonIdx;
    }

    void OnMouseEnter()
    {
        buttonFocusHighlight.SetActive(true);
    }

    void OnMouseExit()
    {
        buttonFocusHighlight.SetActive(false);
    }

    void OnMouseDown()
    {
        if (controller.GetComponent<LogicScript>().GetPlayerTurn())
        {
            if (Input.GetMouseButtonDown(0))
            {
                StartCoroutine(FlashRoutine(flashDuration));
                controller.GetComponent<LogicScript>().CheckNote(buttonIdx);
            }
        }
    }

    public IEnumerator FlashRoutine(float flashDuration, bool playSound=true)
    {
        buttonLight.enabled = true;
        if (playSound)
        {
            buttonSound.Play();

        }
        yield return new WaitForSeconds(flashDuration);
        buttonLight.enabled = false;
    }
}
