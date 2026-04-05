using System;
using System.Collections.Generic;
using System.Linq;

class Program2
{
    static void Main()
    {
        SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>();

        leaderboard[500] = "Ahmed";
        leaderboard[200] = "Sara";
        leaderboard[800] = "Ali";
        leaderboard[350] = "Mona";

        foreach (var item in leaderboard)
            Console.WriteLine($"{item.Key} - {item.Value}");

        Console.WriteLine(leaderboard.First().Key);
        Console.WriteLine(leaderboard.First().Value);

        Console.WriteLine(leaderboard.ContainsKey(500));

        if (leaderboard.TryGetValue(999, out string player))
            Console.WriteLine(player);
        else
            Console.WriteLine("Not Found");

        leaderboard.Remove(200);

        foreach (var item in leaderboard)
            Console.WriteLine($"{item.Key} - {item.Value}");
    }
}