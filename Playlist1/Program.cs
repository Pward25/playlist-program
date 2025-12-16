// Create the playlist
Playlist myPlaylist = new Playlist();

// Add some initial songs
myPlaylist.AddSong("Bohemian Rhapsody - Queen");
myPlaylist.AddSong("Hotel California - Eagles");
myPlaylist.AddSong("Stairway to Heaven - Led Zeppelin");
myPlaylist.AddSong("Imagine - John Lennon");

// Show the playlist
myPlaylist.ShowPlaylist();

// Pass the playlist to the common Menu class
Menu menu = new Menu(myPlaylist);

// Call Display on that newly created menu
menu.Display();