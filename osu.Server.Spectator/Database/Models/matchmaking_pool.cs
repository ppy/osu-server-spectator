// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

// ReSharper disable InconsistentNaming (matches database table)

using System;
using osu.Game.Online.Matchmaking;

namespace osu.Server.Spectator.Database.Models
{
    [Serializable]
    public class matchmaking_pool
    {
        public uint id { get; set; }
        public int ruleset_id { get; set; }
        public int variant_id { get; set; }
        public string name { get; set; } = string.Empty;
        public matchmaking_pool_type type { get; set; } = matchmaking_pool_type.quick_play;
        public bool active { get; set; }
        public uint placement_matches { get; set; }
        public uint? inactivity_days { get; set; }
        public bool ranked { get; set; } = true; // Not yet databased.

        /// <summary>
        /// The number of players required for a match to be found.
        /// </summary>
        public int lobby_size { get; set; }

        /// <summary>
        /// The initial rating search radius.
        /// </summary>
        public int rating_search_radius { get; set; }

        /// <summary>
        /// The maximum search radius.
        /// </summary>
        public int rating_search_radius_max { get; set; } = 9999;

        /// <summary>
        /// The amount of time (in seconds) before each doubling of the <see cref="rating_search_radius">rating search radius</see>.
        /// </summary>
        public int rating_search_radius_exp { get; set; } = 300;

        /// <summary>
        /// Enables/disables the use of dynamic beatmap ratings for this pool.
        /// When disabled, ratings are still written to the database but not used for matches.
        /// </summary>
        public bool use_dmr { get; set; } = true;

        public MatchmakingPool ToMatchmakingPool() => new MatchmakingPool
        {
            Id = (int)id,
            RulesetId = ruleset_id,
            Variant = variant_id,
            Name = name,
            Type = type.ToPoolType()
        };

        public string DisplayName
        {
            get
            {
                switch (ruleset_id)
                {
                    case 0:
                        return $"osu! ({name})";

                    case 1:
                        return $"osu!taiko ({name})";

                    case 2:
                        return $"osu!catch ({name})";

                    case 3:
                        return $"osu!mania {variant_id}K ({name})";

                    default:
                        return name;
                }
            }
        }
    }
}
