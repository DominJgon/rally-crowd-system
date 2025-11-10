using System.Collections.Generic;
using UnityEngine;

namespace DominJgon.Crowd
{
    public class CrowdCell
    {
        private Vector2Int _cellIndex;
        private readonly HashSet<CrowdCharacter> _crowdCharactersInCell = new();


        public Vector2Int CellIndex => _cellIndex;
        public HashSet<CrowdCharacter> CrowdCharactersInCell => _crowdCharactersInCell;
        public void AddCrowdCharacter(CrowdCharacter crowdCharacter) => _crowdCharactersInCell.Add(crowdCharacter);

        public void RemoveCrowdCharacter(CrowdCharacter crowdCharacter) =>
            _crowdCharactersInCell.Remove(crowdCharacter);

        public CrowdCell(Vector2Int cellIndex) => _cellIndex = cellIndex;

        public static Vector2Int[] NeighbourCellIndices => new[]
        {
            //x, y -> clockwise
            new Vector2Int(0, 1),
            new Vector2Int(1, 1),
            new Vector2Int(1, 0),
            new Vector2Int(1, -1),
            new Vector2Int(0, -1),
            new Vector2Int(-1, -1),
            new Vector2Int(-1, 0),
            new Vector2Int(-1, -1),
        };
    }
}