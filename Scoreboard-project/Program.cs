/*
 * Author: [Jeziel Garcia]
 * Date: December 9, 2026
 * Description: Console Top-10 Score Board using parallel arrays, input validation,
 *              and bottom-up score insertion with right-shifting.
 */

using System;

namespace ScoreBoardApp
{
    internal class Program
    {
        private const int MaxEntries = 10;
        private const int MinUsernameLength = 1;
        private const int MaxUsernameLength = 16;
        private const int MinScore = 0;
        private const int MaxScore = 9999;

        static void Main(string[] args)
        {
            string[] usernames = new string[MaxEntries]
            {
                "Rimuru",
                "Naruto",
                "Sasuke",
                "Saitama",
                "Sentaru",
                "Greed",
                "Guts",
                "Yogiri",
                "JGarcia",
                "Krillin"
            };

            int[] scores = new int[MaxEntries]
            {
                9999,
                8888,
                8887,
                6776,
                5955,
                1264,
                474,
                433,
                382,
                11
            };

            bool keepRunning = true;

            while (keepRunning)
            {
                DisplayBoard(usernames, scores);

                string choice = ReadMenuChoice();
                if (choice == "X")
                {
                    keepRunning = false;
                    continue;
                }

                string newUsername = ReadUsername();
                int newScore = ReadScore();

                TryInsertScore(usernames, scores, newUsername, newScore);
            }

            Console.WriteLine("Thank you for using Jeziel's Score Board! Have a nice day!");
        }

        private static void DisplayBoard(string[] usernames, int[] scores)
        {
            Console.WriteLine("Welcome to Jeziel's Score Board!");
            for (int i = 0; i < MaxEntries; i++)
            {
                Console.WriteLine("{0, -16} {1, 4}", usernames[i], scores[i]);
            }
        }

        private static string ReadMenuChoice()
        {
            while (true)
            {
                Console.Write("Enter [N] New Score or [X] Exit: ");
                string? input = Console.ReadLine()?.Trim().ToUpperInvariant();

                if (input == "N" || input == "X")
                {
                    return input;
                }

                Console.WriteLine("Invalid option. Please enter 'N' to add a score or 'X' to exit.");
            }
        }

        private static string ReadUsername()
        {
            while (true)
            {
                Console.Write("Username: ");
                string? input = Console.ReadLine();

                if (!string.IsNullOrEmpty(input) &&
                    input.Length >= MinUsernameLength &&
                    input.Length <= MaxUsernameLength)
                {
                    return input;
                }

                Console.WriteLine($"Invalid username. Length must be between {MinUsernameLength} and {MaxUsernameLength} characters.");
            }
        }

        private static int ReadScore()
        {
            while (true)
            {
                Console.Write("Score: ");
                string? input = Console.ReadLine()?.Trim();

                if (int.TryParse(input, out int parsedScore) &&
                    parsedScore >= MinScore &&
                    parsedScore <= MaxScore)
                {
                    return parsedScore;
                }

                Console.WriteLine($"Invalid score. Enter a whole number from {MinScore} to {MaxScore}.");
            }
        }

        private static void TryInsertScore(string[] usernames, int[] scores, string newUsername, int newScore)
        {
            // If the new score is not strictly greater than the lowest (#10) score,
            // it cannot enter or displace any existing entry in the Top 10.
            if (newScore <= scores[MaxEntries - 1])
            {
                Console.WriteLine("Score did not make the Top 10.");
                return;
            }

            // Walk upward from the bottom of the board while higher-ranked entries
            // are strictly lower than newScore, shifting each lower entry down by one slot.
            int insertIndex = MaxEntries - 1;
            while (insertIndex > 0 && scores[insertIndex - 1] < newScore)
            {
                scores[insertIndex] = scores[insertIndex - 1];
                usernames[insertIndex] = usernames[insertIndex - 1];
                insertIndex--;
            }

            scores[insertIndex] = newScore;
            usernames[insertIndex] = newUsername;
        }
    }
}