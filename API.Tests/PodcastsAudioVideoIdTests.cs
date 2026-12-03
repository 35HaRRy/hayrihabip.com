using System;
using System.Threading.Tasks;
using API.Controllers;
using BLL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace API.Tests
{
    public class PodcastsAudioVideoIdTests
    {
        public static TheoryData<string> InvalidVideoIds => new()
        {
            null,
            "",
            "   ",
            "abc\" --exec \"id",
            "dQw4w9WgXcQ\" --exec \"id",
            "dQw4w9WgXc\"",
            "dQw4w9WgXcQ --exec id",
            "../../etc/pa",
            "dQw4w9WgXcQQ",
            "dQw4w9WgXc",
            "dQw4w9WgXc%",
            "dQw4w9WgXcQ\n",
            "dQw4w9WgXcQ\r\n",
        };

        [Theory]
        [MemberData(nameof(InvalidVideoIds))]
        public async Task GetAudio_InvalidVideoId_ReturnsBadRequestWithoutCallingYtDlp(string videoId)
        {
            var youtubeBLL = new RecordingYoutubeBLL();
            var controller = new PodcastsController(youtubeBLL);

            var result = await controller.GetAudioAsync(videoId);

            Assert.IsType<BadRequestObjectResult>(result);
            Assert.False(youtubeBLL.GetAudioAsyncByDLCalled);
        }

        [Theory]
        [MemberData(nameof(InvalidVideoIds))]
        public async Task GetAudioAsyncByDL_InvalidVideoId_ThrowsBeforeStartingYtDlp(string videoId)
        {
            var configuration = new ConfigurationBuilder().Build();
            var youtubeBLL = new YoutubeBLL(configuration, "tests", "test-key");

            await Assert.ThrowsAsync<ArgumentException>(() => youtubeBLL.GetAudioAsyncByDL(videoId));
        }

        [Theory]
        [InlineData("dQw4w9WgXcQ")]
        [InlineData("a-b_c-D_e01")]
        public void IsValid_AcceptsYoutubeVideoIds(string videoId) =>
            Assert.True(YoutubeVideoId.IsValid(videoId));

        private sealed class RecordingYoutubeBLL : IYoutubeBLL
        {
            public bool GetAudioAsyncByDLCalled { get; private set; }

            public Task<byte[]> GetPlaylistFeedAsync(string playlistId, int maxLength, bool isPopular) =>
                throw new NotSupportedException();

            public Task<string> GetAudioAsync(string videoId) => throw new NotSupportedException();

            public Task<YoutubeDownloadResult> GetAudioAsyncByDL(string videoId)
            {
                GetAudioAsyncByDLCalled = true;
                throw new InvalidOperationException("yt-dlp must not be invoked for invalid ids.");
            }
        }
    }
}
