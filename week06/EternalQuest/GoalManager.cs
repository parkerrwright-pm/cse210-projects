using System;
using System.Collections.Generic;
using System.IO;

namespace EternalQuest
{
    public class GoalManager
    {
        private List<Goal> _goals = new List<Goal>();
        private long _score = 0;

        public void Start()
        {
            try
            {
                while (true)
                {
                    DisplayPlayerInfo();

                    Console.WriteLine("\nMenu Options:");
                    Console.WriteLine("1. Create New Goal");
                    Console.WriteLine("2. List Goals");
                    Console.WriteLine("3. Save Goals");
                    Console.WriteLine("4. Load Goals");
                    Console.WriteLine("5. Record Event");
                    Console.WriteLine("6. Quit");

                    int choice = ReadNumber("Select a choice: ", 1, 6);

                    switch (choice)
                    {
                        case 1:
                            CreateGoal();
                            break;
                        case 2:
                            ListGoalDetails();
                            break;
                        case 3:
                            SaveGoals();
                            break;
                        case 4:
                            LoadGoals();
                            break;
                        case 5:
                            RecordEvent();
                            break;
                        case 6:
                            Console.WriteLine("Goodbye!");
                            return;
                    }
                }
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine("\nInput ended. Goodbye!");
            }
        }

        private void DisplayPlayerInfo()
        {
            long level = (_score / 1000) + 1;
            Console.WriteLine($"\nYou have {_score} points. Level: {level}");
        }

        private void CreateGoal()
        {
            Console.WriteLine("\nGoal Types:");
            Console.WriteLine("1. Simple Goal");
            Console.WriteLine("2. Eternal Goal");
            Console.WriteLine("3. Checklist Goal");

            int type = ReadNumber("Which type of goal? ", 1, 3);
            string name = ReadText("Goal name: ", true);
            string description = ReadText("Description: ", true);
            int points = ReadNumber("Points per event: ", 1, int.MaxValue);

            Goal goal;

            if (type == 1)
            {
                goal = new SimpleGoal(name, description, points);
            }
            else if (type == 2)
            {
                goal = new EternalGoal(name, description, points);
            }
            else
            {
                int target = ReadNumber("Number of times to complete: ", 1, int.MaxValue);
                int bonus = ReadNumber("Completion bonus: ", 0, int.MaxValue);

                goal = new ChecklistGoal(name, description, points, target, bonus);
            }

            _goals.Add(goal);
            Console.WriteLine("Goal created!");
        }

        private void ListGoalDetails()
        {
            if (_goals.Count == 0)
            {
                Console.WriteLine("\nYou have no goals yet.");
                return;
            }

            Console.WriteLine("\nYour goals:");

            for (int i = 0; i < _goals.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
            }
        }

        private void RecordEvent()
        {
            if (_goals.Count == 0)
            {
                Console.WriteLine("\nCreate a goal before recording an event.");
                return;
            }

            ListGoalDetails();
            int choice = ReadNumber("Which goal did you accomplish? ", 1, _goals.Count);
            Goal goal = _goals[choice - 1];

            if (goal.IsComplete())
            {
                Console.WriteLine("That goal is already complete.");
                return;
            }

            // Leave room for the largest possible event and checklist bonus.
            if (_score > long.MaxValue - (2L * int.MaxValue))
            {
                Console.WriteLine("The score is too large to record another event.");
                return;
            }

            long oldLevel = (_score / 1000) + 1;
            long earned = goal.RecordEvent();
            _score += earned;
            long newLevel = (_score / 1000) + 1;

            Console.WriteLine($"You earned {earned} points!");

            if (newLevel > oldLevel)
            {
                Console.WriteLine($"Level up! You reached level {newLevel}!");
            }
        }

        private void SaveGoals()
        {
            string filename = ReadText("Save filename: ");

            try
            {
                if (File.Exists(filename))
                {
                    string answer = ReadText("File exists. Overwrite it? (y/n): ");

                    if (!answer.Equals("y", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Save canceled.");
                        return;
                    }
                }

                using (StreamWriter output = new StreamWriter(filename))
                {
                    output.WriteLine(_score);

                    foreach (Goal goal in _goals)
                    {
                        output.WriteLine(goal.GetStringRepresentation());
                    }
                }

                Console.WriteLine("Goals saved.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Could not save: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Could not save: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Invalid filename: {ex.Message}");
            }
            catch (NotSupportedException ex)
            {
                Console.WriteLine($"Invalid filename: {ex.Message}");
            }
        }

        private void LoadGoals()
        {
            string filename = ReadText("Load filename: ");

            try
            {
                string[] lines = File.ReadAllLines(filename);

                if (lines.Length == 0 ||
                    !long.TryParse(lines[0], out long loadedScore) ||
                    loadedScore < 0)
                {
                    throw new FormatException("The saved score is invalid.");
                }

                List<Goal> loadedGoals = new List<Goal>();

                for (int i = 1; i < lines.Length; i++)
                {
                    loadedGoals.Add(ParseGoal(lines[i]));
                }

                _score = loadedScore;
                _goals = loadedGoals;
                Console.WriteLine("Goals loaded.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Could not load: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Could not load: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Invalid filename: {ex.Message}");
            }
            catch (NotSupportedException ex)
            {
                Console.WriteLine($"Invalid filename: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Invalid save file: {ex.Message}");
            }
        }

        private Goal ParseGoal(string line)
        {
            string[] parts = line.Split('|');

            if (parts.Length < 4 ||
                string.IsNullOrWhiteSpace(parts[1]) ||
                string.IsNullOrWhiteSpace(parts[2]) ||
                !int.TryParse(parts[3], out int points) ||
                points <= 0)
            {
                throw new FormatException("A goal has invalid details.");
            }

            string name = parts[1];
            string description = parts[2];

            if (parts[0] == "SimpleGoal" &&
                parts.Length == 5 &&
                bool.TryParse(parts[4], out bool isComplete))
            {
                return new SimpleGoal(name, description, points, isComplete);
            }

            if (parts[0] == "EternalGoal" && parts.Length == 4)
            {
                return new EternalGoal(name, description, points);
            }

            if (parts[0] == "ChecklistGoal" &&
                parts.Length == 7 &&
                int.TryParse(parts[4], out int target) &&
                int.TryParse(parts[5], out int current) &&
                int.TryParse(parts[6], out int bonus) &&
                target > 0 &&
                current >= 0 &&
                current <= target &&
                bonus >= 0)
            {
                return new ChecklistGoal(name, description, points, target, bonus, current);
            }

            throw new FormatException("A goal has an unknown type or invalid progress.");
        }

        private string ReadText(string prompt, bool rejectSeparator = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input == null)
                {
                    throw new EndOfStreamException();
                }

                input = input.Trim();

                if (input.Length == 0)
                {
                    Console.WriteLine("Please enter a value.");
                }
                else if (rejectSeparator && input.Contains('|'))
                {
                    Console.WriteLine("Please do not use | in goal text.");
                }
                else
                {
                    return input;
                }
            }
        }

        private int ReadNumber(string prompt, int minimum, int maximum)
        {
            while (true)
            {
                string input = ReadText(prompt);

                if (int.TryParse(input, out int number) &&
                    number >= minimum &&
                    number <= maximum)
                {
                    return number;
                }

                Console.WriteLine($"Enter a number from {minimum} to {maximum}.");
            }
        }
    }
}