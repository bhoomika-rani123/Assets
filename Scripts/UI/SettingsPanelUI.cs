using UnityEngine;
using UnityEngine.UI;

namespace StrikeForce.UI
{
    /// <summary>
    /// Lightweight mobile-friendly settings panel for scalable graphics, audio volume, and sensitivity.
    /// Persists choices locally using PlayerPrefs.
    /// </summary>
    public class SettingsPanelUI : MonoBehaviour
    {
        public const string QualityKey = "SF_QualityLevel";
        public const string VolumeKey = "SF_MasterVolume";
        public const string SensitivityKey = "SF_Sensitivity";

        [Header("Controls (Optional)")]
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Dropdown qualityDropdown;

        private void Start()
        {
            float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 0.8f);
            float savedSensitivity = PlayerPrefs.GetFloat(SensitivityKey, 1.0f);
            int savedQuality = PlayerPrefs.GetInt(QualityKey, Mathf.Clamp(QualitySettings.GetQualityLevel(), 0, 2));

            ApplyVolume(savedVolume);
            ApplyQuality(savedQuality);

            if (volumeSlider != null)
            {
                volumeSlider.SetValueWithoutNotify(savedVolume);
                volumeSlider.onValueChanged.AddListener(ApplyVolume);
            }

            if (sensitivitySlider != null)
            {
                sensitivitySlider.SetValueWithoutNotify(savedSensitivity);
                sensitivitySlider.onValueChanged.AddListener(ApplySensitivity);
            }

            if (qualityDropdown != null)
            {
                qualityDropdown.SetValueWithoutNotify(savedQuality);
                qualityDropdown.onValueChanged.AddListener(ApplyQuality);
            }
        }

        public void ApplyVolume(float value)
        {
            float clamped = Mathf.Clamp01(value);
            AudioListener.volume = clamped;
            PlayerPrefs.SetFloat(VolumeKey, clamped);
        }

        public void ApplySensitivity(float value)
        {
            float clamped = Mathf.Clamp(value, 0.25f, 3.0f);
            PlayerPrefs.SetFloat(SensitivityKey, clamped);
        }

        public void ApplyQuality(int levelIndex)
        {
            int maxIndex = Mathf.Max(0, QualitySettings.names.Length - 1);
            int clamped = Mathf.Clamp(levelIndex, 0, maxIndex);
            QualitySettings.SetQualityLevel(clamped, true);
            PlayerPrefs.SetInt(QualityKey, clamped);
        }

        public void SetLowQuality() => ApplyQuality(0);
        public void SetMediumQuality() => ApplyQuality(1);
        public void SetHighQuality() => ApplyQuality(2);
    }
}
