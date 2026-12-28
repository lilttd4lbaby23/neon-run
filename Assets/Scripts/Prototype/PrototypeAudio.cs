using UnityEngine;

[RequireComponent(typeof(ArcadeCarController))]
public sealed class PrototypeAudio : MonoBehaviour
{
    private ArcadeCarController car;
    private AudioSource engineSource;
    private AudioSource effectsSource;
    private AudioClip boostClip;
    private AudioClip skidClip;
    private bool previousBoosting;
    private float nextSkidTime;

    private void Awake()
    {
        car = GetComponent<ArcadeCarController>();
        AudioClip engineClip = Resources.Load<AudioClip>("Audio/engine_loop");
        boostClip = Resources.Load<AudioClip>("Audio/boost_whoosh");
        skidClip = Resources.Load<AudioClip>("Audio/tire_skid");

        if (engineClip == null || boostClip == null || skidClip == null)
        {
            Debug.LogError(
                "Neon Run audio assets are missing. Run Tools/generate_audio_assets.py " +
                "and reimport Assets/Resources/Audio.");
            enabled = false;
            return;
        }

        engineSource = gameObject.AddComponent<AudioSource>();
        engineSource.clip = engineClip;
        engineSource.loop = true;
        engineSource.playOnAwake = false;
        engineSource.spatialBlend = 0.22f;
        engineSource.minDistance = 4f;
        engineSource.maxDistance = 70f;
        engineSource.volume = 0.22f;
        engineSource.Play();

        effectsSource = gameObject.AddComponent<AudioSource>();
        effectsSource.playOnAwake = false;
        effectsSource.spatialBlend = 0.18f;
        effectsSource.minDistance = 3f;
        effectsSource.maxDistance = 55f;
    }

    private void Update()
    {
        float speed = Mathf.Clamp01(car.SpeedKph / 180f);
        engineSource.pitch = Mathf.Lerp(0.72f, 1.65f, speed);
        engineSource.volume = Mathf.Lerp(0.16f, 0.5f, speed);

        bool boosting = car.IsBoosting;
        if (boosting && !previousBoosting)
        {
            effectsSource.PlayOneShot(boostClip, 0.75f);
        }

        if (car.IsHandbraking && car.SpeedKph > 28f && Time.time >= nextSkidTime)
        {
            effectsSource.PlayOneShot(skidClip, 0.48f);
            nextSkidTime = Time.time + 0.65f;
        }

        previousBoosting = boosting;
    }
}
