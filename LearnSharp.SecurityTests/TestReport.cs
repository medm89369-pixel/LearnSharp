using System;
using System.Collections.Generic;

namespace LearnSharp.SecurityTests
{
    /// <summary>One line of the result table: which group, what was checked, PASS or FAIL, and a short detail.</summary>
    public class TestResult
    {
        /// <summary>Test group number and name, for example "1 Login injection".</summary>
        public string Group { get; set; }

        /// <summary>What exactly was checked.</summary>
        public string Name { get; set; }

        /// <summary>True = PASS, false = FAIL.</summary>
        public bool Passed { get; set; }

        /// <summary>Extra information, for example the measured time.</summary>
        public string Details { get; set; }
    }

    /// <summary>Collects the results of all tests and prints them as a table at the end.</summary>
    public class TestReport
    {
        private readonly List<TestResult> results = new List<TestResult>();
        private string currentGroup = "";

        /// <summary>Number of tests that failed.</summary>
        public int FailedCount
        {
            get
            {
                int count = 0;
                foreach (TestResult result in results)
                {
                    if (!result.Passed)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        /// <summary>Starts a new group; the next results belong to it.</summary>
        public void StartGroup(string groupName)
        {
            currentGroup = groupName;
            Console.WriteLine("Running: " + groupName + " ...");
        }

        /// <summary>Records one check. condition = true means PASS.</summary>
        public void Check(string name, bool condition, string details)
        {
            TestResult result = new TestResult();
            result.Group = currentGroup;
            result.Name = name;
            result.Passed = condition;
            result.Details = details ?? "";
            results.Add(result);
        }

        /// <summary>Records one check without details.</summary>
        public void Check(string name, bool condition)
        {
            Check(name, condition, "");
        }

        /// <summary>Prints every result, PASS in green and FAIL in red, and the totals.</summary>
        public void PrintTable()
        {
            Console.WriteLine();
            Console.WriteLine(new string('=', 110));
            Console.WriteLine(" LearnSharp security tests");
            Console.WriteLine(new string('=', 110));
            Console.WriteLine(" {0,-7}{1,-28}{2,-60}{3}", "Result", "Group", "Check", "Details");
            Console.WriteLine(new string('-', 110));
            foreach (TestResult result in results)
            {
                ConsoleColor oldColor = Console.ForegroundColor;
                Console.ForegroundColor = result.Passed ? ConsoleColor.Green : ConsoleColor.Red;
                Console.Write(" {0,-7}", result.Passed ? "PASS" : "FAIL");
                Console.ForegroundColor = oldColor;
                Console.WriteLine("{0,-28}{1,-60}{2}", Cut(result.Group, 27), Cut(result.Name, 59), result.Details);
            }
            Console.WriteLine(new string('-', 110));
            int passed = results.Count - FailedCount;
            Console.WriteLine(" " + passed + " of " + results.Count + " checks passed, " + FailedCount + " failed.");
            Console.WriteLine(new string('=', 110));
        }

        /// <summary>Shortens a text so the columns stay straight.</summary>
        private static string Cut(string text, int length)
        {
            if (text.Length <= length)
            {
                return text;
            }
            return text.Substring(0, length - 1) + "…";
        }
    }
}
