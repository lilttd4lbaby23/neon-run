using UnityEngine;

public sealed class PrototypeMusic : MonoBehaviour
{
    private void Awake()
    {
        AudioClip theme = Resources.Load<AudioClip>("Audio/vesper_theme");
        if (theme == null)
        {
            Debug.LogError(
                "Vesper Bay theme is missing. Run Tools/generate_audio_assets.py " +
                "and reimport Assets/Resources/Audio.");
            enabled = false;
            return;
        }

        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.clip = theme;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = 0.18f;
        source.Play();
    }
}
