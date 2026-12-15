using System;
using UnityEngine;

namespace CodeBase.Data
{
    [Serializable]
    public class WorldDate
    {
        public PositionOnLevel PositionOnLevel;

        public WorldDate(string initialLavel)
        {
            PositionOnLevel = new PositionOnLevel(initialLevel: initialLavel);
        }
    }
}