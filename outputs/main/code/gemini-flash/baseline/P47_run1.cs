using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<T> Shuffle<T>(List<T> deck, int seed)
    {
        if (deck == null)
        {
            return null;
        }

        // Create a copy of the deck to avoid modifying the original list
        List<T> shuffledDeck = new List<T>(deck);
        Random rng = new Random(seed);

        // Fisher-Yates shuffle algorithm
        int n = shuffledDeck.Count;
        for (int i = n - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1); // Select a random index from 0 to i
            
            // Swap shuffledDeck[i] and shuffledDeck[j]
            T temp = shuffledDeck[i];
            shuffledDeck[i] = shuffledDeck[j];
            shuffledDeck[j] = temp;
        }

        return shuffledDeck;
    }
}