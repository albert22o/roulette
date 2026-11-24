using UnityEngine;
using UnityEngine.Playables;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CreditsPlayer : MonoBehaviour
{
    [Header("Timeline")]
    [SerializeField] private PlayableDirector director;

    [Header("Опционально")]
    [Tooltip("Объект с UI/камерой титров. Включается на время катсцены")]
    [SerializeField] private GameObject creditsRoot;

    private bool isPlaying;

    private void Awake()
    {
        if (creditsRoot != null)
            creditsRoot.SetActive(false);
    }

    private void OnEnable()
    {
        if (director != null)
            director.stopped += OnDirectorStopped;
    }

    private void OnDisable()
    {
        if (director != null)
            director.stopped -= OnDirectorStopped;
    }

    private void Update()
    {
        if (isPlaying && IsEscapePressed())
            SkipCredits();
    }

    public void PlayCreditsCutscene()
    {
        if (isPlaying || director == null)
            return;

        isPlaying = true;

        if (creditsRoot != null)
            creditsRoot.SetActive(true);

        director.time = 0;
        director.Play();
    }

    private void SkipCredits()
    {
        director.Stop();
    }

    private void OnDirectorStopped(PlayableDirector stoppedDirector)
    {
        if (!isPlaying)
            return;

        isPlaying = false;

        if (creditsRoot != null)
            creditsRoot.SetActive(false);
    }

    private bool IsEscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}