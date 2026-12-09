using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using TMPro;

public class SettingsMenuController : MonoBehaviour
{
    [Header("Áudio")]
    [SerializeField] private AudioMixer masterMixer;
    [SerializeField] private string volumeParamName = "MasterVolume";
    [SerializeField] private Slider volumeSlider;

    [Header("Gráficos")]
    [SerializeField] private TMP_Text graphicsValueText;
    [SerializeField] private string[] graphicsLabels = { "Baixo", "Médio", "Alto"};

    [Header("Brilho (URP Volume)")]
    [SerializeField] private Volume globalVolume;
    [SerializeField] private Slider brightnessSlider;

    [Header("Controles (Imagens)")]
    [SerializeField] private GameObject controlsViewerPanel;
    [SerializeField] private GameObject keyboardArtObject;
    [SerializeField] private GameObject gamepadArtObject;

    private ColorAdjustments _colorAdjustments;
    private int _currentQualityIndex;

    private const string VolumeKey = "opt_volume";
    private const string QualityKey = "opt_quality";
    private const string BrightnessKey = "opt_brightness";

    private void Awake()
    {
        if (globalVolume != null && globalVolume.profile != null)
        {
            globalVolume.profile.TryGet(out _colorAdjustments);
        }

        LoadSettings();
    }

    private void LoadSettings()
    {
        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 0.8f);
        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(savedVolume);
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
        ApplyVolume(savedVolume);

        int maxQuality = Mathf.Max(0, QualitySettings.names.Length - 1);
        _currentQualityIndex = Mathf.Clamp(PlayerPrefs.GetInt(QualityKey, maxQuality), 0, maxQuality);
        ApplyQuality(_currentQualityIndex);

        float savedBrightness = PlayerPrefs.GetFloat(BrightnessKey, 0f);
        if (brightnessSlider != null)
        {
            brightnessSlider.SetValueWithoutNotify(savedBrightness);
            brightnessSlider.onValueChanged.AddListener(SetBrightness);
        }
        ApplyBrightness(savedBrightness);

        if (controlsViewerPanel != null)
        {
            controlsViewerPanel.SetActive(false);
        }
    }

    public void SetVolume(float linearValue)
    {
        ApplyVolume(linearValue);
        PlayerPrefs.SetFloat(VolumeKey, linearValue);
    }

    private void ApplyVolume(float linearValue)
    {
        if (masterMixer == null) return;
        float clamped = Mathf.Clamp(linearValue, 0.0001f, 1f);
        float db = Mathf.Log10(clamped) * 20f;
        masterMixer.SetFloat(volumeParamName, db);
    }

    public void CycleGraphicsQuality()
    {
        int count = QualitySettings.names.Length;
        if (count == 0) return;

        _currentQualityIndex = (_currentQualityIndex + 1) % count;
        ApplyQuality(_currentQualityIndex);
        PlayerPrefs.SetInt(QualityKey, _currentQualityIndex);
    }

    private void ApplyQuality(int index)
    {
        QualitySettings.SetQualityLevel(index, true);

        if (graphicsValueText != null)
        {
            if (graphicsLabels != null && index < graphicsLabels.Length && !string.IsNullOrWhiteSpace(graphicsLabels[index]))
            {
                graphicsValueText.text = graphicsLabels[index];
            }
            else if (index < QualitySettings.names.Length)
            {
                graphicsValueText.text = QualitySettings.names[index];
            }
        }
    }

    public void SetBrightness(float exposureOffset)
    {
        ApplyBrightness(exposureOffset);
        PlayerPrefs.SetFloat(BrightnessKey, exposureOffset);
    }

    private void ApplyBrightness(float exposureOffset)
    {
        if (_colorAdjustments != null)
        {
            _colorAdjustments.postExposure.Override(exposureOffset);
        }
    }

    public void OpenControlsViewer()
    {
        if (controlsViewerPanel != null) controlsViewerPanel.SetActive(true);
        ShowKeyboardControls();
    }

    public void ShowKeyboardControls()
    {
        if (keyboardArtObject != null) keyboardArtObject.SetActive(true);
        if (gamepadArtObject != null) gamepadArtObject.SetActive(false);
    }

    public void ShowGamepadControls()
    {
        if (keyboardArtObject != null) keyboardArtObject.SetActive(false);
        if (gamepadArtObject != null) gamepadArtObject.SetActive(true);
    }

    public void CloseControlsViewer()
    {
        if (controlsViewerPanel != null) controlsViewerPanel.SetActive(false);
    }
}