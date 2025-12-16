# Playlist Report

## Give background and context

A playlist needs to store songs in order and support operations like adding songs, removing songs, playing the next song, and moving songs up or down in the list.

## Talk about the implementation and performance of your playlist with an Array / List

### Implementation

I used C#'s `List<Song>` which is a dynamic array. It stores songs in order and keeps track of the current position with a `currentIndex` variable.

### Performance

**AddSong** - Very fast (O(1) usually)
- Just adds to the end of the list
- Takes about the same time for 10 or 10,000 songs

**RemoveSong** - Slower for large playlists (O(n))
- Has to find the song first
- Then shift all songs after it
- Noticeably slower with 10,000 songs

**MoveSongUp/Down** - Slower for large playlists (O(n))
- Has to search through the list to find the song
- The swap itself is fast, but finding takes time

**PlayNext** - Very fast (O(1))
- Just looks up the song by index
- Same speed regardless of playlist size

**ShowPlaylist** - Gets slower with more songs (O(n))
- Has to print every song
- This is expected and acceptable

### Pros and Cons

**Pros:**
- Simple to understand and code
- Very fast for playing songs in order
- Fast for adding new songs
- Good for shuffle (easy to randomly access songs)

**Cons:**
- Slow to remove songs from large playlists
- Slow to find and move specific songs

## Talk about the implementation and performance of your playlist with a Linked List

### Implementation

I used a custom singly linked list with a `SongNode` class. Each node contains a Song and a pointer to the next node. The playlist keeps track of the `head` (first node) and `currentNode` (for playing) plus a count variable.

### Performance

**AddSong - O(n)**
- Must traverse to the end of the list to add
- Gets slower as the playlist grows
- Much slower than Array/List for large playlists

**RemoveSong - O(n)**
- Must search through the list to find the song
- Once found, just change pointers (fast)
- Similar overall speed to Array/List

**MoveSongUp/Down - O(n)**
- Must search through the list to find the song
- Swapping involves changing pointers (more complex than array)
- Similar overall speed to Array/List

**PlayNext - O(1)**
- Just follow the pointer to the next node
- Very fast, same as Array/List

**ShowPlaylist - O(n)**
- Must traverse through all nodes
- Same as Array/List

### Pros and Cons

**Pros:**
- No wasted memory from over-allocation
- Easy to insert in the middle if you already have the position
- No need to shift elements when removing

**Cons:**
- Slower to add songs (must traverse to end)
- No random access - can't jump to a specific position
- More memory per song (extra pointer storage)
- More complex code with pointer manipulation
- Poor cache performance (nodes scattered in memory)

## Talk about the implementation and performance of your playlist with a Binary Search Tree

### Implementation

I used a custom Binary Search Tree where songs are ordered alphabetically by title. Each node contains a Song and pointers to left and right children. The BST also maintains a `playOrder` list (built from in-order traversal) for sequential playback.

**Key Design:** The BST stores songs in alphabetical order, which makes searching by title very fast. However, for playing songs in order, I use an in-order traversal to build a list.

### Performance

**AddSong - O(log n) average, O(n) worst case**
- Navigates down the tree to find the right spot
- Must rebuild play order list: O(n)
- Overall: O(n) due to rebuilding
- Slower than Array/List for adding

**RemoveSong - O(log n) average, O(n) worst case**
- Fast to find the song in BST
- Must rebuild play order list: O(n)
- Overall: O(n) due to rebuilding
- Similar to Array/List

**SearchByTitle - O(log n) average**
- This is where BST shines!
- Much faster than linear search
- Not a required operation, but very useful

**MoveSongUp/Down - O(n)**
- Must search through play order list
- Then swap in the list
- Same as Array/List

**PlayNext - O(1)**
- Just access next item in play order list
- Same as Array/List

**ShowPlaylist - O(n)**
- Iterate through play order list
- Same as Array/List

### Pros and Cons

**Pros:**
- Very fast searching by title: O(log n)
- Songs automatically organized alphabetically
- Good for "find song by name" features
- Balanced tree maintains good performance

**Cons:**
- More complex implementation
- Rebuilding play order after add/remove is expensive
- More memory overhead (two child pointers per node)
- Can become unbalanced (O(n) worst case)
- Overkill for simple playlist operations

## Which would you choose? Why? What if you had to implement other features such as Shuffle or Play Next - how would that affect your choice?

I would choose **Array/List** for a music playlist because:

1. Playing songs in order is the most common thing people do, and arrays are perfect for that
2. Adding songs is very fast
3. It's simple and easy to work with
4. Shuffle works great with arrays (just pick random positions)

The main downside is that removing songs can be slow, but people don't remove songs as often as they play them, so it's a good trade-off.

If I needed to frequently insert songs in the middle of the playlist or remove lots of songs, a Linked List might be better. If I needed to keep songs sorted or search by name often, a Binary Search Tree could help.