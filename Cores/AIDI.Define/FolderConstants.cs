using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class FolderConstants
    {
        public enum TypeRoleShares
        {
            All = 0,
            Object = 1
        }

        public enum Types
        {
            Sound = 0,
            Image = 1,
            Video = 2,
            Document = 3,
            _3D = 4
        }

        public enum ShareStatuses
        {
            Disable = 0,
            Enable = 1
        }

        public enum RefTypes
        {
            MonumentPrivate = 0
        }
    }
}
