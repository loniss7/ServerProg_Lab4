namespace ServerProg_Lab5.ViewModels;

public class UpcomingEventViewModel
{
    public int PostId { get; set; }
    public string MonthAbbr { get; set; } = string.Empty;
    public int Day { get; set; }
    public string Title { get; set; } = string.Empty;
    public string LocationAndTime { get; set; } = string.Empty;
}
