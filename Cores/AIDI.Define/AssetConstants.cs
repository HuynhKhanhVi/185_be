using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class AssetConstants
    {
        public enum Types
        {
            Department = 0,
            User = 1
        }

        public enum Statuses
        {
            NotUse = 0,
            Using = 1,
            SaveStorage = 2,
            Borrowed = 3,
            Fixing = 4,
            Damaged = 5,
            Liquidated = 6
        }
    }
}
