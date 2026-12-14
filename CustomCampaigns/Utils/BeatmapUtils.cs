using SongCore;
using System.Linq;

namespace CustomCampaigns.Utils
{
    public static class BeatmapUtils
    {
        public static BeatmapKey GetMatchingBeatmapKey(string songId, BeatmapCharacteristic beatmapCharacteristic, BeatmapDifficulty beatmapDifficulty)
        {
            BeatmapKey beatmapKey = new BeatmapKey(songId, GameplayType.BeatSaber, beatmapCharacteristic, beatmapDifficulty);
            return beatmapKey;
        }
    }
}
