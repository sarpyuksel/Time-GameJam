using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D.C3.Editor
{
    /// <summary>
    /// 4 odanın kazı duvarlarını, muhafızlarını, checkpoint'lerini ve geçiş portallarını bağlar.
    /// </summary>
    internal static class K3RoomWiring
    {
        public static void PopulateRooms(K3GrayboxBuilder b, K3GrayboxBuilder.RoomNodes r1,
            K3GrayboxBuilder.RoomNodes r2, K3GrayboxBuilder.RoomNodes r3, K3GrayboxBuilder.RoomNodes r4,
            FossilTracker tracker, FossilBarHud hud, IntEventSO fossilCollected, StringEventSO osd, Transform player)
        {
            K3PuzzleBuilder.BuildRoom2Puzzle(b, r2.Shared);
            K3PuzzleBuilder.BuildPushableBlock(b, r3.Shared, "ShieldBlock", new Vector3(48f, 1.05f, 0f));

            K3FossilBuilder.BuildDigWalls(b, r1, tracker, hud, new[]
            {
                (76f, 1.75f, 2f, 3.5f, false, -1), (71f, 1f, 2f, 2f, false, -1),
                (82f, 1f, 2f, 2f, false, 0), (84f, 5.75f, 2f, 2f, false, -1), (91f, 1f, 2f, 2f, false, -1)
            });
            K3FossilBuilder.BuildDigWalls(b, r2, tracker, hud, new[]
            {
                (20f, 17.5f, 8f, 1f, false, -1), (20f, 13.5f, 8f, 1f, false, -1), (20f, 9.5f, 8f, 1f, false, -1),
                (68f, 15.25f, 2f, 3.5f, false, -1), (38.5f, 1f, 2f, 2f, false, 1), (88f, 1f, 2f, 2f, false, -1)
            });
            K3FossilBuilder.BuildDigWalls(b, r3, tracker, hud, new[]
            {
                (10f, 1f, 2f, 2f, false, -1), (46f, 5.5f, 2f, 2f, false, -1),
                (87.5f, 1f, 2f, 2f, true, 2), (98f, 5.5f, 2f, 2f, false, -1), (113f, 1f, 2f, 2f, true, -1)
            });
            K3FossilBuilder.BuildDigWalls(b, r4, tracker, hud, new[]
            {
                (50f, 1f, 2f, 2f, false, -1), (58f, 7.5f, 2f, 2f, false, -1),
                (68f, 1f, 2f, 2f, false, 3), (79f, 7.5f, 2f, 2f, false, -1), (80f, 1f, 2f, 2f, false, -1)
            });
            K3HudAndGateBuilder.BuildFossilGateAndAltar(b, r4.Shared, fossilCollected, osd, tracker);

            K3GuardianBuilder.BuildGuardianPair(b, r1, "Guardian_R1", new(98f, 1.3f, 0f), new(98f, 0.45f, 0f), -1, false, 2.5f, player);
            K3GuardianBuilder.BuildGuardianPair(b, r2, "Guardian_R2", new(90f, 11.3f, 0f), new(90f, 10.45f, 0f), -1, true, 2.8f, player);
            K3GuardianBuilder.BuildGuardianPair(b, r3, "Guardian_R3_1", new(31f, 3.3f, 0f), new(31f, 0.45f, 0f), -1, true, 2.4f, player);
            K3GuardianBuilder.BuildGuardianPair(b, r3, "Guardian_R3_2", new(71f, 1.3f, 0f), new(71f, 0.45f, 0f), -1, true, 2.2f, player);
            K3GuardianBuilder.BuildGuardianPair(b, r3, "Guardian_R3_3", new(62f, 6.05f, 0f), new(62f, 5.2f, 0f), -1, true, 2.6f, player);
            K3GuardianBuilder.BuildGuardianPair(b, r3, "Guardian_R3_4", new(102f, 1.3f, 0f), new(102f, 0.45f, 0f), -1, true, 2.1f, player);
            K3GuardianBuilder.BuildGuardianPair(b, r4, "Guardian_R4", new(73f, 7.8f, 0f), new(73f, 6.95f, 0f), -1, true, 2.3f, player);

            WireCheckpointsAndPortals(b, r1, r2, r3, r4);
        }

        private static void WireCheckpointsAndPortals(K3GrayboxBuilder b, K3GrayboxBuilder.RoomNodes r1,
            K3GrayboxBuilder.RoomNodes r2, K3GrayboxBuilder.RoomNodes r3, K3GrayboxBuilder.RoomNodes r4)
        {
            Transform cp1 = b.BuildCheckpoint(r1.Markers, "Checkpoint_R1", new(3f, 0.8f, 0f), false);
            b.BuildCheckpoint(r1.Markers, "MidCheckpoint_R1", new(52f, 0.8f, 0f), true);
            Transform ret1 = K3GrayboxBuilder.Child(r1.Markers, "ReturnPoint_R1", new(105f, 0.8f, 0f));

            Transform cp2 = b.BuildCheckpoint(r2.Markers, "Checkpoint_R2", new(3.5f, 18.8f, 0f), false);
            b.BuildCheckpoint(r2.Markers, "MidCheckpoint_R2", new(33f, 10.8f, 0f), true);
            Transform ret2 = K3GrayboxBuilder.Child(r2.Markers, "ReturnPoint_R2", new(95f, 10.8f, 0f));

            Transform cp3 = b.BuildCheckpoint(r3.Markers, "Checkpoint_R3", new(3.5f, 0.8f, 0f), false);
            b.BuildCheckpoint(r3.Markers, "MidCheckpoint_R3", new(43f, 0.8f, 0f), true);
            Transform ret3 = K3GrayboxBuilder.Child(r3.Markers, "ReturnPoint_R3", new(115f, 0.8f, 0f));

            Transform cp4 = b.BuildCheckpoint(r4.Markers, "Checkpoint_R4", new(3.5f, 0.8f, 0f), false);
            b.BuildCheckpoint(r4.Markers, "MidCheckpoint_R4", new(47f, 7.3f, 0f), true);

            b.BuildPortal(r1.Markers, "Exit_R1", new(108.5f, 1.5f, 0f), cp2, new(1.5f, 3f), true);
            b.BuildPortal(r2.Markers, "Back_R2", new(1f, 19.2f, 0f), ret1, new(1.2f, 3f), true);
            b.BuildPortal(r2.Markers, "Exit_R2", new(98.5f, 11.5f, 0f), cp3, new(1.5f, 3f), true);
            b.BuildPortal(r3.Markers, "Back_R3", new(1f, 1.5f, 0f), ret2, new(1.2f, 3f), true);
            b.BuildPortal(r3.Markers, "Exit_R3", new(118.5f, 1.5f, 0f), cp4, new(1.5f, 3f), true);
            b.BuildPortal(r4.Markers, "Back_R4", new(1f, 1.5f, 0f), ret3, new(1.2f, 3f), true);
        }
    }
}
