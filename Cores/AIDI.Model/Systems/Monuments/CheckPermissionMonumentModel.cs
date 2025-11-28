using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.Monuments
{
    public class CheckPermissionMonumentModel
    {
        public bool? IsView { get; set; }

        public bool? IsDelete { get; set; }

        public bool? IsUpdate { get; set; }

        public bool? IsApprove { get; set; }

        public bool? IsNotApprove { get; set; }

        public bool? IsRedo { get; set; }

        public bool? IsPublic { get; set; }

        public bool? IsDirector { get; set; }

        public bool? IsRequestApproval { get; set; }
    }
}
