using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Attributes.Excels
{
    public class ExcelColumnDisplayNameAttribute : Attribute
    {
        private string _displayName;

        public ExcelColumnDisplayNameAttribute(string displayName)
        {
            this._displayName = displayName;
        }

        public string DisplayName
        {
            get
            {
                return _displayName;
            }
            set
            {
                _displayName = value;
            }
        }
    }
}
