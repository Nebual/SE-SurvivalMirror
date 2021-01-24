using Sandbox.Game;
using Sandbox.Game.Entities;
using Sandbox.ModAPI;
using System.Collections.Generic;
using VRage.Game;
using VRage.Game.Entity;
using VRage.Game.ModAPI;
using VRage.Utils;
using VRageMath;

namespace SurvivalMirror
{
    static class Utils
    {
        private static MyStringId SQUARE = MyStringId.GetOrCompute("Square");

        public static void DrawDebugLine(Vector3D pos, Vector3D dir, byte r, byte g, byte b, byte a = 255)
        {
            Vector4 color = new Vector4(r / 255f, g / 255f, b / 255f, a / 255f);
            MySimpleObjectDraw.DrawLine(pos, pos + dir * 10, SQUARE, ref color, 0.01f);
        }

        public static void DrawPlane(Vector3D center, Vector3 up, Vector3 left, byte r, byte g, byte b, byte a = 255)
        {
            float height = up.Length();
            float width = left.Length();
            Vector3 normUp = Vector3.Normalize(up);
            Vector3 normLeft = Vector3.Normalize(left);
            Vector4 color = new Color(r, g, b) * (a / 255f);
            MyTransparentGeometry.AddBillboardOriented(SQUARE, color, center, normLeft, normUp, width, height);
        }

        public static void DrawCubeOnGrid(IMyCubeGrid grid, Vector3I pos, byte r, byte g, byte b, byte a = 255)
        {
            BoundingBoxD bb = new BoundingBoxD(new Vector3(-grid.GridSize) / 2, new Vector3(grid.GridSize) / 2);
            bb.Translate(pos * grid.GridSize);

            MatrixD m = grid.WorldMatrix;
            Color color = new Color(r, g, b) * (a / 255f);
            MySimpleObjectDraw.DrawTransparentBox(ref m, ref bb, ref color, MySimpleObjectRasterizer.Solid, 1, 0.5f, SQUARE, SQUARE);
        }

        public static void DrawAABB(this IMySlimBlock block, Color color)
        {
            color.A = 255;
            BoundingBoxD aabb = block.GetAABBLocal().Inflate(.05);
            MatrixD wm = block.CubeGrid.WorldMatrix;
            MySimpleObjectDraw.DrawTransparentBox(ref wm, ref aabb, ref color, MySimpleObjectRasterizer.Solid, 1, 0.5f, SQUARE, SQUARE);
        }

        public static BoundingBoxD GetAABBLocal(this IMySlimBlock block)
        {
            float gridSize = block.CubeGrid.GridSize;
            return new BoundingBoxD(block.Min * gridSize - gridSize / 2f, block.Max * gridSize + gridSize / 2f);
        }

        public static bool IsInVoxel(this IMySlimBlock block)
        {
            MatrixD wm = block.CubeGrid.WorldMatrix;
            BoundingBoxD aabb;
            block.GetWorldBoundingBox(out aabb, true);
            
            List<MyVoxelBase> list = new List<MyVoxelBase>();
            MyGamePruningStructure.GetAllVoxelMapsInBox(ref aabb, list);
            foreach (MyVoxelBase myVoxelBase in list)
            {
                if (myVoxelBase.IsAnyAabbCornerInside(ref wm, block.GetAABBLocal()))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool IsInEntity(this IMySlimBlock block)
        {
            BoundingBoxD aabb;
            block.GetWorldBoundingBox(out aabb, true);

            List<MyEntity> list = new List<MyEntity>();
            MyGamePruningStructure.GetAllEntitiesInBox(ref aabb, list);
            foreach (MyEntity ent in list)
            {
                if (ent is IMyCubeBlock)
                {
                    IMyCubeBlock b = (IMyCubeBlock)ent;
                    if (b.CubeGrid == block.CubeGrid)
                    {
                        continue;
                    }
                }
                else if (ent != block.CubeGrid && (ent is IMyCubeGrid || ent is IMyCubeBlock || ent is IMyCharacter || ent is IMyFloatingObject))
                {
                    if (ent.GetIntersectionWithAABB(ref aabb))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static Vector3D LocalCordsToWorld(this IMyCubeGrid grid, Vector3D cords)
        {
            return Vector3D.Transform(cords * grid.GridSize, grid.WorldMatrix);
        }


        public static void Log(object message)
        {
            if (message == null)
            {
                MyAPIGateway.Utilities.ShowMessage("SurvivalMirror", "null");
                return;
            }
            if (MyAPIGateway.Session != null && MyAPIGateway.Utilities != null)
            {
                MyAPIGateway.Utilities.ShowMessage("SurvivalMirror", message.ToString());
            }
            MyLog.Default.WriteLine("SurvivalMirror: " + message.ToString());
        }

        public static void Notify(object message, int ms = 2000, string color = "White")
        {
            MyAPIGateway.Utilities.ShowNotification(message.ToString(), ms, color);
            MyVisualScriptLogicProvider.PlayHudSoundLocal();
        }


    }
}
