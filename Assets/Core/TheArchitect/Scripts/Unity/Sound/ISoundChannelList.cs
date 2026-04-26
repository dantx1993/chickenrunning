
using System.Collections.Generic;

namespace TheArchitect.Unity.Sounds
{
    public interface ISoundChannelList
    {
        SoundChannel GetEmptyChannel();
        List<SoundChannel> GetAllChannel();
        List<SoundChannel> GetSFXChannel();
        SoundChannel GetBGMChannel();

        void SetMuteAll(bool isMuted);
        void SetMuteBGM(bool isMuted);
        void SetMuteSFX(bool isMuted);

        void ChangeVolume(bool isBGM, float value);
    }
}