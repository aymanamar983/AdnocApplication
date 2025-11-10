using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class IdleScreenVideo : MonoBehaviour
{
    [Header("Idle Settings")]
    public float idleTimeBeforeVideo = 20f; // Seconds before idle video plays
    public GameObject idleScreenPanel; // Panel containing the idle video
    public VideoPlayer idleVideoPlayer;
    public CanvasGroup idleCanvasGroup;

    [Header("Animation")]
    public float fadeDuration = 1f;
    public AnimationCurve fadeCurve = null;

    [Header("Input Detection")]
    [Tooltip("Detect touch input to exit idle")]
    public bool detectTouchInput = true;

    [Tooltip("Detect mouse CLICKS only (not movement/hover)")]
    public bool detectMouseClickOnly = true;

    [Tooltip("Detect keyboard input to exit idle")]
    public bool detectKeyboardInput = true;

    [Header("References")]
    [Tooltip("Reference to PageSwitcherSimple script")]
    public PageSwitcherSimple pageSwitcher;

    [Tooltip("Only work on this page index (0 = first page)")]
    public int targetPageIndex = 0;

    private float idleTimer = 0f;
    private bool isIdleActive = false;
    private bool isFading = false;
    private int lastPageIndex = -1;

    void Awake()
    {
        if (fadeCurve == null || fadeCurve.keys.Length == 0)
            fadeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        if (!idleCanvasGroup && idleScreenPanel)
            idleCanvasGroup = idleScreenPanel.GetComponent<CanvasGroup>();

        if (!idleVideoPlayer && idleScreenPanel)
            idleVideoPlayer = idleScreenPanel.GetComponentInChildren<VideoPlayer>();

        if (!pageSwitcher)
            pageSwitcher = FindObjectOfType<PageSwitcherSimple>();
    }

    void Start()
    {
        if (idleScreenPanel)
            idleScreenPanel.SetActive(false);

        if (idleCanvasGroup)
            idleCanvasGroup.alpha = 0f;

        Debug.Log($"✓ IdleScreenVideo initialized - will activate on Page {targetPageIndex}");
    }

    void Update()
    {
        // Check if PageSwitcher exists
        if (!pageSwitcher) return;

        int currentPage = pageSwitcher.GetCurrentPage();
        bool isPageSwitching = pageSwitcher.IsSwitching();

        // MODIFIED: Only work on target page (default page 0)
        if (currentPage != targetPageIndex)
        {
            // Not on target page - disable idle functionality
            if (lastPageIndex != currentPage)
            {
                // Page changed away from target
                Debug.Log($"📄 Switched away from Page {targetPageIndex} (now on Page {currentPage}) - disabling idle screen");

                // Reset idle and exit if active
                idleTimer = 0f;
                if (isIdleActive)
                {
                    ExitIdleScreen();
                }

                lastPageIndex = currentPage;
            }
            return;
        }

        // NOW ON TARGET PAGE (page 0)
        if (lastPageIndex != currentPage)
        {
            // Just switched to target page
            Debug.Log($"✓ Switched to Page {targetPageIndex} - idle screen ACTIVE");
            idleTimer = 0f; // Reset timer when entering page
            lastPageIndex = currentPage;
        }

        // Don't process input while page is switching
        if (isPageSwitching) return;

        // Check for user interaction (only when on page 0)
        if (IsUserInteracting())
        {
            // Reset idle timer
            idleTimer = 0f;

            // Exit idle if currently active
            if (isIdleActive)
            {
                ExitIdleScreen();
            }
        }
        else
        {
            // Increment idle timer (only on page 0)
            idleTimer += Time.deltaTime;

            // Enter idle if timer exceeds threshold (only on page 0)
            if (idleTimer >= idleTimeBeforeVideo && !isIdleActive)
            {
                EnterIdleScreen();
            }
        }
    }

    /// <summary>
    /// Check if user is interacting with the screen
    /// MODIFIED: Only detects CLICKS, not mouse hover/movement
    /// </summary>
    private bool IsUserInteracting()
    {
        // Touch input detection
        if (detectTouchInput && Input.touchCount > 0)
        {
            Debug.Log("📱 Touch detected - resetting idle timer (Page 0)");
            return true;
        }

        // Mouse CLICK ONLY detection (no hover/movement)
        if (detectMouseClickOnly)
        {
            if (Input.GetMouseButtonDown(0)) // Left click
            {
                Debug.Log("🖱 Left click detected - resetting idle timer (Page 0)");
                return true;
            }

            if (Input.GetMouseButtonDown(1)) // Right click
            {
                Debug.Log("🖱 Right click detected - resetting idle timer (Page 0)");
                return true;
            }

            if (Input.GetMouseButtonDown(2)) // Middle click
            {
                Debug.Log("🖱 Middle click detected - resetting idle timer (Page 0)");
                return true;
            }
        }

        // Keyboard input detection
        if (detectKeyboardInput && Input.anyKeyDown)
        {
            Debug.Log("⌨ Keyboard input detected - resetting idle timer (Page 0)");
            return true;
        }

        return false;
    }

    /// <summary>
    /// Enter idle screen with fade-in animation
    /// </summary>
    private void EnterIdleScreen()
    {
        if (isFading) return;

        Debug.Log($"⏸ Entering Idle Screen on Page {targetPageIndex}");
        isIdleActive = true;

        StartCoroutine(FadeIdleScreen(0f, 1f, fadeDuration));
    }

    /// <summary>
    /// Exit idle screen with fade-out animation
    /// </summary>
    private void ExitIdleScreen()
    {
        if (isFading) return;

        Debug.Log($"▶ Exiting Idle Screen on Page {targetPageIndex}");
        isIdleActive = false;

        StartCoroutine(FadeIdleScreen(1f, 0f, fadeDuration));
    }

    /// <summary>
    /// Fade the idle screen in/out
    /// </summary>
    private IEnumerator FadeIdleScreen(float startAlpha, float targetAlpha, float duration)
    {
        isFading = true;

        // If fading in, activate idle screen and play video
        if (targetAlpha > startAlpha)
        {
            if (idleScreenPanel)
                idleScreenPanel.SetActive(true);

            if (idleVideoPlayer && idleVideoPlayer.clip)
            {
                idleVideoPlayer.Stop();
                idleVideoPlayer.Play();
                Debug.Log($"▶ Playing idle video: {idleVideoPlayer.clip.name}");
            }
        }

        float t = 0f;
        float dur = Mathf.Max(0.0001f, duration);

        while (t < 1f)
        {
            t += Time.deltaTime / dur;
            float e = fadeCurve.Evaluate(Mathf.Clamp01(t));

            if (idleCanvasGroup)
                idleCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, e);

            yield return null;
        }

        if (idleCanvasGroup)
            idleCanvasGroup.alpha = targetAlpha;

        // If fading out, deactivate idle screen and stop video
        if (targetAlpha < startAlpha)
        {
            if (idleVideoPlayer && idleVideoPlayer.isPlaying)
            {
                idleVideoPlayer.Stop();
                Debug.Log("⊗ Stopped idle video");
            }

            if (idleScreenPanel)
                idleScreenPanel.SetActive(false);
        }

        isFading = false;
    }

    /// <summary>
    /// Manually trigger idle screen (for testing)
    /// </summary>
    public void ManuallyEnterIdle()
    {
        if (pageSwitcher && pageSwitcher.GetCurrentPage() == targetPageIndex)
            idleTimer = idleTimeBeforeVideo;
    }

    /// <summary>
    /// Manually exit idle screen
    /// </summary>
    public void ManuallyExitIdle()
    {
        idleTimer = 0f;
        if (isIdleActive)
            ExitIdleScreen();
    }

    /// <summary>
    /// Get current idle time
    /// </summary>
    public float GetIdleTime()
    {
        return idleTimer;
    }

    /// <summary>
    /// Check if currently in idle state
    /// </summary>
    public bool IsIdle()
    {
        return isIdleActive;
    }

    /// <summary>
    /// Set idle trigger time (in seconds)
    /// </summary>
    public void SetIdleTime(float seconds)
    {
        idleTimeBeforeVideo = Mathf.Max(1f, seconds);
    }

    /// <summary>
    /// Set which page to activate idle screen on
    /// </summary>
    public void SetTargetPage(int pageIndex)
    {
        targetPageIndex = Mathf.Max(0, pageIndex);
        Debug.Log($"Idle screen target page changed to: {targetPageIndex}");
    }
}
