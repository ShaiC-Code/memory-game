using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(SpriteRenderer), typeof(AudioSource), typeof(Light2D))]
public class ButtonScript : MonoBehaviour
{
    private LogicScript logic;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;
    private Light2D light2D;

    private int buttonIdx;

    [Header("Input")]
    [SerializeField] private KeyCode keyBind;

    [Header("Visual Components")]
    [SerializeField] private GameObject buttonFocusHighlight;
    [SerializeField] private Color buttonColor;
    [SerializeField] private int previewOrderIdx;

    [Header("Audio")]
    [SerializeField] private AudioClip soundClip;


    [Header("Settings")]
    [SerializeField] private float flashDuration = 0.1f;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        light2D = GetComponent<Light2D>();
    }

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("GameController").GetComponent<LogicScript>();
        spriteRenderer.color = buttonColor;
        audioSource.clip = soundClip;
        light2D.color = buttonColor;
    }

    void Update()
    {
        if (Input.GetKeyDown(keyBind))
        {
            Press();
        }
    }

    public void SetButton(Color btnColor, AudioClip btnSound)
    {
        buttonColor = btnColor;
        soundClip = btnSound;
        spriteRenderer.color = buttonColor;
        audioSource.clip = soundClip;
        light2D.color = buttonColor;
    }

    public void SetButtonIdx(int idx)
    {
        buttonIdx = idx;
    }

    public int GetPreviewOrderIdx()
    {
        return previewOrderIdx;
    }

    public Color GetButtonColor()
    {
        return buttonColor;
    }

    public AudioClip GetButtonSound()
    {
        return soundClip;
    }

    public void Press()
    {
        if (logic.GetPlayerTurn())
        {
            StartCoroutine(FlashRoutine(flashDuration));
            logic.CheckNote(buttonIdx);
        }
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
        Press();
    }

    public IEnumerator FlashRoutine(float flashDuration, bool playSound=true)
    {
        light2D.enabled = true;
        if (playSound)
        {
            audioSource.Play();

        }
        yield return new WaitForSeconds(flashDuration);
        light2D.enabled = false;
    }
}
