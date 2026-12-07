using System;
using System.Collections.Generic;
using EternalQuest;

class Program

// Creativity: Players gain a level for every 1,000 points and see
// their current level displayed alongside their score.
{
    static void Main(string[] args)
    {
        GoalManager goalManager = new GoalManager();
        goalManager.Start();
    }
}