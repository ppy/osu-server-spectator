// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Text.Json.Serialization;
using JetBrains.Annotations;

namespace osu.Server.Spectator.Hubs.Referee.Models.Requests
{
    /// <summary>
    /// Starts a user-defined timer.
    /// Only one timer can be active in a room at a time.
    /// If the caller attempts to start a timer while another timer is active in the room, the previous timer will be aborted.
    /// </summary>
    [PublicAPI]
    public class StartTimerRequest
    {
        /// <summary>
        /// The reason for starting the timer.
        /// Will be shown to users in the room.
        /// Can leave blank for a generic "countdown ends in X seconds" message.
        /// </summary>
        [JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// The duration of the countdown in seconds.
        /// Defaults to 30.
        /// </summary>
        [JsonPropertyName("duration")]
        public int Duration { get; set; } = 30;
    }
}
