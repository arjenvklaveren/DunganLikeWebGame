using DunganLikeWebGame.Interfaces;
using DunganLikeWebGame.Services;
using Moq;
using DTOs = DunganLikeWebGame.Objects.DTOs;
using Entities = DunganLikeWebGame.Entities;

namespace DunganLikeWebGame_Tests.Tests
{
    public class MatchServiceTests
    {

        [Fact]
        public async Task Test()
        {
            var mockMatchRepo = new Mock<IMatchRepository>();
            var mockMoveRepo = new Mock<IMoveRepository>();

            mockMatchRepo.Setup(s => s.GetById(1)).ReturnsAsync(new Entities.Match
            {
                Id = 1,
                Concluded = false,
                MatchType = DunganLikeWebGame.Objects.Enums.MatchType.FirstToThree,
                ParticipantOneUserId = 0,
            });

            var matchService = new MatchService(mockMatchRepo.Object, mockMoveRepo.Object);

            DTOs.MatchDTO? match = await matchService.GetMatchById(1);

            Assert.NotNull(match);
        }
    }
}
