using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace data_projrct
{
    public class operation
    {
        public string operatn { get; set; }
        public Word OldValue { get; set; }
        public Word wordData { get; set; }
        public operation(string operatn, Word wordData, Word oldValue)
        {
            this.operatn = operatn;
            this.wordData = wordData;
            OldValue = oldValue;
        }


    }
}
