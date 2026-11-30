namespace PlayniteCmdPal.Core;

/// <summary>
/// Calculates the item count sent with a page-change notification when a search starts.
/// </summary>
public static class PageItemsChangedCount
{
    public static int ForBeginSearch(
        bool preserveItems,
        bool forceRefresh,
        bool refreshInterrupted,
        int retainedItemCount,
        int replacementItemCount)
    {
        if (!preserveItems)
            return replacementItemCount;

        return forceRefresh || refreshInterrupted ? retainedItemCount : 0;
    }
}
