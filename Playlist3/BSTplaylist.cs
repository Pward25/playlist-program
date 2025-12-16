// This Playlist class uses a Binary Search Tree to manage songs
// Songs are ordered alphabetically by title for fast searching
// It implements all the required methods for adding, removing, playing, 
// and reordering songs in the playlist

using System;
using System.Collections.Generic;

// Node class for the BST
public class BSTNode
{
    public Song Data { get; set; }
    public BSTNode? Left { get; set; }
    public BSTNode? Right { get; set; }

    public BSTNode(Song song)
    {
        Data = song;
        Left = null;
        Right = null;
    }
}

public class BSTPlaylist : IPlaylist
{
    // Root of the BST
    private BSTNode? root;
    
    // List to maintain play order (in-order traversal result)
    private List<Song> playOrder;
    private int currentIndex;
    private int count;

    // Constructor
    public BSTPlaylist()
    {
        root = null;
        playOrder = new List<Song>();
        currentIndex = 0;
        count = 0;
    }

    // Add a song to the BST
    public void AddSong(Song song)
    {
        if (song == null || song.Title == null)
        {
            Console.WriteLine("Error: Song cannot be null.");
            return;
        }

        root = InsertRecursive(root, song);
        count++;
        RebuildPlayOrder();
        Console.WriteLine($"Added: {song.Title} by {song.Artist}");
    }

    // Helper method to insert a song recursively
    private BSTNode InsertRecursive(BSTNode? node, Song song)
    {
        if (node == null)
        {
            return new BSTNode(song);
        }

        int comparison = string.Compare(song.Title, node.Data.Title, StringComparison.OrdinalIgnoreCase);
        
        if (comparison < 0)
        {
            node.Left = InsertRecursive(node.Left, song);
        }
        else if (comparison > 0)
        {
            node.Right = InsertRecursive(node.Right, song);
        }
        // If equal, we could handle duplicates by adding to a list, but for now we'll just replace
        
        return node;
    }

    // Remove a song from the BST
    public bool RemoveSong(Song song)
    {
        if (song == null || song.Title == null)
        {
            Console.WriteLine("Error: Invalid song.");
            return false;
        }

        int oldCount = count;
        root = DeleteRecursive(root, song.Title);
        
        if (count < oldCount)
        {
            RebuildPlayOrder();
            
            // Adjust current index if needed
            if (currentIndex >= playOrder.Count && playOrder.Count > 0)
            {
                currentIndex = playOrder.Count - 1;
            }
            else if (playOrder.Count == 0)
            {
                currentIndex = 0;
            }
            
            Console.WriteLine($"Removed: {song.Title}");
            return true;
        }
        
        Console.WriteLine($"Song not found: {song.Title}");
        return false;
    }

    // Helper method to delete a node recursively
    private BSTNode? DeleteRecursive(BSTNode? node, string title)
    {
        if (node == null)
        {
            return null;
        }

        int comparison = string.Compare(title, node.Data.Title, StringComparison.OrdinalIgnoreCase);
        
        if (comparison < 0)
        {
            node.Left = DeleteRecursive(node.Left, title);
        }
        else if (comparison > 0)
        {
            node.Right = DeleteRecursive(node.Right, title);
        }
        else
        {
            // Node found, delete it
            count--;
            
            // Case 1: No children
            if (node.Left == null && node.Right == null)
            {
                return null;
            }
            
            // Case 2: One child
            if (node.Left == null)
            {
                return node.Right;
            }
            if (node.Right == null)
            {
                return node.Left;
            }
            
            // Case 3: Two children
            // Find the minimum node in the right subtree (in-order successor)
            BSTNode minNode = FindMin(node.Right);
            node.Data = minNode.Data;
            node.Right = DeleteRecursive(node.Right, minNode.Data.Title);
            count++; // Adjust count since we're replacing, not actually deleting
        }
        
        return node;
    }

    // Find the minimum node in a subtree
    private BSTNode FindMin(BSTNode node)
    {
        while (node.Left != null)
        {
            node = node.Left;
        }
        return node;
    }

    // Rebuild the play order list using in-order traversal
    private void RebuildPlayOrder()
    {
        playOrder.Clear();
        InOrderTraversal(root);
    }

    // In-order traversal to get songs in alphabetical order
    private void InOrderTraversal(BSTNode? node)
    {
        if (node == null) return;
        
        InOrderTraversal(node.Left);
        playOrder.Add(node.Data);
        InOrderTraversal(node.Right);
    }

    // Play the next song in alphabetical order
    public Song? PlayNext()
    {
        if (playOrder.Count == 0 || currentIndex >= playOrder.Count)
        {
            Console.WriteLine("No more songs to play.");
            return null;
        }

        Song currentSong = playOrder[currentIndex];
        Console.WriteLine($"Now playing: {currentSong.Title} by {currentSong.Artist}");
        currentIndex++;

        return currentSong;
    }

    // Reset the playlist to start from the beginning
    public void Reset()
    {
        currentIndex = 0;
        Console.WriteLine("Playlist reset to beginning.");
    }

    // Move a song up one position in the play order
    public bool MoveSongUp(Song song)
    {
        if (song == null || song.Title == null)
        {
            Console.WriteLine("Error: Invalid song.");
            return false;
        }

        // Find the song in play order
        int index = -1;
        for (int i = 0; i < playOrder.Count; i++)
        {
            if (playOrder[i].Title == song.Title)
            {
                index = i;
                break;
            }
        }

        if (index == -1)
        {
            Console.WriteLine($"Song not found: {song.Title}");
            return false;
        }

        if (index == 0)
        {
            Console.WriteLine($"{song.Title} is already at the top of the playlist.");
            return false;
        }

        // Swap with the song above
        Song temp = playOrder[index];
        playOrder[index] = playOrder[index - 1];
        playOrder[index - 1] = temp;
        
        Console.WriteLine($"Moved up: {song.Title}");
        return true;
    }

    // Move a song down one position in the play order
    public bool MoveSongDown(Song song)
    {
        if (song == null || song.Title == null)
        {
            Console.WriteLine("Error: Invalid song.");
            return false;
        }

        // Find the song in play order
        int index = -1;
        for (int i = 0; i < playOrder.Count; i++)
        {
            if (playOrder[i].Title == song.Title)
            {
                index = i;
                break;
            }
        }

        if (index == -1)
        {
            Console.WriteLine($"Song not found: {song.Title}");
            return false;
        }

        if (index == playOrder.Count - 1)
        {
            Console.WriteLine($"{song.Title} is already at the bottom of the playlist.");
            return false;
        }

        // Swap with the song below
        Song temp = playOrder[index];
        playOrder[index] = playOrder[index + 1];
        playOrder[index + 1] = temp;
        
        Console.WriteLine($"Moved down: {song.Title}");
        return true;
    }

    // Display the entire playlist in play order
    public void ShowPlaylist()
    {
        if (playOrder.Count == 0)
        {
            Console.WriteLine("Playlist is empty.");
            return;
        }

        for (int i = 0; i < playOrder.Count; i++)
        {
            string marker = (i == currentIndex) ? "► " : "  ";
            Console.WriteLine($"{marker}{i + 1}. {playOrder[i].Title} by {playOrder[i].Artist} ({playOrder[i].Length}s)");
        }
    }

    // Search for a song by title (uses BST search - O(log n) average)
    public Song? SearchByTitle(string title)
    {
        return SearchRecursive(root, title);
    }

    // Helper method to search recursively
    private Song? SearchRecursive(BSTNode? node, string title)
    {
        if (node == null)
        {
            return null;
        }

        int comparison = string.Compare(title, node.Data.Title, StringComparison.OrdinalIgnoreCase);
        
        if (comparison == 0)
        {
            return node.Data;
        }
        else if (comparison < 0)
        {
            return SearchRecursive(node.Left, title);
        }
        else
        {
            return SearchRecursive(node.Right, title);
        }
    }

    // Returns the number of songs in the playlist
    public int Length()
    {
        return count;
    }
}