using UnityEngine;

namespace Lab02
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [SerializeField] private AudioClip _bgmClip;

        private AudioSource _bgmSource;
        private AudioSource _sfxSource;

        public bool IsMusicEnabled { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            _bgmSource = GetComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.playOnAwake = false;

            if (_bgmClip != null && _bgmSource.clip == null)
            {
                _bgmSource.clip = _bgmClip;
            }

            IsMusicEnabled = SaveManager.GetMusicEnabled();
            ApplyMusicState();

            if (_bgmSource.clip != null && !_bgmSource.isPlaying)
            {
                _bgmSource.Play();
            }
            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
        }

        public void ToggleMusic()
        {
            SetMusicEnabled(!IsMusicEnabled);
        }

        public void SetMusicEnabled(bool isEnabled)
        {
            IsMusicEnabled = isEnabled;
            ApplyMusicState();
            SaveManager.SaveMusicEnabled(IsMusicEnabled);
        }

        private void ApplyMusicState()
        {
            if (_bgmSource != null)
            {
                _bgmSource.mute = !IsMusicEnabled;
            }
        }
        public void PlaySfx(AudioClip clip, float volume = 1f)
        {
            if (clip != null && _sfxSource != null)
            {
                _sfxSource.PlayOneShot(clip, volume);
            }
        }
    }
}