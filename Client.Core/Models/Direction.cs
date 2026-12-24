using System;
using Client.Main.MathTypes;
using System.Numerics;
namespace Client.Main.Models
{
    public enum Direction
    {
        West = 0,
        SouthWest = 1,
        South = 2,
        SouthEast = 3,
        East = 4,
        NorthEast = 5,
        North = 6,
        NorthWest = 7
    }

    public static class DirectionExtensions
    {
        public static Vector3 ToAngle(this Direction direction)
        {
            return direction switch
            {
                Direction.West => new Vector3(0, 0, MathHelper.ToRadians(-45)),
                Direction.SouthWest => new Vector3(0, 0, MathHelper.ToRadians(0)),
                Direction.South => new Vector3(0, 0, MathHelper.ToRadians(45)),
                Direction.SouthEast => new Vector3(0, 0, MathHelper.ToRadians(90)),
                Direction.East => new Vector3(0, 0, MathHelper.ToRadians(135)),
                Direction.NorthEast => new Vector3(0, 0, MathHelper.ToRadians(180)),
                Direction.North => new Vector3(0, 0, MathHelper.ToRadians(225)),
                Direction.NorthWest => new Vector3(0, 0, MathHelper.ToRadians(270)),
                _ => Vector3.Zero,
            };
        }

        public static Direction FromAngle(float angleRadians)
        {
            // 将角度规范化到 0 到 2*PI 之间。
            angleRadians = MathHelper.WrapAngle(angleRadians);
            if (angleRadians < 0) angleRadians += MathHelper.TwoPi;

            // 转换为角度（0-360）以便除法计算。
            float degrees = MathHelper.ToDegrees(angleRadians);

            // 每个方向覆盖 45 度；偏移 22.5 度可使方向区间居中。
            int index = (int)System.Math.Floor((degrees + 22.5f) / 45.0f) % 8;

            // 顺序：W(0)、SW(1)、S(2)、SE(3)、E(4)、NE(5)、N(6)、NW(7)。
            // 客户端使用不同顺序；需要时可参考此映射转换为类似服务端的方向。
            // 对客户端朝向而言，可以采用更直观的约定：
            // 角度 0（XNA 中的东方）在地图上可能对应东北方向。
            // 需要结合玩家 Angle.Z 的实际视觉解释仔细核对。
            return (Direction)index; // This is a direct mapping. Adjust if visual rotation differs. //TODO: wrong angle
        }

        /// <summary>
        /// 将给定角度（弧度）映射为最接近的 Direction 值。
        /// </summary>
        /// <param name="angle">旋转角度，单位为弧度。</param>
        /// <returns>最接近的 Direction 枚举值。</returns>
        public static Direction GetDirectionFromAngle(float angle)
        {
            // 将角度从弧度转换为角度制，并规范化到 [0,360)。
            float degrees = MathHelper.ToDegrees(angle);
            if (degrees < 0)
                degrees += 360;

            // 加上半个区间（22.5）再除以 45，以确定最接近的索引（0-7）。
            int index = (int)Math.Floor((degrees + 22.5f) / 45f) % 8;

            // 映射顺序：索引 0 为 SouthWest（0°），1 为 South（45°），2 为 SouthEast（90°），
            // 3 为 East（135°），4 为 NorthEast（180°），5 为 North（225°），6 为 NorthWest（270°），7 为 West（315°）。
            Direction[] mapping =
            [
                Direction.SouthWest,
                Direction.South,
                Direction.SouthEast,
                Direction.East,
                Direction.NorthEast,
                Direction.North,
                Direction.NorthWest,
                Direction.West
            ];

            return mapping[index];
        }

        /// <summary>
        /// 计算从起始地块到目标地块的游戏方向。
        /// </summary>
        /// <param name="fromTile">起始地块位置。</param>
        /// <param name="toTile">目标地块位置。</param>
        /// <returns>对应的 Direction 枚举值。</returns>
        public static Direction GetDirectionFromTileDifference(Vector2 fromTile, Vector2 toTile)
        {
            int dx = (int)(toTile.X - fromTile.X);
            int dy = (int)(toTile.Y - fromTile.Y);

            // 规范化方向向量，确保地块相距较远时仍只表示方向。
            int normDx = Math.Sign(dx);
            int normDy = Math.Sign(dy);

            return (normDx, normDy) switch
            {
                (-1, 0) => Direction.West,
                (-1, 1) => Direction.SouthWest,
                (0, 1) => Direction.South,
                (1, 1) => Direction.SouthEast,
                (1, 0) => Direction.East,
                (1, -1) => Direction.NorthEast,
                (0, -1) => Direction.North,
                (-1, -1) => Direction.NorthWest,
                // 当 dx 和 dy 都为 0（例如目标位于同一地块）时使用默认值，
                // 也用于其他未预期的组合；默认南向或保持当前方向可能更合适。
                _ => Direction.South // Or handle as no change / keep current direction
            };
        }

        /// <summary>
        /// 根据移动增量（targetTile - currentTile）确定 Direction 枚举值。
        /// 此逻辑复现 WalkerObject.OnLocationChanged 中的隐式映射。
        /// 假定采用标准地块地图坐标：+X 为东（右），+Y 为南（下）。
        /// </summary>
        /// <param name="dx">X 地块坐标增量（target.X - player.X）。</param>
        /// <param name="dy">Y 地块坐标增量（target.Y - player.Y）。</param>
        /// <returns>用于视觉朝向的 Direction 枚举值。</returns>
        public static Direction GetDirectionFromMovementDelta(int dx, int dy)
        {
            // 此映射必须与 WalkerObject.OnLocationChanged 中的隐式映射保持一致，
            // 其中 (newX - oldX) 为 dx，(newY - oldY) 为 dy。
            if (dx < 0 && dy < 0) return Direction.West;        // Moving/Facing grid NW -> Visual West (-45 deg / Top-Left screen)
            if (dx == 0 && dy < 0) return Direction.SouthWest;   // Moving/Facing grid N  -> Visual SouthWest (0 deg / Left-Down screen)
            if (dx > 0 && dy < 0) return Direction.South;       // Moving/Facing grid NE -> Visual South (45 deg / Down screen)
            if (dx < 0 && dy == 0) return Direction.NorthWest;   // Moving/Facing grid W  -> Visual NorthWest (270 deg / Left-Up screen)
            if (dx > 0 && dy == 0) return Direction.SouthEast;   // Moving/Facing grid E  -> Visual SouthEast (90 deg / Right-Down screen)
            if (dx < 0 && dy > 0) return Direction.North;       // Moving/Facing grid SW -> Visual North (225 deg / Up-Right screen)
            if (dx == 0 && dy > 0) return Direction.NorthEast;   // Moving/Facing grid S  -> Visual NorthEast (180 deg / Right-Up screen)
            if (dx > 0 && dy > 0) return Direction.East;        // Moving/Facing grid SE -> Visual East (135 deg / Up-Right screen corner)

            // dx 和 dy 都为 0（目标与玩家位于同一地块）时使用默认值。
            return Direction.South; // Or consider returning current direction, or another default.
        }
    }
}
