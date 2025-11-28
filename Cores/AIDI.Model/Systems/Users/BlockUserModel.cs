using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AIDI.Define.UserConstants;

namespace AIDI.Model.Systems.Users
{
    public class BlockUserModel
    {
        public BlockTypes BlockType { get; set; }

        public string UserID { get; set; }

        public int Times { get; set; }
    }
}
