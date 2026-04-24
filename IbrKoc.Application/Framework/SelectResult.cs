using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbrKoc.Application.Framework
{
    public class SelectResult<T> : BaseResult
    {
        public IEnumerable<T> Rows { get; set; }
    }
}
