using UnityEngine;

namespace SlotMachine.Audio
{
    /// <summary>Creates short UI tones at runtime so the project needs no external audio assets.</summary>
    public class AudioFeedback : MonoBehaviour
    {
        AudioSource source;

        void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.volume = 0.22f;
        }

        public void PlaySpinTick()
        {
            PlayTone(480f, 0.045f);
        }

        public void PlayWin()
        {
            PlayTone(880f, 0.12f);
            Invoke(nameof(PlayHighNote), 0.13f);
        }

        void PlayHighNote()
        {
            PlayTone(1320f, 0.2f);
        }

        void PlayTone(float frequency, float duration)
        {
            const int sampleRate = 22050;
            int sampleCount = Mathf.CeilToInt(sampleRate * duration);
            AudioClip clip = AudioClip.Create("Slot tone", sampleCount, 1, sampleRate, false);
            float[] samples = new float[sampleCount];

            for (int index = 0; index < sampleCount; index++)
            {
                float envelope = 1f - index / (float)sampleCount;
                samples[index] = Mathf.Sin(2f * Mathf.PI * frequency * index / sampleRate) * envelope * 0.4f;
            }

            clip.SetData(samples, 0);
            source.PlayOneShot(clip);
        }
    }
}
