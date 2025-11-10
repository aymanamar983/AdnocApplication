using UnityEngine;
using UnityEngine.Video;
using System.Collections;
using System.IO;

public class PanelVideoAutoPlay : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string videoFileName;

    private Coroutine videoCoroutine;

    void Awake()
    {
        videoPlayer.playOnAwake = false;
        videoPlayer.source = VideoSource.Url;
        videoPlayer.renderMode = VideoRenderMode.RenderTexture;
    }

    void OnEnable()
    {
        if (videoCoroutine != null)
            StopCoroutine(videoCoroutine);
        videoCoroutine = StartCoroutine(LoadAndPlayVideo());
    }

    void OnDisable()
    {
        if (videoCoroutine != null)
            StopCoroutine(videoCoroutine);

        if (videoPlayer.isPlaying)
            videoPlayer.Stop();
    }

    IEnumerator LoadAndPlayVideo()
    {
        string videoPath = Path.Combine(Application.streamingAssetsPath, videoFileName);
        videoPath = Path.GetFullPath(videoPath);

        if (!File.Exists(videoPath))
        {
            Debug.LogError("[PanelVideoAutoPlay] File not found: " + videoPath);
            yield break;
        }

        videoPlayer.url = videoPath;
        videoPlayer.Prepare();

        while (!videoPlayer.isPrepared)
            yield return null;

        videoPlayer.Play();
    }
}
