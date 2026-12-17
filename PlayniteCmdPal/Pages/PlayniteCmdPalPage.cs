// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See third-party/Microsoft-PowerToys-LICENSE.txt for the license text.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using PlayniteCmdPal.Core;
using PlayniteCmdPal.Playnite;
using static PlayniteCmdPal.GameListItems;

namespace PlayniteCmdPal;

internal sealed partial class PlayniteCmdPalPage : DynamicListPage, IDisposable
{
    private readonly PlayniteCatalogAdapter _catalog = new();
    private readonly FavoritesStore _favorites = FavoritesPreferences.Store;
    private readonly ArtworkIconLoader _artwork = new(artworkId => PlayniteCatalogAdapter.ResolveArtworkPath(artworkId));
    private readonly CatalogFilterState _filterState = new();
    private readonly EventHandler _favoritesChangedHandler;
    private readonly SynchronizationContext? _uiContext;
    private readonly FiltersPage _filtersPage;
    private readonly ListItem _companionPluginSetupItem = new(new CompanionPluginSetupPage())
    {
        Title = "Companion plugin setup",
        Subtitle = "Download and installation instructions",
        Icon = new IconInfo("\uE8A5"),
    };
    private readonly ListItem _refreshCatalogItem;
    private IListItem[] _items = [];
    // Keep command/item identities stable across catalog refreshes. Command Palette can
    // then retain the selected row when RaiseItemsChanged rebinds the list.
    private readonly Dictionary<PlayniteLibraryViewMode, ListItem> _viewModeItems = [];
    private readonly KeyedItemCache<ListItem> _gameItemsById = new();
    private ListItem? _filtersItem;
    private readonly PlayniteLibraryNavigationState _navigation = new();
    private readonly PlayniteLibraryRequestCoordinator _requests = new();
    private readonly System.Timers.Timer _recentRefreshTimer;
    private readonly object _requestGate = new();
    private static readonly object PreferencesSaveGate = new();
    private static long _preferencesWriteVersion;
    private bool _disposed;

    public PlayniteCmdPalPage()
    {
        _refreshCatalogItem = new ListItem(new RefreshCatalogCommand(RefreshCatalog))
        {
            Title = "Refresh Playnite catalog",
            Subtitle = "Reload your Playnite game library",
            Icon = new IconInfo("\uE72C"),
        };
        _uiContext = SynchronizationContext.Current;
        _filterState.RestoreSelections(CatalogFilterPreferences.Load());
        _filterState.FilterSelectionsChanged += OnFilterSelectionsChanged;
        _filtersPage = new FiltersPage(_filterState, () => BeginSearch());

        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        Title = "Playnite";
        Name = "Playnite";

        // Keep every view in sync when a game is pinned or unpinned. The subscription
        // keeps only a weak reference to this page and defers its refresh until after
        // the command dispatch that triggered it has returned.
        _favoritesChangedHandler = PageSupport.SubscribeToFavoritesChanges(this, static page => page.BeginSearch());
        _favorites.FavoritesChanged += _favoritesChangedHandler;

        _recentRefreshTimer = new System.Timers.Timer(TimeSpan.FromSeconds(10).TotalMilliseconds)
        {
            AutoReset = true,
        };
        _recentRefreshTimer.Elapsed += (_, _) => RefreshRecentlyPlayedView();
        _recentRefreshTimer.Start();
        _items = [CreateStatusItem("Loading your Playnite library…"), _refreshCatalogItem];
        BeginSearch();
    }

    public override void UpdateSearchText(string oldSearch, string newSearch)
    {
        BeginSearch(searchText: newSearch ?? string.Empty);
    }

    public override IListItem[] GetItems()
    {
        lock (_requestGate) return _items;
    }

    /// <summary>
    /// Raises the items-changed notification on the UI synchronization context so the
    /// Command Palette host processes it on the thread it expects.
    /// </summary>
    private void RaiseItemsChangedOnUIContext(int count) =>
        PageSupport.RaiseOnUiThread(_uiContext, () => RaiseItemsChanged(count));

    internal void RefreshCatalog()
    {
        BeginSearch(forceRefresh: true, preserveItems: true);
    }

    private void SetViewMode(PlayniteLibraryViewMode mode)
    {
        lock (_requestGate)
        {
            if (_disposed || !_navigation.SwitchView(mode))
                return;
        }

        // Keep the currently focused selector row in the list while the new view loads.
        // The final result set reuses the same selector/game item instances as well.
        BeginSearch(preserveItems: true);
    }

    private void RefreshRecentlyPlayedView()
    {
        if (Volatile.Read(ref _disposed))
            return;

        lock (_requestGate)
        {
            if (_navigation.Capture().ViewMode != PlayniteLibraryViewMode.RecentlyPlayed)
                return;
        }

        // Keep the populated list visible while polling; the previous Recently Played
        // page refreshed in the background without replacing results with a loading row.
        BeginSearch(preserveItems: true);
    }

    private void BeginSearch(
        bool forceRefresh = false,
        string? searchText = null,
        bool preserveItems = false)
    {
        int version;
        string query;
        PlayniteLibraryViewMode mode;
        CancellationToken cancellationToken;
        int count = 0;
        var refreshInterrupted = false;

        lock (_requestGate)
        {
            if (_disposed)
                return;

            if (!forceRefresh && _refreshCatalogItem.Subtitle == "Refreshing Playnite catalog…")
            {
                _refreshCatalogItem.Subtitle = "Refresh interrupted — select to retry";
                refreshInterrupted = true;
            }

            if (searchText is not null)
            {
                _navigation.SetSearchText(searchText);
            }

            var request = _requests.BeginRequest();
            version = request.Version;
            var navigation = _navigation.Capture();
            query = navigation.SearchText;
            mode = navigation.ViewMode;
            cancellationToken = request.CancellationToken;

            if (forceRefresh)
            {
                _refreshCatalogItem.Subtitle = "Refreshing Playnite catalog…";
            }

            if (!preserveItems)
            {
                var loadingItem = CreateStatusItem("Searching your Playnite library…");
                _items = string.IsNullOrWhiteSpace(query)
                    ? [_refreshCatalogItem, .. CreateViewItems(mode), loadingItem]
                    : [loadingItem, _refreshCatalogItem, .. CreateViewItems(mode)];
                count = _items.Length;
            }

            // Preserved-list notifications must report the retained rows. In particular,
            // a background request can interrupt an explicit refresh without replacing
            // _items, and the host must not be told that the list is empty.
            count = PageItemsChangedCount.ForBeginSearch(
                preserveItems,
                forceRefresh,
                refreshInterrupted,
                _items.Length,
                count);
        }

        // Notify outside the request lock: the host may synchronously re-enter GetItems.
        // Explicit refreshes update the row immediately; timer-driven refreshes keep the
        // current list untouched until the refreshed snapshot is ready.
        if (!preserveItems || forceRefresh || refreshInterrupted)
        {
            RaiseItemsChangedOnUIContext(count);
        }
        _ = LoadItemsAsync(version, query, mode, forceRefresh, cancellationToken);
    }

    private async Task LoadItemsAsync(
        int version,
        string query,
        PlayniteLibraryViewMode mode,
        bool forceRefresh,
        CancellationToken cancellationToken)
    {
        int count = 0;
        try
        {
            var catalog = forceRefresh
                ? await _catalog.RefreshAsync(cancellationToken)
                : await _catalog.GetAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();
            var companionPluginInstalled = CompanionPluginInstallationDetector.IsInstalled();

            // A normal search/pin refresh reuses validated artwork. Only an explicit
            // catalog refresh should invalidate artwork references and force disk resolution.
            if (forceRefresh)
            {
                _artwork.Invalidate();
            }

            // Reading favorites takes a cross-process file lock. Keep that I/O outside
            // the page request lock so GetItems() and view changes are never blocked by it.
            var favoriteIds = mode == PlayniteLibraryViewMode.Favorites
                ? _favorites.GetFavoriteIds()
                : Array.Empty<string>();
            cancellationToken.ThrowIfCancellationRequested();

            (IListItem[] Items, IReadOnlyList<(ListItem Item, GameEntry Game)> ArtworkItems) built;
            lock (_requestGate)
            {
                if (!_requests.IsCurrent(version) || cancellationToken.IsCancellationRequested)
                {
                    return;
                }

                // Do not reinterpret a transient unavailable catalog as an empty snapshot:
                // that would discard valid source/platform choices while the picker is open.
                if (catalog.IsAvailable)
                {
                    _filterState.UpdateCatalog(catalog.Games);
                }

                built = BuildItems(catalog, query, mode, favoriteIds, companionPluginInstalled);
                if (forceRefresh)
                {
                    _refreshCatalogItem.Subtitle = catalog.IsAvailable
                        ? catalog.Issue is null
                            ? "Library refreshed successfully"
                            : "Refresh failed — showing the last valid snapshot"
                        : "Refresh failed — catalog unavailable";
                }

                _items = built.Items;
                count = _items.Length;
            }

            RaiseItemsChangedOnUIContext(count);
            _ = LoadArtworkAsync(version, built.ArtworkItems, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // A newer query or explicit refresh superseded this request.
        }
        catch (Exception)
        {
            lock (_requestGate)
            {
                if (!_requests.IsCurrent(version) || cancellationToken.IsCancellationRequested)
                {
                    return;
                }

                if (forceRefresh)
                {
                    _refreshCatalogItem.Subtitle = "Refresh failed — select to retry";
                }

                var failureMessage = mode == PlayniteLibraryViewMode.Favorites
                    ? "Couldn't load Favorites. Check the local preferences file and Playnite catalog."
                    : "Couldn't read the Playnite catalog. Check the companion plugin and snapshot permissions.";
                var failureItem = CreateStatusItem(failureMessage + " Select Refresh Playnite catalog to retry.");
                failureItem.Icon = new IconInfo("\uE7BA");
                _items = string.IsNullOrWhiteSpace(query)
                    ? [_refreshCatalogItem, .. CreateViewItems(mode), failureItem]
                    : [failureItem, _refreshCatalogItem, .. CreateViewItems(mode)];
            }

            count = _items.Length;
            RaiseItemsChangedOnUIContext(count);
        }
    }

    private (IListItem[] Items, IReadOnlyList<(ListItem Item, GameEntry Game)> ArtworkItems) BuildItems(
        CatalogReadResult catalog,
        string query,
        PlayniteLibraryViewMode mode,
        IReadOnlyCollection<string> favoriteIds,
        bool companionPluginInstalled)
    {
        _companionPluginSetupItem.Subtitle = "Download and installation instructions";
        if (!catalog.IsAvailable)
        {
            if (!companionPluginInstalled)
            {
                // Do not expose library navigation or filters until the companion plugin
                // is installed and a catalog is available.
                var warningItem = CreateStatusItem(
                    "The required Playnite companion plugin was not detected. Select Companion plugin setup to download and install it.");
                warningItem.Icon = new IconInfo("\uE7BA");

                var missingPluginItems = new List<IListItem> { warningItem };
                AppendBottomItems(missingPluginItems, mode, companionPluginInstalled, includeNavigation: false);
                return (missingPluginItems.ToArray(), Array.Empty<(ListItem Item, GameEntry Game)>());
            }

            var message = catalog.Issue?.Message ?? "The Playnite catalog snapshot is unavailable.";
            var snapshotWarningItem = CreateStatusItem(
                message + " Keep Playnite running, then select Refresh Playnite catalog to retry.");
            snapshotWarningItem.Icon = new IconInfo("\uE7BA");
            var unavailableItems = new List<IListItem> { snapshotWarningItem };
            AppendBottomItems(unavailableItems, mode, companionPluginInstalled, includeNavigation: false);
            return (unavailableItems.ToArray(), Array.Empty<(ListItem Item, GameEntry Game)>());
        }

        // Game matches and status messages precede the navigation/action rows.
        // The setup row is shown only while the companion plugin is not detected.
        var items = new List<IListItem>();
        var statusItems = new List<IListItem>();
        var navigationAtTop = string.IsNullOrWhiteSpace(query);
        if (navigationAtTop)
        {
            AppendBottomItems(items, mode, companionPluginInstalled, includeNavigation: true);
        }
        if (catalog.IsStale)
        {
            statusItems.Add(CreateStatusItem("The Playnite catalog is over 24 hours old. Open Playnite to refresh it."));
        }

        if (catalog.Issue is not null)
        {
            statusItems.Add(CreateStatusItem("The latest catalog refresh failed. Showing the last valid snapshot; check the companion plugin and refresh."));
        }

        if (catalog.SkippedRecordCount > 0)
        {
            statusItems.Add(CreateStatusItem($"{catalog.SkippedRecordCount} invalid catalog entr{(catalog.SkippedRecordCount == 1 ? "y was" : "ies were")} skipped."));
        }

        // The catalog snapshot is authoritative when available. Prune rows for games
        // removed from Playnite, but keep cached rows across searches and view switches.
        _gameItemsById.RetainKeys(catalog.Games.Select(game => game.GameId));

        if (catalog.Games.Count == 0)
        {
            var emptyMessage = mode switch
            {
                PlayniteLibraryViewMode.Favorites => favoriteIds.Count == 0
                    ? "No favorites yet. Pin a game from its search result actions."
                    : "No saved favorites match this search in the current Playnite library.",
                PlayniteLibraryViewMode.RecentlyPlayed => RecentlyPlayedGames.GetEmptyState(
                    catalog.Games.Count,
                    catalog.SkippedRecordCount) == RecentlyPlayedEmptyState.NoUsableRecords
                    ? "No usable game records were found. Check the companion plugin and refresh the catalog."
                    : "Your Playnite library is empty. Add games in Playnite.",
                _ => "Your Playnite library is empty. Add games in Playnite, then use Refresh Playnite catalog.",
            };
            items.AddRange(statusItems);
            items.Add(CreateStatusItem(emptyMessage));
            if (!navigationAtTop)
            {
                AppendBottomItems(items, mode, companionPluginInstalled, includeNavigation: true);
            }
            return (items.ToArray(), Array.Empty<(ListItem Item, GameEntry Game)>());
        }
        var matches = PlayniteLibraryViews.Search(
            catalog.Games,
            mode,
            query,
            favoriteIds,
            _filterState.ToSearchFilters());

        if (matches.Count == 0)
        {
            string message;
            var hasActiveFilters = _filterState.ActiveFilterCount > 0;
            if (mode == PlayniteLibraryViewMode.Favorites)
            {
                message = favoriteIds.Count == 0
                    ? "No favorites yet. Pin a game from its search result actions."
                    : hasActiveFilters
                        ? string.IsNullOrWhiteSpace(query)
                            ? "No favorites match the selected filters. Clear one or more filters to see more games."
                            : $"No favorites match “{query.Trim()}” with the selected filters."
                        : "No saved favorites match this search in the current Playnite library.";
            }
            else if (mode == PlayniteLibraryViewMode.RecentlyPlayed)
            {
                var recentEmptyState = RecentlyPlayedGames.GetEmptyState(catalog.Games.Count, catalog.SkippedRecordCount);
                var hasRecentGames = RecentlyPlayedGames.Sort(catalog.Games).Count > 0;
                message = recentEmptyState switch
                {
                    RecentlyPlayedEmptyState.EmptyLibrary => "Your Playnite library is empty. Add games in Playnite.",
                    RecentlyPlayedEmptyState.NoUsableRecords => "No usable game records were found. Check the companion plugin and refresh the catalog.",
                    _ when !hasRecentGames => "No games have a recorded last-played date yet.",
                    _ when hasActiveFilters && string.IsNullOrWhiteSpace(query) => "No recently played games match the selected filters. Clear one or more filters to see more games.",
                    _ when hasActiveFilters => $"No recently played games match “{query.Trim()}” with the selected filters.",
                    _ when string.IsNullOrWhiteSpace(query) => "No recently played games match the current view.",
                    _ => $"No recently played games match “{query.Trim()}”.",
                };
            }
            else
            {
                message = hasActiveFilters
                    ? string.IsNullOrWhiteSpace(query)
                        ? "No games match the selected filters. Clear one or more filters to see more games."
                        : $"No games match “{query.Trim()}” with the selected filters. Clear a filter or change your search."
                    : string.IsNullOrWhiteSpace(query)
                        ? "No games are available in the current catalog."
                        : $"No games match “{query.Trim()}”.";
            }

            items.AddRange(statusItems);
            items.Add(CreateStatusItem(message));
            if (!navigationAtTop)
            {
                AppendBottomItems(items, mode, companionPluginInstalled, includeNavigation: true);
            }
            return (items.ToArray(), Array.Empty<(ListItem Item, GameEntry Game)>());
        }

        var duplicateTitleGames = mode == PlayniteLibraryViewMode.RecentlyPlayed
            ? RecentlyPlayedGames.Sort(catalog.Games)
            : matches;
        var duplicateIds = duplicateTitleGames
            .GroupBy(game => game.Title, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .SelectMany(group => group.Select(game => game.GameId))
            .ToHashSet(StringComparer.Ordinal);

        var artworkItems = new List<(ListItem Item, GameEntry Game)>();
        foreach (var game in matches)
        {
            // Recently Played historically shows source/platform and duplicate-title
            // identity only; keep installation status exclusive to Search and Favorites.
            var subtitle = BuildMetadata(
                game,
                includeInstalledState: mode != PlayniteLibraryViewMode.RecentlyPlayed,
                includeIdTag: duplicateIds.Contains(game.GameId));

            var item = _gameItemsById.GetOrAdd(
                game.GameId,
                () => new ListItem(new LaunchGameCommand(game.GameId))
                {
                    Icon = ArtworkIconLoader.FallbackIcon,
                });

            // Update the existing row instead of replacing it. Its command identity remains
            // stable, allowing the host to preserve selection across list refreshes.
            item.Title = game.Title;
            item.Subtitle = subtitle;
            item.Tags = mode == PlayniteLibraryViewMode.RecentlyPlayed && game.LastActivity.HasValue
                ? [new Tag(RecentlyPlayedGames.FormatRelativeLastPlayed(game.LastActivity.Value, DateTimeOffset.UtcNow))]
                : [];
            item.MoreCommands =
            [
                new CommandContextItem(new ShowGameDetailsCommand(game.GameId)),
                new CommandContextItem(new ToggleFavoriteCommand(_favorites, game.GameId)),
            ];

            items.Add(item);
            artworkItems.Add((item, game));
        }

        items.AddRange(statusItems);
        if (!navigationAtTop)
        {
            AppendBottomItems(items, mode, companionPluginInstalled, includeNavigation: true);
        }
        return (items.ToArray(), artworkItems);
    }

    private void AppendBottomItems(
        List<IListItem> items,
        PlayniteLibraryViewMode mode,
        bool companionPluginInstalled,
        bool includeNavigation)
    {
        items.Add(_refreshCatalogItem);
        if (!companionPluginInstalled)
        {
            items.Add(_companionPluginSetupItem);
        }

        if (includeNavigation)
        {
            items.AddRange(CreateViewItems(mode));
        }
    }

    private async Task LoadArtworkAsync(
        int version,
        IReadOnlyList<(ListItem Item, GameEntry Game)> artworkItems,
        CancellationToken cancellationToken)
    {
        if (artworkItems.Count == 0) return;

        try
        {
            await Parallel.ForEachAsync(
                artworkItems,
                new ParallelOptions { MaxDegreeOfParallelism = 4, CancellationToken = cancellationToken },
                async (entry, token) =>
                {
                    try
                    {
                        var icon = await _artwork.GetIconAsync(entry.Game, token).ConfigureAwait(false);
                        token.ThrowIfCancellationRequested();

                        var updated = false;
                        int itemsCount = 0;
                        lock (_requestGate)
                        {
                            // Do not mutate objects belonging to an obsolete search request.
                            if (!_requests.IsCurrent(version) || token.IsCancellationRequested)
                            {
                                return;
                            }

                            entry.Item.Icon = icon ?? ArtworkIconLoader.FallbackIcon;
                            updated = true;
                            itemsCount = _items.Length;
                        }

                        if (updated)
                        {
                            RaiseItemsChangedOnUIContext(itemsCount);
                        }
                    }
                    catch (OperationCanceledException) when (token.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception)
                    {
                        // A failure for one row must not prevent artwork for other rows.
                    }
                }).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // A newer query replaced this result set.
        }
    }

    private List<IListItem> CreateViewItems(PlayniteLibraryViewMode mode)
    {
        // Keep the view selector order stable. The extension SDK does not expose
        // the host ListView's SelectedItem/SelectedIndex, so the semantic active view
        // cannot drive the native keyboard-selection accent from this page.
        return
        [
            CreatePlayniteLibraryViewModeItem(PlayniteLibraryViewMode.Search),
            CreatePlayniteLibraryViewModeItem(PlayniteLibraryViewMode.RecentlyPlayed),
            CreatePlayniteLibraryViewModeItem(PlayniteLibraryViewMode.Favorites),
            CreateFiltersItem(),
        ];
    }

    private ListItem CreatePlayniteLibraryViewModeItem(PlayniteLibraryViewMode mode)
    {
        var title = mode switch
        {
            PlayniteLibraryViewMode.Search => "Search games",
            PlayniteLibraryViewMode.RecentlyPlayed => "Recently played",
            PlayniteLibraryViewMode.Favorites => "Favorites",
            _ => throw new ArgumentOutOfRangeException(nameof(mode)),
        };
        var icon = mode switch
        {
            PlayniteLibraryViewMode.Search => new IconInfo("\uE721"),
            PlayniteLibraryViewMode.RecentlyPlayed => new IconInfo("\uE823"),
            PlayniteLibraryViewMode.Favorites => new IconInfo("\uE734"),
            _ => ArtworkIconLoader.FallbackIcon,
        };

        if (!_viewModeItems.TryGetValue(mode, out var item))
        {
            item = new ListItem(new SwitchViewCommand(this, mode))
            {
                Title = title,
                Icon = icon,
            };
            _viewModeItems.Add(mode, item);
        }

        item.Subtitle = _navigation.Capture().ViewMode == mode ? "Current view" : string.Empty;
        return item;
    }

    private void OnFilterSelectionsChanged(object? sender, EventArgs e)
    {
        // Catalog metadata can prune stale selections while LoadItemsAsync holds the page
        // request gate. Never perform filesystem I/O synchronously from this event: capture
        // an immutable snapshot and serialize only the newest pending write on the thread pool.
        var selection = _filterState.CaptureSelections();
        var version = Interlocked.Increment(ref _preferencesWriteVersion);
        _ = Task.Run(() =>
        {
            lock (PreferencesSaveGate)
            {
                if (version == Volatile.Read(ref _preferencesWriteVersion))
                    CatalogFilterPreferences.Save(selection);
            }
        });
    }

    private ListItem CreateFiltersItem()
    {
        var count = _filterState.ActiveFilterCount;
        _filtersItem ??= new ListItem(_filtersPage)
        {
            Icon = new IconInfo("\uE71C"),
        };
        _filtersItem.Title = count == 0 ? "Filters" : $"Filters ({count})";
        _filtersItem.Subtitle = count == 0 ? "Installed status · source · platform" : "Active · Select to edit";
        return _filtersItem;
    }

    public void Dispose()
    {
        lock (_requestGate)
        {
            if (_disposed)
                return;

            _disposed = true;
            _requests.Dispose();
        }

        _recentRefreshTimer.Dispose();
        _filtersPage.Dispose();
        _filterState.FilterSelectionsChanged -= OnFilterSelectionsChanged;

        // Flush the final snapshot synchronously during page disposal so an immediate
        // Command Palette close cannot discard the last queued preference write.
        Interlocked.Increment(ref _preferencesWriteVersion);
        lock (PreferencesSaveGate)
        {
            CatalogFilterPreferences.Save(_filterState.CaptureSelections());
        }
    }

    private sealed partial class SwitchViewCommand : InvokableCommand
    {
        private readonly PlayniteCmdPalPage _page;
        private readonly PlayniteLibraryViewMode _mode;

        public SwitchViewCommand(PlayniteCmdPalPage page, PlayniteLibraryViewMode mode)
        {
            _page = page;
            _mode = mode;
        }

        public override string Name => _mode switch
        {
            PlayniteLibraryViewMode.Search => "Show search games",
            PlayniteLibraryViewMode.RecentlyPlayed => "Show recently played games",
            PlayniteLibraryViewMode.Favorites => "Show favorites",
            _ => "Switch Playnite view",
        };

        public override CommandResult Invoke()
        {
            _page.SetViewMode(_mode);
            return CommandResult.KeepOpen();
        }
    }
}
