using TaskManager.Core;

namespace TaskManager.Tests;

public class TaskListTests
{
    [Fact]
    public void AddsAPendingTask()
    {
        var taskList = new TaskList();

        Assert.True(taskList.Add("  Buy bread "));

        Assert.Equal("Buy bread", taskList.All[0].Text);
        Assert.Equal(1, taskList.PendingCount);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void IgnoresEmptyText(string? text)
    {
        var taskList = new TaskList();

        Assert.False(taskList.Add(text));

        Assert.Empty(taskList.All);
    }

    [Fact]
    public void CompletingATaskLowersThePendingCount()
    {
        var taskList = new TaskList();
        taskList.Add("One");
        taskList.Add("Two");

        taskList.All[0].IsCompleted = true;

        Assert.Equal(1, taskList.PendingCount);
    }

    [Fact]
    public void DeletesOnlyTheGivenTask()
    {
        var taskList = new TaskList();
        taskList.Add("One");
        taskList.Add("Two");

        taskList.Delete(taskList.All[0].Id);

        var remaining = Assert.Single(taskList.All);
        Assert.Equal("Two", remaining.Text);
    }

    [Fact]
    public void FiltersByStatus()
    {
        var taskList = new TaskList();
        taskList.Add("One");
        taskList.Add("Two");
        taskList.All[0].IsCompleted = true;

        Assert.Equal(2, taskList.Filter(TaskFilter.All).Count());
        Assert.Equal("Two", Assert.Single(taskList.Filter(TaskFilter.Pending)).Text);
        Assert.Equal("One", Assert.Single(taskList.Filter(TaskFilter.Completed)).Text);
    }
}
