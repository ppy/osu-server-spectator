// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Threading.Tasks;
using Moq;
using osu.Game.Online.Multiplayer.MatchTypes.RankedPlay;
using osu.Server.Spectator.Database.Models;
using Xunit;

namespace osu.Server.Spectator.Tests.RankedPlay.Stages
{
    public class EndedStageTests : RankedPlayStageImplementationTest
    {
        public EndedStageTests()
            : base(RankedPlayStage.Ended)
        {
        }

        protected override async Task SetupForEnter()
        {
            await base.SetupForEnter();

            UserState.Rating = 1500;
            User2State.Rating = 1500;
        }

        [Fact]
        public void DrawWithAllUsersAtMaxLife()
        {
            Assert.Null(RoomState.WinningUserId);
            Assert.Equal(UserState.Rating, UserState.RatingAfter);
            Assert.Equal(User2State.Rating, User2State.RatingAfter);
        }

        [Fact]
        public async Task WinnerIsUserWithMaxLife()
        {
            MatchController.UserRatingsUpdated = false;
            User2State.Life = 500_000;

            await MatchController.Stage.Enter();

            Assert.Equal(USER_ID, RoomState.WinningUserId);
            Assert.True(UserState.RatingAfter > UserState.Rating);
            Assert.True(User2State.RatingAfter < User2State.Rating);

            Database.Verify(db => db.UpdateMatchmakingUserStatsAsync(
                It.Is<matchmaking_user_stats>(stats => stats.user_id == USER_ID && (int)Math.Round(stats.EloData.Rating.Mu) == UserState.RatingAfter && stats.EloData.ContestCount == 1)
            ), Times.Exactly(1));

            Database.Verify(db => db.UpdateMatchmakingUserStatsAsync(
                It.Is<matchmaking_user_stats>(stats => stats.user_id == USER_ID_2 && (int)Math.Round(stats.EloData.Rating.Mu) == User2State.RatingAfter && stats.EloData.ContestCount == 1)
            ), Times.Exactly(1));
        }

        [Fact]
        public async Task EloDoesNotUpdateOnAbortedMatch()
        {
            Database.Invocations.Clear();

            RoomState.CurrentRound = 0;
            await MatchController.Stage.Enter();

            Database.Verify(db => db.UpdateMatchmakingUserStatsAsync(It.IsAny<matchmaking_user_stats>()), Times.Never);
        }

        [Fact]
        public async Task PlacementMatchesRemainingDecrementedOnCompletedMatch()
        {
            MatchController.UserRatingsUpdated = false;

            Database.Invocations.Clear();

            Database.Setup(db => db.GetMatchmakingUserStatsAsync(It.Is<int>(id => id == USER_ID), It.IsAny<uint>(), It.IsAny<bool>()))
                    .Returns<int, uint, bool>((userId, poolId, _) => Task.FromResult<matchmaking_user_stats?>(new matchmaking_user_stats
                    {
                        user_id = (uint)userId,
                        pool_id = poolId,
                        placement_matches_remaining = 5,
                        placements_started_at = DateTimeOffset.UtcNow.AddHours(-1)
                    }));

            await MatchController.Stage.Enter();

            Database.Verify(db => db.UpdateMatchmakingUserStatsAsync(
                It.Is<matchmaking_user_stats>(stats => stats.user_id == USER_ID && stats.placement_matches_remaining == 4)
            ), Times.Once);
        }

        [Fact]
        public async Task PlacementsStartedAtClearedWhenPlacementsComplete()
        {
            MatchController.UserRatingsUpdated = false;

            Database.Invocations.Clear();

            Database.Setup(db => db.GetMatchmakingUserStatsAsync(It.Is<int>(id => id == USER_ID), It.IsAny<uint>(), It.IsAny<bool>()))
                    .Returns<int, uint, bool>((userId, poolId, _) => Task.FromResult<matchmaking_user_stats?>(new matchmaking_user_stats
                    {
                        user_id = (uint)userId,
                        pool_id = poolId,
                        placement_matches_remaining = 1,
                        placements_started_at = DateTimeOffset.UtcNow.AddHours(-1)
                    }));

            await MatchController.Stage.Enter();

            Database.Verify(db => db.UpdateMatchmakingUserStatsAsync(
                It.Is<matchmaking_user_stats>(stats => stats.user_id == USER_ID
                                                       && stats.placement_matches_remaining == 0
                                                       && stats.placements_started_at == null)
            ), Times.Once);
        }

        [Fact]
        public async Task PlacementsRemainCompleted()
        {
            MatchController.UserRatingsUpdated = false;

            Database.Invocations.Clear();

            await MatchController.Stage.Enter();

            Database.Verify(db => db.UpdateMatchmakingUserStatsAsync(
                It.Is<matchmaking_user_stats>(stats => stats.user_id == USER_ID
                                                       && stats.placement_matches_remaining == 0
                                                       && stats.placements_started_at == null)
            ), Times.Once);

            Database.Verify(db => db.UpdateMatchmakingUserStatsAsync(
                It.Is<matchmaking_user_stats>(stats => stats.user_id == USER_ID_2
                                                       && stats.placement_matches_remaining == 0
                                                       && stats.placements_started_at == null)
            ), Times.Once);
        }

        [Fact]
        public async Task ContinuesToEndedWhenAnyPlayerLeaves()
        {
            await Hub.LeaveRoom();

            Assert.Equal(RankedPlayStage.Ended, RoomState.Stage);
            Assert.Equal(1_000_000, UserState.Life);
        }

        [Fact]
        public void UserRatingUpdatedImmediately()
        {
            Assert.True(MatchController.UserRatingsUpdated);
        }
    }
}
