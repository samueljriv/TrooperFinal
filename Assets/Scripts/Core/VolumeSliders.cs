using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSliders : MonoBehaviour
{
    // Setup in Unity.
    public AudioMixer audioMixer;
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider soundSlider;

    public float defaultVolume = 0.5f;

    void Start()
    {
        // Setup individual listeners and load current values.
        InitializeSlider(masterSlider, "MasterVolume");
        InitializeSlider(musicSlider, "MusicVolume");
        InitializeSlider(soundSlider, "SoundVolume");

        // Wait 1 frame before setting volumes so the AudioMixer is ready.
        StartCoroutine(ApplyDefaultVolumesDelayed());
    }

    // Define what it means to even setup.
    private void InitializeSlider(Slider slider, string parameterName)
    {
        if (slider == null || audioMixer == null) return;

        slider.minValue = 0.0001f;
        slider.maxValue = 1f;

        // Set the UI slider visual to the default volume right away.
        slider.value = defaultVolume;

        slider.onValueChanged.AddListener((value) => 
        {
            // When we change it we want to change the volume similarly.
            float decibelValue = value <= 0.0001f ? -80f : Mathf.Log10(value) * 20;
            audioMixer.SetFloat(parameterName, decibelValue);
        });
    }

    private IEnumerator ApplyDefaultVolumesDelayed()
    {
        // Wait until the end of the frame so Unity fully loads the mixer.
        yield return new WaitForEndOfFrame();

        if (audioMixer != null)
        {
            // Actually go and set the values and do math.
            float defaultDecibels = Mathf.Log10(defaultVolume) * 20;
            
            audioMixer.SetFloat("MasterVolume", defaultDecibels);
            audioMixer.SetFloat("MusicVolume", defaultDecibels);
            audioMixer.SetFloat("SoundVolume", defaultDecibels);
        }
    }
}