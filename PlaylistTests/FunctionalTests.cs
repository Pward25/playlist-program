
using NUnit.Framework;

// Base class for shared functional test logic
public abstract class FunctionalTestBase
{
    // Abstract method that each test class will implement to return their specific playlist
    protected abstract IPlaylist CreatePlaylist();

    // Test adding a song to an empty playlist
    [Test]
    public void TestAddSong()
    {
        var playlist = CreatePlaylist();
        var song = new Song() { Artist = "Rick Astley", Length = 1.2, Title = "Never Gonna Give You Up" };
        
        playlist.AddSong(song);
        
        Assert.That(playlist.Length(), Is.EqualTo(1));
    }

    // Test adding multiple songs
    [Test]
    public void TestAddMultipleSongs()
    {
        var playlist = CreatePlaylist();
        var song1 = new Song() { Artist = "Queen", Length = 5.9, Title = "Bohemian Rhapsody" };
        var song2 = new Song() { Artist = "Eagles", Length = 6.5, Title = "Hotel California" };
        var song3 = new Song() { Artist = "Led Zeppelin", Length = 8.0, Title = "Stairway to Heaven" };
        
        playlist.AddSong(song1);
        playlist.AddSong(song2);
        playlist.AddSong(song3);
        
        Assert.That(playlist.Length(), Is.EqualTo(3));
    }

    // Test adding a null song
    [Test]
    public void TestAddNullSong()
    {
        var playlist = CreatePlaylist();
        
        playlist.AddSong(null);
        
        Assert.That(playlist.Length(), Is.EqualTo(0));
    }

    // Test removing a song that exists
    [Test]
    public void TestRemoveSong()
    {
        var playlist = CreatePlaylist();
        var song = new Song() { Artist = "Rick Astley", Length = 1.2, Title = "Never Gonna Give You Up" };
        playlist.AddSong(song);
        
        Assert.That(playlist.RemoveSong(new Song() { Title = "Never Gonna Give You Up" }), Is.True);
        Assert.That(playlist.Length(), Is.EqualTo(0));
    }

    // Test removing a song that doesn't exist
    [Test]
    public void TestRemoveSongNotInPlaylist()
    {
        var playlist = CreatePlaylist();
        var song = new Song() { Artist = "Rick Astley", Length = 1.2, Title = "Never Gonna Give You Up" };
        playlist.AddSong(song);
        
        Assert.That(playlist.RemoveSong(new Song() { Title = "Always Gonna Give You Up" }), Is.False);
        Assert.That(playlist.Length(), Is.EqualTo(1));
    }

    // Test removing from an empty playlist
    [Test]
    public void TestRemoveFromEmptyPlaylist()
    {
        var playlist = CreatePlaylist();
        var song = new Song() { Artist = "Queen", Length = 5.9, Title = "Bohemian Rhapsody" };
        
        Assert.That(playlist.RemoveSong(song), Is.False);
        Assert.That(playlist.Length(), Is.EqualTo(0));
    }

    // Test PlayNext on an empty playlist
    [Test]
    public void TestPlayNextEmptyPlaylist()
    {
        var playlist = CreatePlaylist();
        
        var result = playlist.PlayNext();
        
        Assert.That(result, Is.Null);
    }

    // Test PlayNext advances through songs
    [Test]
    public void TestPlayNextAdvancesThroughSongs()
    {
        var playlist = CreatePlaylist();
        var song1 = new Song() { Artist = "Queen", Length = 5.9, Title = "Bohemian Rhapsody" };
        var song2 = new Song() { Artist = "Eagles", Length = 6.5, Title = "Hotel California" };
        playlist.AddSong(song1);
        playlist.AddSong(song2);
        
        var firstSong = playlist.PlayNext();
        var secondSong = playlist.PlayNext();
        
        Assert.That(firstSong, Is.EqualTo(song1));
        Assert.That(secondSong, Is.EqualTo(song2));
    }

    // Test PlayNext returns null after all songs played
    [Test]
    public void TestPlayNextReturnsNullAfterAllSongs()
    {
        var playlist = CreatePlaylist();
        var song = new Song() { Artist = "Rick Astley", Length = 1.2, Title = "Never Gonna Give You Up" };
        playlist.AddSong(song);
        
        var firstPlay = playlist.PlayNext();
        var secondPlay = playlist.PlayNext();
        
        Assert.That(firstPlay, Is.EqualTo(song));
        Assert.That(secondPlay, Is.Null);
    }

    // Test Reset functionality
    [Test]
    public void TestReset()
    {
        var playlist = CreatePlaylist();
        var song1 = new Song() { Artist = "Queen", Length = 5.9, Title = "Bohemian Rhapsody" };
        var song2 = new Song() { Artist = "Eagles", Length = 6.5, Title = "Hotel California" };
        playlist.AddSong(song1);
        playlist.AddSong(song2);
        
        playlist.PlayNext();
        playlist.PlayNext();
        
        playlist.Reset();
        var firstSongAfterReset = playlist.PlayNext();
        
        Assert.That(firstSongAfterReset, Is.EqualTo(song1));
    }

    // Test moving a song up from middle position
    [Test]
    public void TestMoveSongUpFromMiddle()
    {
        var playlist = CreatePlaylist();
        var song1 = new Song() { Artist = "Queen", Length = 5.9, Title = "Bohemian Rhapsody" };
        var song2 = new Song() { Artist = "Eagles", Length = 6.5, Title = "Hotel California" };
        var song3 = new Song() { Artist = "Led Zeppelin", Length = 8.0, Title = "Stairway to Heaven" };
        playlist.AddSong(song1);
        playlist.AddSong(song2);
        playlist.AddSong(song3);
        
        Assert.That(playlist.MoveSongUp(new Song() { Title = "Hotel California" }), Is.True);
        Assert.That(playlist.Length(), Is.EqualTo(3));
    }

    // Test moving a song up from first position
    [Test]
    public void TestMoveSongUpFromFirstPosition()
    {
        var playlist = CreatePlaylist();
        var song1 = new Song() { Artist = "Queen", Length = 5.9, Title = "Bohemian Rhapsody" };
        var song2 = new Song() { Artist = "Eagles", Length = 6.5, Title = "Hotel California" };
        playlist.AddSong(song1);
        playlist.AddSong(song2);
        
        Assert.That(playlist.MoveSongUp(new Song() { Title = "Bohemian Rhapsody" }), Is.False);
        Assert.That(playlist.Length(), Is.EqualTo(2));
    }

    // Test moving a non-existent song up
    [Test]
    public void TestMoveSongUpNonExistent()
    {
        var playlist = CreatePlaylist();
        var song1 = new Song() { Artist = "Queen", Length = 5.9, Title = "Bohemian Rhapsody" };
        playlist.AddSong(song1);
        
        Assert.That(playlist.MoveSongUp(new Song() { Title = "Hotel California" }), Is.False);
        Assert.That(playlist.Length(), Is.EqualTo(1));
    }

    // Test moving a song down from middle position
    [Test]
    public void TestMoveSongDownFromMiddle()
    {
        var playlist = CreatePlaylist();
        var song1 = new Song() { Artist = "Queen", Length = 5.9, Title = "Bohemian Rhapsody" };
        var song2 = new Song() { Artist = "Eagles", Length = 6.5, Title = "Hotel California" };
        var song3 = new Song() { Artist = "Led Zeppelin", Length = 8.0, Title = "Stairway to Heaven" };
        playlist.AddSong(song1);
        playlist.AddSong(song2);
        playlist.AddSong(song3);
        
        Assert.That(playlist.MoveSongDown(new Song() { Title = "Hotel California" }), Is.True);
        Assert.That(playlist.Length(), Is.EqualTo(3));
    }

    // Test moving a song down from last position
    [Test]
    public void TestMoveSongDownFromLastPosition()
    {
        var playlist = CreatePlaylist();
        var song1 = new Song() { Artist = "Queen", Length = 5.9, Title = "Bohemian Rhapsody" };
        var song2 = new Song() { Artist = "Eagles", Length = 6.5, Title = "Hotel California" };
        playlist.AddSong(song1);
        playlist.AddSong(song2);
        
        Assert.That(playlist.MoveSongDown(new Song() { Title = "Hotel California" }), Is.False);
        Assert.That(playlist.Length(), Is.EqualTo(2));
    }

    // Test moving a non-existent song down
    [Test]
    public void TestMoveSongDownNonExistent()
    {
        var playlist = CreatePlaylist();
        var song1 = new Song() { Artist = "Queen", Length = 5.9, Title = "Bohemian Rhapsody" };
        playlist.AddSong(song1);
        
        Assert.That(playlist.MoveSongDown(new Song() { Title = "Hotel California" }), Is.False);
        Assert.That(playlist.Length(), Is.EqualTo(1));
    }

    // Test ShowPlaylist on empty playlist
    [Test]
    public void TestShowPlaylistEmpty()
    {
        var playlist = CreatePlaylist();
        
        Assert.DoesNotThrow(() => playlist.ShowPlaylist());
    }

    // Test ShowPlaylist with songs
    [Test]
    public void TestShowPlaylistWithSongs()
    {
        var playlist = CreatePlaylist();
        var song1 = new Song() { Artist = "Queen", Length = 5.9, Title = "Bohemian Rhapsody" };
        var song2 = new Song() { Artist = "Eagles", Length = 6.5, Title = "Hotel California" };
        playlist.AddSong(song1);
        playlist.AddSong(song2);
        
        Assert.DoesNotThrow(() => playlist.ShowPlaylist());
    }

    // Test Length method starts at zero
    [Test]
    public void TestLengthNewPlaylist()
    {
        var playlist = CreatePlaylist();
        
        Assert.That(playlist.Length(), Is.EqualTo(0));
    }
}


