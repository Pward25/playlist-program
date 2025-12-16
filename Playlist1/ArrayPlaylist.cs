using System;
using System.Collections.Generic;

public class Playlist
{
    private List<string> songs;
    private int currentIndex;

    public Playlist()
    {
        songs = new List<string>();
        currentIndex = 0;
    }

    public void AddSong(string song)
    {
        if (string.IsNullOrWhiteSpace(song))
        {
            Console.WriteLine("Error: Song name cannot be empty.");
            return;
        }
        songs.Add(song);
        Console.WriteLine($"Added: {song}");
    }

    public void RemoveSong(string song)
    {
        if (songs.Remove(song))
        {
            Console.WriteLine($"Removed: {song}");
            // Adjust current index if needed
            if (currentIndex >= songs.Count && songs.Count > 0)
            {
                currentIndex = songs.Count - 1;
            }
            else if (songs.Count == 0)
            {
                currentIndex = 0;
            }
        }
        else
        {
            Console.WriteLine($"Song not found: {song}");
        }
    }

    public void PlayNext()
    {
        if (songs.Count == 0)
        {
            Console.WriteLine("Playlist is empty. Add some songs first!");
            return;
        }

        Console.WriteLine($"Now playing: {songs[currentIndex]}");
        currentIndex++;

        if (currentIndex >= songs.Count)
        {
            currentIndex = 0;
            Console.WriteLine("Reached end of playlist. Starting over from the beginning.");
        }
    }

    public void MoveSongUp(string song)
    {
        int index = songs.IndexOf(song);
        
        if (index == -1)
        {
            Console.WriteLine($"Song not found: {song}");
            return;
        }
        
        if (index == 0)
        {
            Console.WriteLine($"{song} is already at the top of the playlist.");
            return;
        }

        // Swap with the song above
        songs[index] = songs[index - 1];
        songs[index - 1] = song;
        Console.WriteLine($"Moved up: {song}");
    }

    public void MoveSongDown(string song)
    {
        int index = songs.IndexOf(song);
        
        if (index == -1)
        {
            Console.WriteLine($"Song not found: {song}");
            return;
        }
        
        if (index == songs.Count - 1)
        {
            Console.WriteLine($"{song} is already at the bottom of the playlist.");
            return;
        }

        // Swap with the song below
        songs[index] = songs[index + 1];
        songs[index + 1] = song;
        Console.WriteLine($"Moved down: {song}");
    }

    public void ShowPlaylist()
    {
        if (songs.Count == 0)
        {
            Console.WriteLine("Playlist is empty.");
            return;
        }

        Console.WriteLine("\n=== Current Playlist ===");
        for (int i = 0; i < songs.Count; i++)
        {
            string marker = (i == currentIndex) ? "► " : "  ";
            Console.WriteLine($"{marker}{i + 1}. {songs[i]}");
        }
        Console.WriteLine("========================\n");
    }

    public int Count => songs.Count;
}