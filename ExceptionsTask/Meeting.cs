using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionsTask
{
    public class Meeting
    {
        public string FullName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public Meeting(string full, DateTime from, DateTime to)
        {
            FullName = full;
            FromDate = from;
            ToDate = to;
        }

        public override string ToString()
        {
            return $"{FullName}: {FromDate} - {ToDate}";
        }
    }
}
