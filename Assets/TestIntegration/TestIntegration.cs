using UnityEngine;
using BidscubeSDK;

public class TestIntegration : MonoBehaviour, IAdCallback
{
    [Header("Bidscube test placement IDs")]
    public string imagePlacementId = "your_image_placement_id";
    public string videoPlacementId = "your_video_placement_id";
    public string headerBannerPlacementId = "your_banner_placement_id";

    [Header("Bidscube SDK config")]
    public bool enableLogging = true;
    public bool enableDebugMode = true;
    public int defaultAdTimeoutMs = 30000;
    public AdPosition defaultAdPosition = AdPosition.Header;

    void Start()
    {
        if (!BidscubeSDK.BidscubeSDK.IsInitialized())
        {
            Debug.Log("[Bidscube Test] Initializing SDK...");

            var config = new SDKConfig.Builder()
                .EnableLogging(enableLogging)
                .EnableDebugMode(enableDebugMode)
                .DefaultAdTimeout(defaultAdTimeoutMs)
                .DefaultAdPosition(defaultAdPosition)
                .Build();

            BidscubeSDK.BidscubeSDK.Initialize(config);
        }
        else
        {
            Debug.Log("[Bidscube Test] SDK already initialized.");
        }
    }

    // --- Public test methods you can wire to UI buttons ---

    public void ShowImageAd()
    {
        if (!BidscubeSDK.BidscubeSDK.IsInitialized())
        {
            Debug.LogError("[Bidscube Test] Cannot show image ad: SDK not initialized!");
            return;
        }

        Debug.Log($"[Bidscube Test] Requesting image ad for placement: {imagePlacementId}");
        BidscubeSDK.BidscubeSDK.ShowImageAd(imagePlacementId, this);
    }

    public void ShowVideoAd()
    {
        if (!BidscubeSDK.BidscubeSDK.IsInitialized())
        {
            Debug.LogError("[Bidscube Test] Cannot show video ad: SDK not initialized!");
            return;
        }

        Debug.Log($"[Bidscube Test] Requesting video ad for placement: {videoPlacementId}");
        BidscubeSDK.BidscubeSDK.ShowVideoAd(videoPlacementId, this);
    }

    public void ShowHeaderBanner()
    {
        if (!BidscubeSDK.BidscubeSDK.IsInitialized())
        {
            Debug.LogError("[Bidscube Test] Cannot show header banner: SDK not initialized!");
            return;
        }

        Debug.Log($"[Bidscube Test] Requesting header banner for placement: {headerBannerPlacementId}");
        BidscubeSDK.BidscubeSDK.ShowHeaderBanner(headerBannerPlacementId, this);
    }

    public void ClearAllAds()
    {
        if (!BidscubeSDK.BidscubeSDK.IsInitialized())
        {
            Debug.LogWarning("[Bidscube Test] Cannot clear ads: SDK not initialized!");
            return;
        }

        Debug.Log("[Bidscube Test] Clearing all ads...");
        BidscubeSDK.BidscubeSDK.ClearAllAds();
        Debug.Log("[Bidscube Test] All ads cleared.");
    }

    private void OnDestroy()
    {
        Debug.Log("[Bidscube Test] Cleaning up Bidscube SDK...");
        BidscubeSDK.BidscubeSDK.Cleanup();
    }

    // --- IAdCallback implementation (all logging for verification) ---

    public void OnAdLoading(string placementId)
    {
        Debug.Log($"[Bidscube Test][Callback] OnAdLoading: {placementId}");
    }

    public void OnAdLoaded(string placementId)
    {
        Debug.Log($"[Bidscube Test][Callback] OnAdLoaded: {placementId}");
    }

    public void OnAdDisplayed(string placementId)
    {
        Debug.Log($"[Bidscube Test][Callback] OnAdDisplayed: {placementId}");
    }

    public void OnAdClicked(string placementId)
    {
        Debug.Log($"[Bidscube Test][Callback] OnAdClicked: {placementId}");
    }

    public void OnAdClosed(string placementId)
    {
        Debug.Log($"[Bidscube Test][Callback] OnAdClosed: {placementId}");
    }

    public void OnAdFailed(string placementId, int errorCode, string errorMessage)
    {
        Debug.LogError($"[Bidscube Test][Callback] OnAdFailed (placement={placementId}, code={errorCode}): {errorMessage}");

        // Optional: branch on known error codes from the guide
        switch (errorCode)
        {
            case ErrorCodes.InvalidURL:
                Debug.LogError("[Bidscube Test] Invalid URL");
                break;
            case ErrorCodes.NetworkError:
                Debug.LogError("[Bidscube Test] Network error");
                break;
            case ErrorCodes.TimeoutError:
                Debug.LogError("[Bidscube Test] Request timeout");
                break;
            default:
                Debug.LogError($"[Bidscube Test] Unknown error code: {errorCode}");
                break;
        }
    }

    public void OnVideoAdStarted(string placementId)
    {
        Debug.Log($"[Bidscube Test][Callback] OnVideoAdStarted: {placementId}");
    }

    public void OnVideoAdCompleted(string placementId)
    {
        Debug.Log($"[Bidscube Test][Callback] OnVideoAdCompleted: {placementId}");
    }

    public void OnVideoAdSkipped(string placementId)
    {
        Debug.Log($"[Bidscube Test][Callback] OnVideoAdSkipped: {placementId}");
    }

    public void OnVideoAdSkippable(string placementId)
    {
        Debug.Log($"[Bidscube Test][Callback] OnVideoAdSkippable: {placementId}");
    }

    public void OnInstallButtonClicked(string placementId, string buttonText)
    {
        Debug.Log($"[Bidscube Test][Callback] OnInstallButtonClicked: {placementId}, button: {buttonText}");
    }
}
