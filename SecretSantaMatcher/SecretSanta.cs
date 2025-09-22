using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace SecretSantaMatcher
{
    public class SecretSanta
    {
        public static List<string> GeneratePairs(string[] names)
        {
            var assignments = new Dictionary<string, string>();
            var usedReceivers = new HashSet<string>();

            bool success = Backtrack(0, names, assignments, usedReceivers);
            if (!success)
                throw new Exception("No valid Secret Santa assignments found.");

            var results = new List<string>();
            foreach (var kvp in assignments)
                results.Add($"{kvp.Key} -> {kvp.Value}");

            return results;
        }

        private static bool Backtrack(int index, string[] names, Dictionary<string, string> assignments, HashSet<string> usedReceivers)
        {
            if (index == names.Length)
                return true; // All givers assigned

            string giver = names[index];

            foreach (var receiver in Shuffle(names))
            {
                if (giver == receiver) continue; // Can't assign to self
                if (usedReceivers.Contains(receiver)) continue; // Already assigned
                if (assignments.ContainsKey(receiver) && assignments[receiver] == giver) continue; // Avoid circular pairs

                // Assign
                assignments[giver] = receiver;
                usedReceivers.Add(receiver);

                if (Backtrack(index + 1, names, assignments, usedReceivers))
                    return true; // Found a valid path

                // Backtrack
                assignments.Remove(giver);
                usedReceivers.Remove(receiver);
            }

            return false; // No valid receiver for this giver
        }

        private static IEnumerable<string> Shuffle(string[] array)
        {
            var rng = new Random();
            var list = new List<string>(array);
            int n = list.Count;
            while (n > 1)
            {
                int k = rng.Next(n--);
                (list[n], list[k]) = (list[k], list[n]);
            }
            return list;
        }

        public static void Main()
        {
            string[] participants = { "Mary", "John", "Peter", "Ann", "Barbara" };
            var result = GeneratePairs(participants);

            Console.WriteLine("Secret Santa Pairs (Backtracking):");
            foreach (var line in result)
                Console.WriteLine(line);
        }

    }
}
