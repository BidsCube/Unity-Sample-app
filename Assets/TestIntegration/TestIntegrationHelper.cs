using UnityEngine;
using UnityEngine.InputSystem;
using BidscubeSDK;

/// <summary>
/// Helper script to test Bidscube SDK integration
/// Attach this to a GameObject in your scene to test the SDK
/// </summary>
public class TestIntegrationHelper : MonoBehaviour
{
    [Header("Auto Test Settings")]
    [Tooltip("Automatically test ads when scene starts")]
    public bool autoTestOnStart = false;

    [Tooltip("Delay before auto-testing (seconds)")]
    public float autoTestDelay = 2f;

    [Tooltip("Which ad type to test automatically")]
    public AdTestType autoTestType = AdTestType.ImageAd;

    public enum AdTestType
    {
        ImageAd,
        VideoAd,
        HeaderBanner
    }

    private TestIntegration _testIntegration;

    void Start()
    {
        // Find or get the TestIntegration component
        _testIntegration = FindFirstObjectByType<TestIntegration>();

        if (_testIntegration == null)
        {
            Debug.LogError("[Test Helper] test_integration component not found! Please attach test_integration.cs to a GameObject in the scene.");
            return;
        }

        if (autoTestOnStart)
        {
            Invoke(nameof(RunAutoTest), autoTestDelay);
        }
    }

    void Update()
    {
        // Keyboard shortcuts for quick testing using new Input System
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.digit1Key.wasPressedThisFrame)
            {
                Debug.Log("[Test Helper] Keyboard shortcut: Testing Image Ad");
                TestImageAd();
            }
            else if (keyboard.digit2Key.wasPressedThisFrame)
            {
                Debug.Log("[Test Helper] Keyboard shortcut: Testing Video Ad");
                TestVideoAd();
            }
            else if (keyboard.digit3Key.wasPressedThisFrame)
            {
                Debug.Log("[Test Helper] Keyboard shortcut: Testing Header Banner");
                TestHeaderBanner();
            }
            else if (keyboard.digit0Key.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame)
            {
                Debug.Log("[Test Helper] Keyboard shortcut: Clearing all ads");
                ClearAllAds();
            }
        }
    }

    private void RunAutoTest()
    {
        Debug.Log($"[Test Helper] Running auto-test: {autoTestType}");

        switch (autoTestType)
        {
            case AdTestType.ImageAd:
                TestImageAd();
                break;
            case AdTestType.VideoAd:
                TestVideoAd();
                break;
            case AdTestType.HeaderBanner:
                TestHeaderBanner();
                break;
        }
    }

    // Public methods that can be called from UI buttons or other scripts
    public void TestImageAd()
    {
        if (_testIntegration != null)
        {
            _testIntegration.ShowImageAd();
        }
        else
        {
            Debug.LogError("[Test Helper] test_integration component not found!");
        }
    }

    public void TestVideoAd()
    {
        if (_testIntegration != null)
        {
            _testIntegration.ShowVideoAd();
        }
        else
        {
            Debug.LogError("[Test Helper] test_integration component not found!");
        }
    }

    public void TestHeaderBanner()
    {
        if (_testIntegration != null)
        {
            _testIntegration.ShowHeaderBanner();
        }
        else
        {
            Debug.LogError("[Test Helper] test_integration component not found!");
        }
    }

    public void ClearAllAds()
    {
        if (_testIntegration != null)
        {
            _testIntegration.ClearAllAds();
        }
        else
        {
            // If TestIntegration not found, try to clear directly from SDK
            if (BidscubeSDK.BidscubeSDK.IsInitialized())
            {
                Debug.Log("[Test Helper] Clearing all ads directly from SDK...");
                BidscubeSDK.BidscubeSDK.ClearAllAds();
            }
            else
            {
                Debug.LogError("[Test Helper] Cannot clear ads: SDK not initialized!");
            }
        }
    }

    void OnGUI()
    {
        // Simple on-screen buttons for testing
        GUILayout.BeginArea(new Rect(10, 10, 300, 250));
        GUILayout.Label("Bidscube SDK Test Controls", GUI.skin.box);

        if (GUILayout.Button("Test Image Ad (1)"))
        {
            TestImageAd();
        }

        if (GUILayout.Button("Test Video Ad (2)"))
        {
            TestVideoAd();
        }

        if (GUILayout.Button("Test Header Banner (3)"))
        {
            TestHeaderBanner();
        }

        GUILayout.Space(10);

        // Clear ads button with different color
        GUI.backgroundColor = Color.red;
        if (GUILayout.Button("Clear All Ads (0 or ESC)"))
        {
            ClearAllAds();
        }
        GUI.backgroundColor = Color.white;

        GUILayout.Space(5);
        GUILayout.Label("Press 1, 2, 3 on keyboard", GUI.skin.label);
        GUILayout.Label("Press 0 or ESC to clear ads", GUI.skin.label);
        GUILayout.EndArea();
    }
}

