namespace advanced_c_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Ex1
            //List<int> Grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
            //Grades.ForEach(x => Console.Write(x + " "));
            //Console.WriteLine();

            //Console.WriteLine($"Count: {Grades.Count()} , First: {Grades.First()} , Last: {Grades.Last()}");

            //Console.WriteLine(Grades.Find(x => x > 90));

            //List<int> result = Grades.FindAll(x => x < 75);

            //result.ForEach(x => Console.Write(x + " "));
            //Console.WriteLine();

            //int filteredGrades = Grades.RemoveAll(x => x < 75);

            //Grades.ForEach(x => Console.Write(x + " "));
            //Console.WriteLine();

            //Console.WriteLine(Grades.Exists(x => x == 100));

            //List<string> str = new List<string>();
            //Grades.ForEach(grade => str.Add($"Grade: {grade}"));
            #endregion
            #region Ex2
            //SortedDictionary<int, string> leaderboard = new()
            //{
            //    { 500, "Ahmed" },
            //    { 200, "Sara" },
            //    { 800, "Ali" },
            //    { 350, "Mona" }
            //};

            //Console.WriteLine("=== Leaderboard ===");

            //foreach (var player in leaderboard)
            //{
            //    Console.WriteLine($"{player.Key} = {player.Value}");
            //}

            //var firstPlayer = leaderboard.First();

            //Console.WriteLine($"\nFirst Key: {firstPlayer.Key}");
            //Console.WriteLine($"First Value: {firstPlayer.Value}");

            //Console.WriteLine(
            //    $"\nScore 500 exists: {leaderboard.ContainsKey(500)}"
            //);

            //if (leaderboard.TryGetValue(999, out string playerName))
            //{
            //    Console.WriteLine($"Player with score 999: {playerName}");
            //}
            //else
            //{
            //    Console.WriteLine("No player found with score 999");
            //}

            //leaderboard.Remove(200);

            //Console.WriteLine("\n=== Updated Leaderboard ===");

            //foreach (var player in leaderboard)
            //{
            //    Console.WriteLine($"{player.Key} = {player.Value}");
            //}

            #endregion
            #region Ex3
            Dictionary<string, string> contacts = new Dictionary<string, string>()
            {
                {"Ahmed", "01012345678"},
                {"Sara", "01112345678"},
                {"Ali", "01212345678"},
                {"Mona", "01512345678"}
            };

            contacts["Omar"] = "01098765432";

            try
            {
                contacts.Add("Ahmed", "01099999999");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Add Error: {ex.Message}");
            }

            bool added = contacts.TryAdd("Ahmed", "01099999999");

            Console.WriteLine($"TryAdd succeeded: {added}");

            bool exists = contacts.ContainsKey("Youssef");

            Console.WriteLine($"Youssef exists: {exists}");

            string phone = contacts.GetValueOrDefault("Youssef", "Not Found");

            Console.WriteLine($"Youssef's phone: {phone}");

            Console.WriteLine("\nContact Names:");
            Console.WriteLine(string.Join(", ", contacts.Keys));

            Console.WriteLine("\nPhone Numbers:");
            Console.WriteLine(string.Join(", ", contacts.Values));
            #endregion
            #region Ex4

            //HashSet<string> emails = new HashSet<string>(
            //    StringComparer.OrdinalIgnoreCase
            //);

            //emails.Add("ahmed@test.com");
            //emails.Add("AHMED@test.com");
            //emails.Add("sara@test.com");
            //emails.Add("Sara@Test.Com");

            //Console.WriteLine($"Email Count: {emails.Count}");

            //HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            //HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            //HashSet<int> union = new HashSet<int>(setA);
            //union.UnionWith(setB);

            //Console.WriteLine($"Union: {string.Join(", ", union)}");

            //HashSet<int> intersection = new HashSet<int>(setA);
            //intersection.IntersectWith(setB);

            //Console.WriteLine($"Intersection: {string.Join(", ", intersection)}");

            //HashSet<int> difference = new HashSet<int>(setA);
            //difference.ExceptWith(setB);

            //Console.WriteLine($"Difference: {string.Join(", ", difference)}");

            //HashSet<int> subset = new HashSet<int> { 1, 2 };

            //Console.WriteLine($"Is {1,2} a subset of Set A? {subset.IsSubsetOf(setA)}");

            #endregion
            #region Ex5

            //Queue<string> printerQueue = new Queue<string>();

            //printerQueue.Enqueue("Report.pdf");
            //printerQueue.Enqueue("Invoice.pdf");
            //printerQueue.Enqueue("Letter.docx");
            //printerQueue.Enqueue("Resume.pdf");
            //printerQueue.Enqueue("Photo.jpg");


            //Console.WriteLine($"Queue: {string.Join(", ", printerQueue)}");
            //Console.WriteLine($"Count: {printerQueue.Count}");

            //Console.WriteLine($"Next document: {printerQueue.Peek()}");

            //while (printerQueue.Count > 0)
            //{
            //    string document = printerQueue.Dequeue();

            //    Console.WriteLine($"Printing: {document}");
            //}

            //bool success = printerQueue.TryDequeue(out string? nextDocument);

            //Console.WriteLine($"TryDequeue succeeded: {success}");
            //Console.WriteLine($"Document: {nextDocument ?? "Queue is empty"}");

            #endregion
            #region Ex6

            //Stack<string> browserHistory = new Stack<string>();

            //browserHistory.Push("google.com");
            //browserHistory.Push("github.com");
            //browserHistory.Push("stackoverflow.com");
            //browserHistory.Push("youtube.com");
            //browserHistory.Push("claude.ai");


            //Console.WriteLine($"Current page: {browserHistory.Peek()}");

            //for (int i = 0; i < 3; i++)
            //{
            //    string leavingPage = browserHistory.Pop();

            //    Console.WriteLine($"Leaving: {leavingPage}");
            //}

            //Console.WriteLine($"Current page after going back: {browserHistory.Peek()}");

            //browserHistory.Clear();

            //bool popped = browserHistory.TryPop(out string? previousPage);

            //Console.WriteLine($"TryPop succeeded: {popped}");
            //Console.WriteLine($"Previous page: {previousPage ?? "Stack is empty"}");

            #endregion
        }
    }
}
