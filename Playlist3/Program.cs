// This program allows me to run my BSTPlaylist and interact with the application
// Each of your playlists should also have a Program.cs file which will create a new
// Menu class and then call menu.Display() to show the program. menu.Display() should work
// with any of the playlists that you create.

// create the playlist
var myPlaylist = new BSTPlaylist();

// Add some initial songs (they'll be stored in BST order)
myPlaylist.AddSong(new Song() { Artist = "Queen", Length = 5.9, Title = "Bohemian Rhapsody" });
myPlaylist.AddSong(new Song() { Artist = "Eagles", Length = 6.5, Title = "Hotel California" });
myPlaylist.AddSong(new Song() { Artist = "Led Zeppelin", Length = 8.0, Title = "Stairway to Heaven" });
myPlaylist.AddSong(new Song() { Artist = "John Lennon", Length = 3.0, Title = "Imagine" });
myPlaylist.AddSong(new Song() { Artist = "The Beatles", Length = 4.2, Title = "Let It Be" });

// Show the playlist (will be in alphabetical order)
myPlaylist.ShowPlaylist();

// pass the playlist to the common Menu class
var menu = new Menu(myPlaylist);
// call Display on that newly created menu
menu.Display();