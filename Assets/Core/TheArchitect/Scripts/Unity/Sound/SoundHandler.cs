using UnityEngine;

namespace TheArchitect.Unity.Sounds
{
    public class SoundHandler : Singleton<SoundHandler>
    {
        private ISoundChannelList _channelList;
        private const float DEFAULT_MAX_VOLUME_BGM = 0.8f;
        private const float DEFAULT_MAX_VOLUME_SFX = 1f;
        private float _maxVolumeBGM = 0.8f;
        private float _maxVolumeSFX = 1f;
        private float _currentVolumeBGM = 0.8f;
        private float _currentVolumeSFX = 1f;
        private bool _isMuted = false;
        private bool _isMutedBGM = false;
        private bool _isMutedSFX = false;

        protected override void Init()
        {
            this.gameObject.isStatic = true;
            this.gameObject.hideFlags = HideFlags.DontUnloadUnusedAsset;
        }

        public static ISoundChannelList ChannelHandle
        {
            get
            {
                if (SoundHandler.Instance._channelList == null)
                    SoundHandler.Instance._channelList = new DefaultSoundChannelList();
                return SoundHandler.Instance._channelList;
            }
            set => SoundHandler.Instance._channelList = value;
        }

        public void SetMasterVolume(float maxVolumeBGM, float maxVolumeSFX)
        {
            _maxVolumeBGM = Mathf.Clamp01(maxVolumeBGM);
            SoundHandler.ChannelHandle.ChangeVolume(true, BGMVolume);
            _maxVolumeSFX = Mathf.Clamp01(maxVolumeSFX);
            SoundHandler.ChannelHandle.ChangeVolume(false, SFXVolume);
        }

        public bool IsMuted
        {
            get => _isMutedBGM & _isMutedSFX;
            set
            {
                _isMutedBGM = value;
                _isMutedSFX = value;
                SoundHandler.ChannelHandle.SetMuteAll(value);
            }
        }

        public bool IsMutedBGM
        {
            get => _isMutedBGM;
            set
            {
                _isMutedBGM = value;
                SoundHandler.ChannelHandle.SetMuteBGM(value);
            }
        }
        public bool IsMutedSFX
        {
            get => _isMutedSFX;
            set
            {
                _isMutedSFX = value;
                SoundHandler.ChannelHandle.SetMuteSFX(value);
            }
        }

        public float BGMVolume
        {
            get => _currentVolumeBGM;
            set
            {
                _currentVolumeBGM = Mathf.Clamp(0.0f, value * _maxVolumeBGM, _maxVolumeBGM);
                SoundHandler.ChannelHandle.ChangeVolume(true, _currentVolumeBGM);
            }
        }

        public float SFXVolume
        {
            get => _currentVolumeSFX;
            set
            {
                _currentVolumeSFX = Mathf.Clamp(0.0f, value * _maxVolumeSFX, _maxVolumeSFX);
                SoundHandler.ChannelHandle.ChangeVolume(false, _currentVolumeSFX);
            }
        }

        public float GetVolumeFromValue(bool isBGM, float value) => isBGM ? Mathf.Clamp(0.0f, value * BGMVolume, BGMVolume) : Mathf.Clamp(0.0f, value * SFXVolume, SFXVolume);

        public void StopBGM() => SoundHandler.ChannelHandle.GetBGMChannel().Stop();

        public SoundChannel PlayBGM(AudioClip[] clips)
        {
            SoundChannel bgmChannel = SoundHandler.ChannelHandle.GetBGMChannel();
            bgmChannel.SetClip(clips, true);
            bgmChannel.Play(true);
            return bgmChannel;
        }

        public SoundChannel PlayBGM(AudioClip clip)
        {
            SoundChannel bgmChannel = SoundHandler.ChannelHandle.GetBGMChannel();
            bgmChannel.SetClip(clip, true);
            bgmChannel.Play(true);
            return bgmChannel;
        }

        public SoundChannel PlaySFX(AudioClip clip, bool isLoop = false)
        {
            SoundChannel emptyChannel = SoundHandler.ChannelHandle.GetEmptyChannel();
            emptyChannel.SetClip(clip, false);
            emptyChannel.Play(isLoop);
            return emptyChannel;
        }

        public SoundChannel FadeSound(
          AudioClip clip,
          float fadeToVolume,
          bool isLoop = false,
          float duration = 0.0f,
          float delay = 0.0f,
          float fadeFromValue = 1f)
        {
            SoundChannel emptyChannel = SoundHandler.ChannelHandle.GetEmptyChannel();
            emptyChannel.SetClip(clip, false);
            emptyChannel.Play(isLoop);
            emptyChannel.FadeAudio(fadeToVolume, duration, delay, fadeFromValue);
            return emptyChannel;
        }
    }
}
