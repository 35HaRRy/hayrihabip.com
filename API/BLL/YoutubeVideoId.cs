using System.Text.RegularExpressions;

namespace BLL
{
    public static class YoutubeVideoId
    {
        private static readonly Regex _pattern = new(
            @"\A[A-Za-z0-9_-]{11}\z",
            RegexOptions.CultureInvariant
        );

        public static bool IsValid(string videoId) =>
            videoId is not null && _pattern.IsMatch(videoId);
    }
}
