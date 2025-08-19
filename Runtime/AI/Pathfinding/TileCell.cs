using Priority_Queue;

using UnityEngine;

namespace Origine.Pathfinding
{
    public sealed class TileCell : FastPriorityQueueNode
    {
        public TileCell Parent { get; private set; }
        public int PositionX { get; private set; }
        public int PositionY { get; private set; }

        public Vector2Int Grid => new Vector2Int(PositionX, PositionY);

        public float GCost { get; set; }
        public float HCost { get; set; }

        public float FCost => GCost + HCost;

        public TileCellType TileType { get; private set; }
        public int Index { get; }

        public TileCell(int targetTileIndex, int targetPositionX, int targetPositionY)
        {
            Index = targetTileIndex;
            SetTilePostion(targetPositionX, targetPositionY);
        }

        public void SetParent(TileCell targetTile) => Parent = targetTile;

        private void SetTilePostion(int targetPositionX, int targetPOsitionY)
        {
            PositionX = targetPositionX;
            PositionY = targetPOsitionY;
        }

        public void SetType(TileCellType targetType)
        {
            if (TileType == targetType)
                return;

            TileType = targetType;
        }

        public override bool Equals(object obj)
        {
            TileCell otherTile = obj as TileCell;
            if (otherTile == null)
                return false;

            return Index == otherTile.Index;
        }

        public override int GetHashCode() => base.GetHashCode();
    }
}
