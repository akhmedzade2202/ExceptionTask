using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExceptionsTask;


namespace ExceptionsTask
{
    public class MeetingSchedule
    {
        Meeting[] meetings = new Meeting[0];

        public void SetMeeting(string fullname, DateTime from, DateTime to)
        {
            if (from >= to)
            {
                throw new WrongDateIntervalException();
            }

            bool overlap = false;

            foreach (var m in meetings)
            {
                if (from < m.ToDate && to > m.FromDate)
                {
                    overlap = true;
                    break;
                }
            }

            if (overlap)
            {
                throw new ReservedDateIntervalException();
            }

            Meeting newMeeting = new Meeting(fullname, from, to);
            Meeting[] newArray = new Meeting[meetings.Length + 1];
            for (int i = 0; i < meetings.Length; i++)
            {
                newArray[i] = meetings[i];
            }
            newArray[newArray.Length - 1] = newMeeting;
            meetings = newArray;

            Console.WriteLine("Gorus ugurla elave olundu!");
        }

        public void ShowMeetings()
        {
            if (meetings.Length == 0)
            {
                Console.WriteLine("Hec bir gorus yoxdur.");
                return;
            }

            foreach (var meeting in meetings)
            {
                Console.WriteLine(meeting);
            }
        }



    }
}
     

