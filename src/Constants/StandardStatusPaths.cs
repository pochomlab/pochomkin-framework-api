#if UNITY_5_3_OR_NEWER
using System.Collections.Generic;
using System.Linq;
#endif

namespace PochomLab.PochomkinFrameworkApi.Constants
{
    public static class StandardStatusPaths
    {
        public const string Name = "name";
        public const string Lineage = "lineage";
        public const string CreatedAt = "created_at";
        public const string AliveSeconds = "alive_seconds";

        public const string Stamina = "vitality.stamina";
        public const string Fullness = "vitality.fullness";
        public const string Activity = "vitality.activity";

        public const string Stress = "emotion.stress";
        public const string Trust = "emotion.trust";
        public const string Heat = "emotion.heat";

        public const string MycelialLink = "growth.mycelial_link";
        public const string GrowthStage = "growth.growth_stage";

        public const string State = "state";
        public const string Mood = "mood";

        public static IReadOnlyList<string> ProfileDefinitionPaths = new[]
        {
            Name,
            Lineage,
            CreatedAt,
            AliveSeconds
        };

        public static IReadOnlyList<string> MinMaxDefinitionPaths = new[]
        {
            Stamina,
            Fullness,
            Activity,
            Stress,
            Trust,
            Heat
        };

        public static IReadOnlyList<string> GrowthDefinitionPaths = new[]
        {
            MycelialLink,
            GrowthStage
        };

        public static IReadOnlyList<string> AllDefinitionPaths =
            ProfileDefinitionPaths
            .Concat(MinMaxDefinitionPaths)
            .Concat(GrowthDefinitionPaths)
            .ToArray();
    }
}
