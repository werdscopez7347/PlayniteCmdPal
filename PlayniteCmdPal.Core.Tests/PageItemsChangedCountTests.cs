using Xunit;

namespace PlayniteCmdPal.Core.Tests;

public sealed class PageItemsChangedCountTests
{
    [Fact]
    public void InterruptedExplicitRefreshNotifiesWithRetainedItemCount()
    {
        const int retainedItemCount = 7;

        var count = PageItemsChangedCount.ForBeginSearch(
            preserveItems: true,
            forceRefresh: false,
            refreshInterrupted: true,
            retainedItemCount: retainedItemCount,
            replacementItemCount: 0);

        Assert.Equal(retainedItemCount, count);
    }

    [Fact]
    public void PreservedBackgroundRefreshDoesNotRequestAnImmediateNotification()
    {
        var count = PageItemsChangedCount.ForBeginSearch(
            preserveItems: true,
            forceRefresh: false,
            refreshInterrupted: false,
            retainedItemCount: 7,
            replacementItemCount: 0);

        Assert.Equal(0, count);
    }

    [Fact]
    public void ReplacingItemsNotifiesWithReplacementItemCount()
    {
        var count = PageItemsChangedCount.ForBeginSearch(
            preserveItems: false,
            forceRefresh: false,
            refreshInterrupted: false,
            retainedItemCount: 2,
            replacementItemCount: 4);

        Assert.Equal(4, count);
    }
}
