// This Playlist class uses a custom Linked List to manage songs
// It implements all the required methods for adding, removing, playing, 
// and reordering songs in the playlist

using System;

// Node class for the linked list
public class SongNode
{
    public Song Data { get; set; }
    public SongNode? Next { get; set; }

    public SongNode(Song song)
    {
        Data = song;
        Next = null;
    }
}

public class LinkedListPlaylist : IPlaylist
{
    // Head of the linked list
    private SongNode? head;
    private SongNode? currentNode;
    private int count;

    // Constructor
    public LinkedListPlaylist()
    {
        head = null;
        currentNode = null;
        count = 0;
    }

    // Add a song to the playlist
    public void AddSong(Song song)
    {
        if (song == null)
        {
            Console.WriteLine("Error: Song cannot be null.");
            return;
        }

        SongNode newNode = new SongNode(song);

        // If list is empty, new node becomes head
        if (head == null)
        {
            head = newNode;
            currentNode = head;
        }
        else
        {
            // Traverse to the end and add new node
            SongNode temp = head;
            while (temp.Next != null)
            {
                temp = temp.Next;
            }
            temp.Next = newNode;
        }

        count++;
        Console.WriteLine($"Added: {song.Title} by {song.Artist}");
    }

    // Remove a song from the playlist
    public bool RemoveSong(Song song)
    {
        if (song == null || song.Title == null)
        {
            Console.WriteLine("Error: Invalid song.");
            return false;
        }

        if (head == null)
        {
            Console.WriteLine($"Song not found: {song.Title}");
            return false;
        }

        // If head node matches
        if (head.Data.Title == song.Title)
        {
            Console.WriteLine($"Removed: {head.Data.Title} by {head.Data.Artist}");
            
            // Adjust currentNode if it was pointing to head
            if (currentNode == head)
            {
                currentNode = head.Next;
            }
            
            head = head.Next;
            count--;
            return true;
        }

        // Search for the node to remove
        SongNode? prev = head;
        SongNode? current = head.Next;

        while (current != null)
        {
            if (current.Data.Title == song.Title)
            {
                Console.WriteLine($"Removed: {current.Data.Title} by {current.Data.Artist}");
                
                // Adjust currentNode if it was pointing to this node
                if (currentNode == current)
                {
                    currentNode = current.Next;
                }
                
                prev.Next = current.Next;
                count--;
                return true;
            }
            prev = current;
            current = current.Next;
        }

        Console.WriteLine($"Song not found: {song.Title}");
        return false;
    }

    // Play the next song in the playlist
    public Song? PlayNext()
    {
        if (head == null || currentNode == null)
        {
            Console.WriteLine("No more songs to play.");
            return null;
        }

        Song currentSong = currentNode.Data;
        Console.WriteLine($"Now playing: {currentSong.Title} by {currentSong.Artist}");
        
        currentNode = currentNode.Next;

        return currentSong;
    }

    // Reset the playlist to start from the beginning
    public void Reset()
    {
        currentNode = head;
        Console.WriteLine("Playlist reset to beginning.");
    }

    // Move a song up one position in the playlist
    public bool MoveSongUp(Song song)
    {
        if (song == null || song.Title == null)
        {
            Console.WriteLine("Error: Invalid song.");
            return false;
        }

        if (head == null)
        {
            Console.WriteLine($"Song not found: {song.Title}");
            return false;
        }

        // Can't move head up
        if (head.Data.Title == song.Title)
        {
            Console.WriteLine($"{song.Title} is already at the top of the playlist.");
            return false;
        }

        // Need to find the node before the previous node, the previous node, and current node
        SongNode? beforePrev = null;
        SongNode? prev = head;
        SongNode? current = head.Next;

        while (current != null)
        {
            if (current.Data.Title == song.Title)
            {
                // Swap current with prev by changing links
                if (beforePrev != null)
                {
                    beforePrev.Next = current;
                }
                else
                {
                    // prev is head, so current becomes new head
                    head = current;
                }

                prev.Next = current.Next;
                current.Next = prev;

                Console.WriteLine($"Moved up: {song.Title}");
                return true;
            }

            beforePrev = prev;
            prev = current;
            current = current.Next;
        }

        Console.WriteLine($"Song not found: {song.Title}");
        return false;
    }

    // Move a song down one position in the playlist
    public bool MoveSongDown(Song song)
    {
        if (song == null || song.Title == null)
        {
            Console.WriteLine("Error: Invalid song.");
            return false;
        }

        if (head == null)
        {
            Console.WriteLine($"Song not found: {song.Title}");
            return false;
        }

        // Special case: moving head down
        if (head.Data.Title == song.Title)
        {
            if (head.Next == null)
            {
                Console.WriteLine($"{song.Title} is already at the bottom of the playlist.");
                return false;
            }

            SongNode temp = head;
            head = head.Next;
            temp.Next = head.Next;
            head.Next = temp;

            Console.WriteLine($"Moved down: {song.Title}");
            return true;
        }

        // Find the node to move down
        SongNode? prev = head;
        SongNode? current = head.Next;

        while (current != null)
        {
            if (current.Data.Title == song.Title)
            {
                if (current.Next == null)
                {
                    Console.WriteLine($"{song.Title} is already at the bottom of the playlist.");
                    return false;
                }

                // Swap current with next
                SongNode next = current.Next;
                prev.Next = next;
                current.Next = next.Next;
                next.Next = current;

                Console.WriteLine($"Moved down: {song.Title}");
                return true;
            }

            prev = current;
            current = current.Next;
        }

        Console.WriteLine($"Song not found: {song.Title}");
        return false;
    }

    // Display the entire playlist
    public void ShowPlaylist()
    {
        if (head == null)
        {
            Console.WriteLine("Playlist is empty.");
            return;
        }

        SongNode? temp = head;
        int position = 1;

        while (temp != null)
        {
            string marker = (temp == currentNode) ? "► " : "  ";
            Console.WriteLine($"{marker}{position}. {temp.Data.Title} by {temp.Data.Artist} ({temp.Data.Length}s)");
            temp = temp.Next;
            position++;
        }
    }

    // Returns the number of songs in the playlist
    public int Length()
    {
        return count;
    }
}