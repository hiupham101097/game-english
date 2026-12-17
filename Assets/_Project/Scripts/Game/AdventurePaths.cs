using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal static class AdventurePaths
    {
        internal static readonly Vector2 ForestStart = new Vector2(.493f, .929f);
        internal static readonly Vector2 ForestArch = new Vector2(.239f, .48f);
        internal static readonly Vector2 ForestBridge = new Vector2(.75f, .51f);
        internal static readonly Vector2 ForestMonster = new Vector2(.498f, .267f);
        internal static readonly Vector2 ForestExit = new Vector2(.496f, .16f);
        internal static readonly Vector2 ForestGate = new Vector2(.495f, .156f);
        internal static readonly Vector2 ForestSignApproach = new Vector2(.494f, .840f);
        internal static readonly Vector2 ForestGuardianApproach = new Vector2(.497f, .202f);
        internal static readonly Vector2[] ForestWaypoints =
        {
            new Vector2(.491f, .78f), new Vector2(.439f, .753f), new Vector2(.357f, .705f),
            new Vector2(.279f, .664f), new Vector2(.238f, .621f), new Vector2(.237f, .558f),
            new Vector2(.239f, .345f), new Vector2(.27f, .28f), new Vector2(.31f, .264f),
            new Vector2(.39f, .248f), new Vector2(.46f, .249f), new Vector2(.5f, .258f),
            new Vector2(.574f, .742f), new Vector2(.66f, .699f), new Vector2(.733f, .641f),
            new Vector2(.752f, .56f), new Vector2(.75f, .425f), new Vector2(.746f, .375f),
            new Vector2(.725f, .328f), new Vector2(.69f, .289f), new Vector2(.636f, .257f),
            new Vector2(.56f, .266f), ForestSignApproach, ForestArch, ForestBridge,
        };
        internal static readonly Vector2 DungeonStart = new Vector2(.500f, .937f);
        internal static readonly Vector2 DungeonEcho = new Vector2(.471f, .842f);
        internal static readonly Vector2 DungeonMonster = new Vector2(.446f, .272f);
        internal static readonly Vector2 DungeonExit = new Vector2(.501f, .136f);
        internal static readonly Vector2 DungeonSeal = new Vector2(.501f, .196f);
        internal static readonly Vector2[] DungeonDoors =
        {
            new Vector2(.224f, .546f), new Vector2(.501f, .546f), new Vector2(.775f, .546f),
        };

        // Image-space outlines share their junctions. The central grove stays outside every outline.
        private static readonly Vector2[][] Forest =
        {
            new[]
            {
                new Vector2(.447f, .983f), new Vector2(.453f, .881f), new Vector2(.446f, .828f),
                new Vector2(.427f, .785f), new Vector2(.491f, .752f), new Vector2(.558f, .78f),
                new Vector2(.539f, .814f), new Vector2(.532f, .886f), new Vector2(.536f, .983f),
            },
            new[]
            {
                new Vector2(.53f, .795f), new Vector2(.454f, .81f), new Vector2(.394f, .761f),
                new Vector2(.303f, .724f), new Vector2(.248f, .69f), new Vector2(.219f, .649f),
                new Vector2(.202f, .592f), new Vector2(.208f, .485f), new Vector2(.209f, .382f),
                new Vector2(.214f, .332f), new Vector2(.241f, .274f), new Vector2(.279f, .246f),
                new Vector2(.35f, .23f), new Vector2(.471f, .222f), new Vector2(.506f, .234f),
                new Vector2(.502f, .32f), new Vector2(.465f, .309f), new Vector2(.417f, .275f),
                new Vector2(.38f, .255f), new Vector2(.33f, .263f), new Vector2(.295f, .292f),
                new Vector2(.276f, .334f), new Vector2(.266f, .402f), new Vector2(.266f, .497f),
                new Vector2(.267f, .582f), new Vector2(.288f, .638f), new Vector2(.337f, .665f),
                new Vector2(.408f, .698f), new Vector2(.476f, .738f), new Vector2(.522f, .752f),
            },
            new[]
            {
                new Vector2(.45f, .793f), new Vector2(.50f, .747f), new Vector2(.54f, .714f),
                new Vector2(.613f, .671f), new Vector2(.676f, .64f), new Vector2(.713f, .589f),
                new Vector2(.718f, .526f), new Vector2(.711f, .435f), new Vector2(.71f, .375f),
                new Vector2(.699f, .334f), new Vector2(.675f, .296f), new Vector2(.633f, .274f),
                new Vector2(.591f, .263f), new Vector2(.545f, .315f), new Vector2(.501f, .32f),
                new Vector2(.478f, .251f), new Vector2(.543f, .225f), new Vector2(.622f, .233f),
                new Vector2(.689f, .246f), new Vector2(.73f, .278f), new Vector2(.766f, .324f),
                new Vector2(.78f, .376f), new Vector2(.782f, .449f), new Vector2(.79f, .527f),
                new Vector2(.789f, .595f), new Vector2(.77f, .662f), new Vector2(.728f, .706f),
                new Vector2(.655f, .747f), new Vector2(.575f, .785f), new Vector2(.534f, .83f),
            },
            new[]
            {
                new Vector2(.468f, .095f), new Vector2(.531f, .095f), new Vector2(.53f, .181f),
                new Vector2(.543f, .226f), new Vector2(.57f, .251f), new Vector2(.539f, .301f),
                new Vector2(.499f, .319f), new Vector2(.461f, .3f), new Vector2(.427f, .258f),
                new Vector2(.451f, .219f), new Vector2(.473f, .177f),
            },
        };
        private static readonly Vector2[][] Dungeon =
        {
            Corridor(.145f, .680f, .855f, .753f),
            Corridor(.143f, .229f, .886f, .309f),
            Corridor(.196f, .292f, .252f, .733f),
            Corridor(.469f, .122f, .531f, .984f),
            Corridor(.748f, .290f, .803f, .735f),
        };
        private static readonly Vector2[] Battlefield =
        {
            new Vector2(.424f, .94f), new Vector2(.443f, .842f), new Vector2(.324f, .808f),
            new Vector2(.215f, .737f), new Vector2(.135f, .658f), new Vector2(.116f, .53f),
            new Vector2(.198f, .405f), new Vector2(.335f, .337f), new Vector2(.441f, .317f),
            new Vector2(.453f, .244f), new Vector2(.545f, .244f), new Vector2(.557f, .317f),
            new Vector2(.66f, .34f), new Vector2(.792f, .397f), new Vector2(.876f, .51f),
            new Vector2(.874f, .655f), new Vector2(.79f, .74f), new Vector2(.672f, .807f),
            new Vector2(.556f, .842f), new Vector2(.563f, .94f),
        };

        internal static Vector2[][] For(AdventureRegion region) => region switch
        {
            AdventureRegion.Forest => Forest,
            AdventureRegion.Dungeon => Dungeon,
            _ => new[] { Battlefield },
        };

        private static Vector2[] Corridor(float left, float top, float right, float bottom) => new[]
        {
            new Vector2(left, top), new Vector2(right, top), new Vector2(right, bottom), new Vector2(left, bottom),
        };
    }
}
