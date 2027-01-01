using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

public class WebStart : MonoBehaviour
{
    public const string FontKey = "Fonts";

    private static readonly List<Func<bool>> Waits = new List<Func<bool>>();

    [SerializeField] private string[] textTables = { "UI" };
    [SerializeField] private string fontsTable = "Fonts";
    [SerializeField] private float maxWaitSeconds = 6f;

    public static bool IsStarting { get; private set; }

    public static void WaitFor(Func<bool> isReady)
    {
        if (isReady != null)
            Waits.Add(isReady);
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void LoadInTheBackground()
    {
        LocalizationSettings.InitializeSynchronously = false;
        LocalizationSettings.PreloadBehavior = PreloadBehavior.NoPreloading;
    }
#endif

    private void Awake()
    {
        IsStarting = true;
    }

    private IEnumerator Start()
    {
        float giveUpTime = Time.realtimeSinceStartup + maxWaitSeconds;
        yield return LocalizationSettings.InitializationOperation;
        foreach (Locale locale in LocalizationSettings.AvailableLocales.Locales)
        {
            foreach (string table in textTables)
                yield return Keep(LocalizationSettings.StringDatabase.GetTableAsync(table, locale));

            yield return LoadFonts(locale);
        }

        yield return new WaitUntil(() => Waits.TrueForAll(isReady => isReady()) || Time.realtimeSinceStartup > giveUpTime);
        Waits.Clear();
        IsStarting = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private void OnDestroy()
    {
        IsStarting = false;
    }

    private IEnumerator LoadFonts(Locale locale)
    {
        AsyncOperationHandle<AssetTable> fonts = Keep(LocalizationSettings.AssetDatabase.GetTableAsync(fontsTable, locale));
        yield return fonts;
        if (fonts.Result == null)
            yield break;

        foreach (AssetTableEntry entry in fonts.Result.Values)
        {
            if (entry.Key == FontKey)
                yield return Keep(fonts.Result.GetAssetAsync<TMP_FontAsset>(entry.KeyId));
            else
                yield return Keep(fonts.Result.GetAssetAsync<Material>(entry.KeyId));
        }
    }

    private static AsyncOperationHandle<T> Keep<T>(AsyncOperationHandle<T> handle)
    {
        Addressables.ResourceManager.Acquire(handle);
        return handle;
    }
}
