using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ExceptionsTask
{
    public class ReservedDateIntervalException : Exception
    {
        public ReservedDateIntervalException()
            : base("Bu tarix intervalinda artiw gorus movcyddur!") { }
    }

    public class WrongDateIntervalException : Exception
    {
        public WrongDateIntervalException()
            : base("FromDate ToDate-den kicik olmalidir!") { }
    }
}

