using UnityEngine;
using System.Collections;

public class ScreenshotManager : MonoBehaviour
{
    [Header("Screenshot Settings")]
    public bool enableScreenshots = true;
    public KeyCode screenshotKey = KeyCode.F12;
    public string screenshotFolder = "Screenshots";
    public bool showPreview = true;
    public float previewDuration = 3f;
    
    [Header("Resolution Settings")]
    public bool useCustomResolution = false;
    public int customWidth = 1920;
    public int customHeight = 1080;
    public bool maintainAspectRatio = true;
    public int superSize = 1;
    
    [Header("UI References")]
    public GameObject previewPanel;
    public UnityEngine.UI.Image previewImage;
    public UnityEngine.UI.Text filenameText;
    
    private string lastScreenshotPath = "";
    private Coroutine previewCoroutine;
    
    public static ScreenshotManager Instance;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Update()
    {
        if (enableScreenshots && Input.GetKeyDown(screenshotKey))
        {
            CaptureScreenshot();
        }
    }
    
    public void CaptureScreenshot()
    {
        if (!enableScreenshots) return;
        
        // Generate filename with timestamp
        string timestamp = System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        string filename = "ArcTank_" + timestamp + ".png";
        
        // Get screenshot path
        string folderPath = System.IO.Path.Combine(Application.persistentDataPath, screenshotFolder);
        if (!System.IO.Directory.Exists(folderPath))
        {
            System.IO.Directory.CreateDirectory(folderPath);
        }
        
        lastScreenshotPath = System.IO.Path.Combine(folderPath, filename);
        
        // Capture screenshot
        if (useCustomResolution)
        {
            CaptureScreenshotCustomResolution();
        }
        else
        {
            CaptureScreenshotDefault();
        }
        
        // Send analytics
        if (AnalyticsManager.Instance != null)
        {
            AnalyticsManager.Instance.SendEvent("screenshot_taken");
        }
    }
    
    void CaptureScreenshotDefault()
    {
        ScreenCapture.CaptureScreenshot(lastScreenshotPath, superSize);
        OnScreenshotCaptured(lastScreenshotPath);
    }
    
    void CaptureScreenshotCustomResolution()
    {
        // Create a render texture with custom resolution
        int width = customWidth;
        int height = customHeight;
        
        if (maintainAspectRatio)
        {
            float screenRatio = (float)Screen.width / Screen.height;
            height = Mathf.RoundToInt(width / screenRatio);
        }
        
        RenderTexture renderTexture = new RenderTexture(width, height, 24);
        Camera.main.targetTexture = renderTexture;
        RenderTexture.active = renderTexture;
        
        Camera.main.Render();
        
        Texture2D screenshot = new Texture2D(width, height, TextureFormat.RGB24, false);
        screenshot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        screenshot.Apply();
        
        Camera.main.targetTexture = null;
        RenderTexture.active = null;
        Destroy(renderTexture);
        
        // Save to file
        byte[] bytes = screenshot.EncodeToPNG();
        System.IO.File.WriteAllBytes(lastScreenshotPath, bytes);
        
        // Show preview
        OnScreenshotCaptured(lastScreenshotPath, screenshot);
        
        // Clean up
        Destroy(screenshot);
    }
    
    void OnScreenshotCaptured(string path, Texture2D texture = null)
    {
        Debug.Log("Screenshot saved to: " + path);
        
        if (NotificationManager.Instance != null)
        {
            string fileName = System.IO.Path.GetFileName(path);
            NotificationManager.Instance.ShowSuccess("Screenshot Saved", fileName);
        }
        
        // Show preview if enabled
        if (showPreview && texture != null)
        {
            ShowPreview(texture, path);
        }
        else if (showPreview)
        {
            // Load the saved screenshot
            StartCoroutine(LoadAndShowPreview(path));
        }
    }
    
    IEnumerator LoadAndShowPreview(string path)
    {
        // Load the saved screenshot
        byte[] fileData = System.IO.File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(fileData);
        
        ShowPreview(texture, path);
        
        yield return null;
    }
    
    void ShowPreview(Texture2D texture, string path)
    {
        if (previewPanel == null || previewImage == null) return;
        
        // Cancel any existing preview coroutine
        if (previewCoroutine != null)
        {
            StopCoroutine(previewCoroutine);
        }
        
        // Set preview image
        previewImage.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * 0.5f);
        previewImage.preserveAspect = true;
        
        // Set filename text
        if (filenameText != null)
        {
            filenameText.text = System.IO.Path.GetFileName(path);
        }
        
        // Show panel
        previewPanel.SetActive(true);
        
        // Hide after duration
        previewCoroutine = StartCoroutine(HidePreviewAfterDelay(previewDuration));
    }
    
    IEnumerator HidePreviewAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        HidePreview();
        previewCoroutine = null;
    }
    
    public void HidePreview()
    {
        if (previewPanel != null)
        {
            previewPanel.SetActive(false);
        }
    }
    
    public void ShareScreenshot()
    {
        if (!string.IsNullOrEmpty(lastScreenshotPath))
        {
            // In a real implementation, this would integrate with SocialSharingManager
            if (SocialSharingManager.Instance != null)
            {
                // Load texture and share
                StartCoroutine(LoadAndShareScreenshot(lastScreenshotPath));
            }
        }
    }
    
    IEnumerator LoadAndShareScreenshot(string path)
    {
        byte[] fileData = System.IO.File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(fileData);
        
        if (SocialSharingManager.Instance != null)
        {
            SocialSharingManager.Instance.ShareScreenshot(texture);
        }
        
        yield return null;
    }
    
    public void OpenScreenshotFolder()
    {
        string folderPath = System.IO.Path.Combine(Application.persistentDataPath, screenshotFolder);
        if (System.IO.Directory.Exists(folderPath))
        {
            #if UNITY_STANDALONE_WIN
            System.Diagnostics.Process.Start("explorer.exe", folderPath);
            #elif UNITY_STANDALONE_OSX
            System.Diagnostics.Process.Start("open", folderPath);
            #elif UNITY_STANDALONE_LINUX
            System.Diagnostics.Process.Start("xdg-open", folderPath);
            #endif
        }
    }
    
    public string GetLastScreenshotPath()
    {
        return lastScreenshotPath;
    }
    
    public bool IsScreenshotEnabled()
    {
        return enableScreenshots;
    }
    
    public void SetScreenshotEnabled(bool enabled)
    {
        enableScreenshots = enabled;
    }
}