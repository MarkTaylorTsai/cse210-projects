using Cse210.Final.Foundation1;
using Cse210.Final.Foundation2;
using Cse210.Final.Foundation3;
using Cse210.Final.Foundation4;
using PersonalAssistance.Services;
using PersonalAssistance.Tasks;
using Address = Cse210.Final.Foundation2.Address;
using EventAddress = Cse210.Final.Foundation3.Address;

namespace Cse210.Projects.Tests;

public class FinalTests
{
    [Fact]
    public void Foundation1_VideoCountsCommentsAndFormatsLength()
    {
        var video = new Video("Title", "Author", 425);
        video.AddComment(new Comment("Amy", "Nice"));
        video.AddComment(new Comment("Ben", "Great"));

        Assert.Equal(2, video.GetNumberOfComments());
        Assert.Equal("7:05", video.GetFormattedLength());
        Assert.Contains("  - Amy: Nice", video.GetDisplayText());
    }

    [Fact]
    public void Foundation2_DomesticAndInternationalTotals()
    {
        var domestic = new Order(new Customer("A", new Address("1 St", "Rexburg", "ID", "USA")));
        domestic.AddProduct(new Product("Notebook", "NB-1", 3.50m, 4));
        var international = new Order(new Customer("B", new Address("2 Rd", "Taipei", "Taipei", "Taiwan")));
        international.AddProduct(new Product("Mouse", "WM-1", 24m, 1));

        Assert.Equal(19.00m, domestic.GetTotalPrice());
        Assert.Equal(59.00m, international.GetTotalPrice());
        Assert.Equal("Notebook (ID: NB-1)", domestic.GetPackingLabel());
        Assert.Equal("B\n2 Rd\nTaipei, Taipei\nTaiwan", international.GetShippingLabel());
    }

    [Fact]
    public void Foundation3_EventsShowStandardFullAndShortDetails()
    {
        var lecture = new Lecture("ML 101", "Intro talk", new DateTime(2026, 3, 12, 19, 0, 0), new EventAddress("525 S Center St", "Rexburg", "ID", "USA"), "Dr. Kim", 120);
        var picnic = new OutdoorGathering("Picnic", "Food", new DateTime(2026, 5, 2, 11, 0, 0), new EventAddress("200 Park Ave", "Provo", "UT", "USA"), "Sunny");

        Assert.Contains("Date: Thursday, March 12, 2026", lecture.GetStandardDetails());
        Assert.Contains("Time: 7:00 PM", lecture.GetStandardDetails());
        Assert.Contains("Speaker: Dr. Kim\nCapacity: 120", lecture.GetFullDetails());
        Assert.Equal("Lecture: ML 101 on Thursday, March 12, 2026", lecture.GetShortDescription());
        Assert.Contains("Weather forecast: Sunny", picnic.GetFullDetails());
        Assert.DoesNotContain("Weather", picnic.GetStandardDetails());
    }

    [Fact]
    public void Foundation4_ActivitiesComputeDistanceSpeedPace()
    {
        var date = new DateTime(2026, 11, 3);

        var running = new Running(date, 30, 3.0);
        Assert.Equal(6.0, running.GetSpeed(), 6);
        Assert.Equal(10.0, running.GetPace(), 6);
        Assert.Equal("03 Nov 2026 Running (30 min): Distance 3.0 miles, Speed 6.0 mph, Pace 10.00 min per mile", running.GetSummary());

        var cycling = new Cycling(date, 45, 12.0);
        Assert.Equal(9.0, cycling.GetDistance(), 6);
        Assert.Equal(5.0, cycling.GetPace(), 6);

        var swimming = new Swimming(date, 40, 30);
        Assert.Equal(0.93, swimming.GetDistance(), 6);
    }

    [Fact]
    public void FinalProject_RemindsOncePerTaskWithinWindow()
    {
        var now = new DateTime(2026, 12, 14, 9, 0, 0);
        var manager = new TaskManager();
        manager.AddTask(new SpiritualTask("Prayer", "", now.AddMinutes(10)));
        manager.AddTask(new AcademicTask("Study", "Chapter 5", now.AddMinutes(60), "Math 101"));
        var messages = new List<string>();
        using var service = new NotificationService(manager, clock: () => now, notify: messages.Add);

        Assert.Equal(1, service.CheckForUpcomingTasks());
        Assert.Equal(0, service.CheckForUpcomingTasks());
        Assert.Equal("Reminder: 'Prayer' starts in 10 minutes.", Assert.Single(messages));
    }

    [Fact]
    public void FinalProject_CompletedTasksAreNotReminded()
    {
        var now = DateTime.Now;
        var manager = new TaskManager();
        manager.AddTask(new SpiritualTask("Prayer", "", now.AddMinutes(5)));
        Assert.True(manager.CompleteTask("prayer"));

        Assert.Empty(manager.TakeDueReminders(now, TimeSpan.FromMinutes(15)));
        Assert.True(manager.RemoveTask("PRAYER"));
        Assert.False(manager.RemoveTask("Prayer"));
    }

    [Fact]
    public void FinalProject_TaskStoreRoundTrips()
    {
        var when = new DateTime(2026, 12, 20, 18, 30, 0);
        var study = new AcademicTask("Study", "Chapter 5", when, "Math 101");
        study.MarkComplete();

        List<ScheduledTask> loaded = TaskStore.FromJson(TaskStore.ToJson(new ScheduledTask[] { study, new SpiritualTask("Prayer", "", when) }));

        var academic = Assert.IsType<AcademicTask>(loaded[0]);
        Assert.Equal("Math 101", academic.CourseName);
        Assert.True(academic.IsCompleted);
        Assert.Equal(when, academic.ScheduledTime);
        Assert.IsType<SpiritualTask>(loaded[1]);
        Assert.Throws<FormatException>(() => TaskStore.FromJson("[{\"kind\":\"other\"}]"));
    }

    [Theory]
    [InlineData("30", 2026, 12, 14, 9, 30)]
    [InlineData("18:45", 2026, 12, 14, 18, 45)]
    [InlineData("2026-12-20 07:05", 2026, 12, 20, 7, 5)]
    public void FinalProject_TimeParserAcceptsMinutesAndTimes(string text, int y, int mo, int d, int h, int mi)
    {
        var now = new DateTime(2026, 12, 14, 9, 0, 0);

        Assert.True(TimeParser.TryParse(text, now, out DateTime result));
        Assert.Equal(new DateTime(y, mo, d, h, mi, 0), result);
    }

    [Fact]
    public void FinalProject_TimeParserRejectsGarbage()
    {
        Assert.False(TimeParser.TryParse("tomorrow-ish", DateTime.Now, out _));
    }
}
