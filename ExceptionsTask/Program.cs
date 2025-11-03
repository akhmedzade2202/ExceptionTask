using ExceptionsTask;

internal class Program
{
    static void Main(string[] args)
    {
        MeetingSchedule schedule = new MeetingSchedule();

        try
        {
            schedule.SetMeeting("Amrah Ahmadzada",
                new DateTime(2025, 11, 5, 10, 0, 0),
                new DateTime(2025, 11, 5, 11, 0, 0));

            schedule.SetMeeting("Ali Aliyev",
                new DateTime(2025, 11, 5, 11, 30, 0),
                new DateTime(2025, 11, 5, 12, 30, 0));

            schedule.SetMeeting("Salam QAqa",
                new DateTime(2025, 11, 5, 10, 30, 0),
                new DateTime(2025, 11, 5, 11, 15, 0));
        }
        catch (WrongDateIntervalException ex)
        {
            Console.WriteLine($"Xeta: {ex.Message}");
        }
        catch (ReservedDateIntervalException ex)
        {
            Console.WriteLine($"Xeta: {ex.Message}");
        }

        Console.WriteLine("\nCari gorusler:");
        schedule.ShowMeetings();
    }
}

