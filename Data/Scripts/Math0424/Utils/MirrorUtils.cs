using VRage.Game;
using VRage.Game.ModAPI;
using VRageMath;

namespace SurvivalMirror
{
    static class MirrorUtils
    {

		public static Vector3 ToVector(this MirrorMode mirror)
		{
			Vector3 vector = Vector3.Zero;
			if (mirror != MirrorMode.X)
			{
				if (mirror != MirrorMode.Y)
				{
					if (mirror == MirrorMode.Z)
					{
						vector = Vector3.Forward;
					}
				}
				else
				{
					vector = Vector3.Up;
				}
			}
			else
			{
				vector = Vector3.Right;
			}
			return vector;
		}

		public static MirrorMode ToMyMirror(this MySymmetryAxisEnum mirror)
        {
			switch(mirror) 
			{
				case MySymmetryAxisEnum.X:
					return MirrorMode.X;
				case MySymmetryAxisEnum.Y:
					return MirrorMode.Y;
				case MySymmetryAxisEnum.Z:
					return MirrorMode.Z;
			}
			return MirrorMode.None;
        }

		public static MySymmetryAxisEnum ToKeenMirror(this MirrorMode mirror)
		{
			switch (mirror & ~MirrorMode.Offset)
			{
				case MirrorMode.X:
					return MySymmetryAxisEnum.X;
				case MirrorMode.Y:
					return MySymmetryAxisEnum.Y;
				case MirrorMode.Z:
					return MySymmetryAxisEnum.Z;
			}
			return MySymmetryAxisEnum.None;
		}

		public static Base6Directions.Direction ToCardinal(this Base6Directions.Direction dir)
		{
			switch (dir)
			{
				case Base6Directions.Direction.Backward:
					return Base6Directions.Direction.Forward;
				case Base6Directions.Direction.Down:
					return Base6Directions.Direction.Up;
				case Base6Directions.Direction.Left:
					return Base6Directions.Direction.Right;
			}
			return dir;
		}

		public static Matrix KeenBlockMirror(MySymmetryAxisEnum axis, ref Matrix baseMatrix)
        {
            Matrix localMatrix;
            switch (axis)
			{
				case MySymmetryAxisEnum.X:
					localMatrix = Matrix.CreateRotationX(3.141593f) * baseMatrix;
					break;
				case MySymmetryAxisEnum.Y:
				case MySymmetryAxisEnum.YThenOffsetX:
				case MySymmetryAxisEnum.YThenOffsetXOdd:
					localMatrix = Matrix.CreateRotationY(3.141593f) * baseMatrix;
					break;
				case MySymmetryAxisEnum.Z:
				case MySymmetryAxisEnum.ZThenOffsetX:
				case MySymmetryAxisEnum.ZThenOffsetXOdd:
					localMatrix = Matrix.CreateRotationZ(3.141593f) * baseMatrix;
					break;
				case MySymmetryAxisEnum.XHalfY:
					localMatrix = Matrix.CreateRotationX(3.141593f) * baseMatrix;
					localMatrix = Matrix.CreateRotationY(1.570796f) * localMatrix;
					break;
				case MySymmetryAxisEnum.YHalfY:
					localMatrix = Matrix.CreateRotationY(3.141593f) * baseMatrix;
					localMatrix = Matrix.CreateRotationY(1.570796f) * localMatrix;
					break;
				case MySymmetryAxisEnum.ZHalfY:
					localMatrix = Matrix.CreateRotationZ(3.141593f) * baseMatrix;
					localMatrix = Matrix.CreateRotationY(1.570796f) * localMatrix;
					break;
				case MySymmetryAxisEnum.XHalfX:
					localMatrix = Matrix.CreateRotationX(3.141593f) * baseMatrix;
					localMatrix = Matrix.CreateRotationX(-1.570796f) * localMatrix;
					break;
				case MySymmetryAxisEnum.YHalfX:
					localMatrix = Matrix.CreateRotationY(3.141593f) * baseMatrix;
					localMatrix = Matrix.CreateRotationX(-1.570796f) * localMatrix;
					break;
				case MySymmetryAxisEnum.ZHalfX:
					localMatrix = Matrix.CreateRotationZ(3.141593f) * baseMatrix;
					localMatrix = Matrix.CreateRotationX(-1.570796f) * localMatrix;
					break;
				case MySymmetryAxisEnum.XHalfZ:
					localMatrix = Matrix.CreateRotationX(3.141593f) * baseMatrix;
					localMatrix = Matrix.CreateRotationZ(-1.570796f) * localMatrix;
					break;
				case MySymmetryAxisEnum.YHalfZ:
					localMatrix = Matrix.CreateRotationY(3.141593f) * baseMatrix;
					localMatrix = Matrix.CreateRotationZ(-1.570796f) * localMatrix;
					break;
				case MySymmetryAxisEnum.ZHalfZ:
					localMatrix = Matrix.CreateRotationZ(3.141593f) * baseMatrix;
					localMatrix = Matrix.CreateRotationZ(-1.570796f) * localMatrix;
					break;
				case MySymmetryAxisEnum.MinusHalfX:
					localMatrix = Matrix.CreateRotationX(1.570796f) * baseMatrix;
					break;
				case MySymmetryAxisEnum.MinusHalfY:
					localMatrix = Matrix.CreateRotationY(1.570796f) * baseMatrix;
					break;
				case MySymmetryAxisEnum.MinusHalfZ:
					localMatrix = Matrix.CreateRotationZ(1.570796f) * baseMatrix;
					break;
				case MySymmetryAxisEnum.HalfX:
					localMatrix = Matrix.CreateRotationX(-1.570796f) * baseMatrix;
					break;
				case MySymmetryAxisEnum.HalfY:
					localMatrix = Matrix.CreateRotationY(-1.570796f) * baseMatrix;
					break;
				case MySymmetryAxisEnum.HalfZ:
					localMatrix = Matrix.CreateRotationZ(-1.570796f) * baseMatrix;
					break;
				case MySymmetryAxisEnum.XMinusHalfZ:
					localMatrix = Matrix.CreateRotationX(3.141593f) * baseMatrix;
					localMatrix = Matrix.CreateRotationZ(1.570796f) * localMatrix;
					break;
				case MySymmetryAxisEnum.YMinusHalfZ:
					localMatrix = Matrix.CreateRotationY(3.141593f) * baseMatrix;
					localMatrix = Matrix.CreateRotationZ(1.570796f) * localMatrix;
					break;
				case MySymmetryAxisEnum.ZMinusHalfZ:
					localMatrix = Matrix.CreateRotationZ(3.141593f) * baseMatrix;
					localMatrix = Matrix.CreateRotationZ(1.570796f) * localMatrix;
					break;
				case MySymmetryAxisEnum.XMinusHalfX:
					localMatrix = Matrix.CreateRotationX(3.141593f) * baseMatrix;
					localMatrix = Matrix.CreateRotationX(1.570796f) * localMatrix;
					break;
				case MySymmetryAxisEnum.YMinusHalfX:
					localMatrix = Matrix.CreateRotationY(3.141593f) * baseMatrix;
					localMatrix = Matrix.CreateRotationX(1.570796f) * localMatrix;
					break;
				case MySymmetryAxisEnum.ZMinusHalfX:
					localMatrix = Matrix.CreateRotationZ(3.141593f) * baseMatrix;
					localMatrix = Matrix.CreateRotationX(1.570796f) * localMatrix;
					break;
				case MySymmetryAxisEnum.OffsetX:
				case MySymmetryAxisEnum.OffsetXOddTest:
					localMatrix = baseMatrix;
					break;
				default:
					localMatrix = baseMatrix;
					break;
			}
			return localMatrix;
		}


        public static void DrawSymmetryPlanes(MirrorMode mode, int val, IMyCubeGrid grid)
        {
            float value = val + (mode.HasFlag(MirrorMode.Offset) ? .5f : 0);

            Matrix m = grid.WorldMatrix;

            BoundingBox bb = grid.PositionComp.LocalAABB;
			bb.Inflate(grid.GridSize / 2);

			float gridSize = grid.GridSize;

            Vector3 center = new Vector3(0);

            if (mode.HasFlag(MirrorMode.X))
            {
                center.X = value;
                center.Y = bb.Center.Y / gridSize;
                center.Z = bb.Center.Z / gridSize;
                Utils.DrawPlane(grid.LocalCordsToWorld(center), m.Up * bb.HalfExtents.Y, m.Forward * bb.HalfExtents.Z, 255, 0, 0, 200);
            }
            else if (mode.HasFlag(MirrorMode.Y))
            {
                center.X = bb.Center.X / gridSize;
                center.Y = value;
                center.Z = bb.Center.Z / gridSize;
                Utils.DrawPlane(grid.LocalCordsToWorld(center), m.Right * bb.HalfExtents.X, m.Forward * bb.HalfExtents.Z, 0, 255, 0, 200);
            }
            else if (mode.HasFlag(MirrorMode.Z))
            {
                center.X = bb.Center.X / gridSize;
                center.Y = bb.Center.Y / gridSize;
                center.Z = value;
                Utils.DrawPlane(grid.LocalCordsToWorld(center), m.Up * bb.HalfExtents.Y, m.Right * bb.HalfExtents.X, 0, 0, 255, 200);
            }

        }

        public static Vector3I GetMirrorBlockPos(MirrorMode mode, int val, ref Vector3I block)
        {
            bool offset = mode.HasFlag(MirrorMode.Offset);
            switch (mode & ~MirrorMode.Offset)
            {
                case MirrorMode.X:
                    block.X -= ((block.X - val) * 2) - (offset ? 1 : 0);
                    break;
                case MirrorMode.Y:
                    block.Y -= ((block.Y - val) * 2) - (offset ? 1 : 0);
                    break;
                case MirrorMode.Z:
                    block.Z -= ((block.Z - val) * 2) - (offset ? 1 : 0);
                    break;
            }
            return block;
        }

        public static int GetMirrorValue(Vector3I pos, MirrorMode mode)
        {
            int value = 0;
            switch (mode & ~MirrorMode.Offset)
            {
                case MirrorMode.X:
                    value = pos.X;
                    break;
                case MirrorMode.Y:
                    value = pos.Y;
                    break;
                case MirrorMode.Z:
                    value = pos.Z;
                    break;
            }
            return value;
        }


    }
}
