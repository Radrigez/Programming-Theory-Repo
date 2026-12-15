using System;

namespace CodeBase.Data
{
    [Serializable]
    public class PlayerProgress
    {
        public WorldDate WorldDate;

        public PlayerProgress(string initialLevel)
        {
            WorldDate = new WorldDate(initialLavel: initialLevel);
        }
    }
}