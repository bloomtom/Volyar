using Microsoft.VisualStudio.TestTools.UnitTesting;
using VolyExternalApiAccess.Darr;

namespace VolyExternalApiAccessTests
{
    [TestClass]
    public class TestSerialization
    {
        [TestMethod]
        public void SonarrV2()
        {
            var a = SonarrParsed.FromJson(Properties.Resources.SonarrV2ApiResult);
            Assert.HasCount(1, a.Episodes);
            Assert.AreEqual("My Show", a.ParsedEpisodeInfo.SeriesTitle);
        }

        [TestMethod]
        public void SonarrV3()
        {
            var a = SonarrParsed.FromJson(Properties.Resources.SonarrV3ApiResult);
            Assert.HasCount(1, a.Episodes);
            Assert.AreEqual("My Show", a.ParsedEpisodeInfo.SeriesTitle);
        }
        
        [TestMethod]
        public void SonarrV5()
        {
            var a = SonarrParsed.FromJson(Properties.Resources.SonarrV5ApiResult);
            Assert.HasCount(1, a.Episodes);
            Assert.AreEqual("My Show", a.ParsedEpisodeInfo.SeriesTitle);
        }

        [TestMethod]
        public void RadarrV2()
        {
            var movies = Movie.FromJson(Properties.Resources.RadarrV2ApiResult);
            Assert.HasCount(2, movies);
            Assert.AreEqual("mymovie", movies[0].CleanTitle);
            Assert.AreEqual("tt4000000", movies[1].ImdbId);
        }

        [TestMethod]
        public void RadarrV3()
        {
            var movies = Movie.FromJson(Properties.Resources.RadarrV3ApiResult);
            Assert.HasCount(2, movies);
            Assert.AreEqual("mymovie", movies[0].CleanTitle);
            Assert.AreEqual("tt4000000", movies[1].ImdbId);
        }
    }
}
