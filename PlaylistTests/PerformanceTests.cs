using NUnit.Framework;
using System.Diagnostics;

// Base class for shared performance test logic
public abstract class PerformanceTestBase
{
    // Abstract method that each test class will implement to return their specific playlist
    protected abstract IPlaylist CreatePlaylist();
    protected abstract string PlaylistName();

    // Test adding songs to a small playlist (10 songs)
    [Test]
    public void TestAddSmallPlaylist()
    {
        var playlist = CreatePlaylist();
        var stopwatch = Stopwatch.StartNew();
        
        for (int i = 0; i < 10; i++)
        {
            var song = new Song() { Artist = $"Artist {i}", Length = 3.5, Title = $"Song {i}" };
            playlist.AddSong(song);
        }
        
        stopwatch.Stop();
        Console.WriteLine($"[{PlaylistName()}] Time to add 10 songs: {stopwatch.ElapsedMilliseconds}ms");
        Assert.That(playlist.Length(), Is.EqualTo(10));
    }

    // Test adding songs to a large playlist (10,000 songs)
    [Test]
    public void TestAddLargePlaylist()
    {
        var playlist = CreatePlaylist();
        var stopwatch = Stopwatch.StartNew();
        
        for (int i = 0; i < 10000; i++)
        {
            var song = new Song() { Artist = $"Artist {i}", Length = 3.5, Title = $"Song {i}" };
            playlist.AddSong(song);
        }
        
        stopwatch.Stop();
        Console.WriteLine($"[{PlaylistName()}] Time to add 10,000 songs: {stopwatch.ElapsedMilliseconds}ms");
        Assert.That(playlist.Length(), Is.EqualTo(10000));
    }

    // Test removing songs from a small playlist (10 songs)
    [Test]
    public void TestRemoveSmallPlaylist()
    {
        var playlist = CreatePlaylist();
        
        for (int i = 0; i < 10; i++)
        {
            var song = new Song() { Artist = $"Artist {i}", Length = 3.5, Title = $"Song {i}" };
            playlist.AddSong(song);
        }
        
        var stopwatch = Stopwatch.StartNew();
        
        for (int i = 0; i < 10; i++)
        {
            playlist.RemoveSong(new Song() { Title = $"Song {i}" });
        }
        
        stopwatch.Stop();
        Console.WriteLine($"[{PlaylistName()}] Time to remove 10 songs: {stopwatch.ElapsedMilliseconds}ms");
        Assert.That(playlist.Length(), Is.EqualTo(0));
    }

    // Test removing songs from a large playlist (10,000 songs)
    [Test]
    public void TestRemoveLargePlaylist()
    {
        var playlist = CreatePlaylist();
        
        for (int i = 0; i < 10000; i++)
        {
            var song = new Song() { Artist = $"Artist {i}", Length = 3.5, Title = $"Song {i}" };
            playlist.AddSong(song);
        }
        
        var stopwatch = Stopwatch.StartNew();
        
        for (int i = 0; i < 10000; i++)
        {
            playlist.RemoveSong(new Song() { Title = $"Song {i}" });
        }
        
        stopwatch.Stop();
        Console.WriteLine($"[{PlaylistName()}] Time to remove 10,000 songs: {stopwatch.ElapsedMilliseconds}ms");
        Assert.That(playlist.Length(), Is.EqualTo(0));
    }

    // Test moving songs in a small playlist (10 songs)
    [Test]
    public void TestMoveSongsSmallPlaylist()
    {
        var playlist = CreatePlaylist();
        
        for (int i = 0; i < 10; i++)
        {
            var song = new Song() { Artist = $"Artist {i}", Length = 3.5, Title = $"Song {i}" };
            playlist.AddSong(song);
        }
        
        var stopwatch = Stopwatch.StartNew();
        
        for (int i = 0; i < 5; i++)
        {
            playlist.MoveSongUp(new Song() { Title = $"Song {i + 1}" });
            playlist.MoveSongDown(new Song() { Title = $"Song {i}" });
        }
        
        stopwatch.Stop();
        Console.WriteLine($"[{PlaylistName()}] Time to move 10 songs: {stopwatch.ElapsedMilliseconds}ms");
        Assert.That(playlist.Length(), Is.EqualTo(10));
    }

    // Test moving songs in a large playlist (10,000 songs)
    [Test]
    public void TestMoveSongsLargePlaylist()
    {
        var playlist = CreatePlaylist();
        
        for (int i = 0; i < 10000; i++)
        {
            var song = new Song() { Artist = $"Artist {i}", Length = 3.5, Title = $"Song {i}" };
            playlist.AddSong(song);
        }
        
        var stopwatch = Stopwatch.StartNew();
        
        for (int i = 0; i < 5000; i++)
        {
            playlist.MoveSongUp(new Song() { Title = $"Song {i + 1}" });
            playlist.MoveSongDown(new Song() { Title = $"Song {i}" });
        }
        
        stopwatch.Stop();
        Console.WriteLine($"[{PlaylistName()}] Time to move 10,000 songs: {stopwatch.ElapsedMilliseconds}ms");
        Assert.That(playlist.Length(), Is.EqualTo(10000));
    }

    // Comparison test - shows performance difference between small and large playlists
    [Test]
    public void TestPerformanceComparison()
    {
        Console.WriteLine($"\n=== Performance Comparison for {PlaylistName()} ===");
        
        // Small playlist operations
        var smallPlaylist = CreatePlaylist();
        
        var smallAddWatch = Stopwatch.StartNew();
        for (int i = 0; i < 10; i++)
        {
            var song = new Song() { Artist = $"Artist {i}", Length = 3.5, Title = $"Song {i}" };
            smallPlaylist.AddSong(song);
        }
        smallAddWatch.Stop();
        
        var smallMoveWatch = Stopwatch.StartNew();
        for (int i = 0; i < 5; i++)
        {
            smallPlaylist.MoveSongUp(new Song() { Title = $"Song {i + 1}" });
        }
        smallMoveWatch.Stop();
        
        var smallRemoveWatch = Stopwatch.StartNew();
        for (int i = 0; i < 10; i++)
        {
            smallPlaylist.RemoveSong(new Song() { Title = $"Song {i}" });
        }
        smallRemoveWatch.Stop();
        
        // Large playlist operations
        var largePlaylist = CreatePlaylist();
        
        var largeAddWatch = Stopwatch.StartNew();
        for (int i = 0; i < 10000; i++)
        {
            var song = new Song() { Artist = $"Artist {i}", Length = 3.5, Title = $"Song {i}" };
            largePlaylist.AddSong(song);
        }
        largeAddWatch.Stop();
        
        var largeMoveWatch = Stopwatch.StartNew();
        for (int i = 0; i < 5000; i++)
        {
            largePlaylist.MoveSongUp(new Song() { Title = $"Song {i + 1}" });
        }
        largeMoveWatch.Stop();
        
        var largeRemoveWatch = Stopwatch.StartNew();
        for (int i = 0; i < 10000; i++)
        {
            largePlaylist.RemoveSong(new Song() { Title = $"Song {i}" });
        }
        largeRemoveWatch.Stop();
        
        // Display results
        Console.WriteLine("\nSmall Playlist (10 songs):");
        Console.WriteLine($"  Add:    {smallAddWatch.ElapsedMilliseconds}ms");
        Console.WriteLine($"  Move:   {smallMoveWatch.ElapsedMilliseconds}ms");
        Console.WriteLine($"  Remove: {smallRemoveWatch.ElapsedMilliseconds}ms");
        
        Console.WriteLine("\nLarge Playlist (10,000 songs):");
        Console.WriteLine($"  Add:    {largeAddWatch.ElapsedMilliseconds}ms");
        Console.WriteLine($"  Move:   {largeMoveWatch.ElapsedMilliseconds}ms");
        Console.WriteLine($"  Remove: {largeRemoveWatch.ElapsedMilliseconds}ms");
        
        Console.WriteLine("\nPerformance Ratio (Large/Small):");
        double addRatio = smallAddWatch.ElapsedMilliseconds > 0 ? (double)largeAddWatch.ElapsedMilliseconds / smallAddWatch.ElapsedMilliseconds : 0;
        double moveRatio = smallMoveWatch.ElapsedMilliseconds > 0 ? (double)largeMoveWatch.ElapsedMilliseconds / smallMoveWatch.ElapsedMilliseconds : 0;
        double removeRatio = smallRemoveWatch.ElapsedMilliseconds > 0 ? (double)largeRemoveWatch.ElapsedMilliseconds / smallRemoveWatch.ElapsedMilliseconds : 0;
        
        Console.WriteLine($"  Add:    {addRatio:F2}x");
        Console.WriteLine($"  Move:   {moveRatio:F2}x");
        Console.WriteLine($"  Remove: {removeRatio:F2}x");
        Console.WriteLine("==============================\n");
        
        Assert.Pass("Performance comparison completed successfully");
    }
}