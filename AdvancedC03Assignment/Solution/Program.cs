#region Exercise 1: Student Grade Manager
// 1.	Create a Collection with these grades: 85, 92, 78, 95, 88, 70, 100, 65
List<int> studentGrades = [85, 92, 78, 95, 88, 70, 100, 65];

// 2.	Print the collection, Count, first and last grade
Console.WriteLine($"studentGrades: {string.Join(", ", studentGrades)}");
Console.WriteLine($"studentGrades Items Count: {studentGrades.Count}");
Console.WriteLine($"studentGrades First: {studentGrades.FirstOrDefault()}");
Console.WriteLine($"studentGrades Last: {studentGrades.LastOrDefault()}");

// 3.   Sort the grades ascending, then print
studentGrades.Sort();
Console.WriteLine($"\n\nSortedGrades: {string.Join(", ", studentGrades)}");

// 4.	Get the first grade above 90
int firstAbove90 = studentGrades.First(a => a > 90);
Console.WriteLine($"\nFirst Grade Above 90: {firstAbove90}");

// 5.   Get all grades below 75 (failing grades)
List<int> failingGrades = studentGrades.FindAll(a => a < 75);
Console.WriteLine($"\nFailing Grades: {string.Join(", ", failingGrades)}");

// 6.	Remove all failing grades (below 75)
studentGrades.RemoveAll(g => g < 75);
Console.WriteLine($"\nAfter Removing Failing Grades: {string.Join(", ", studentGrades)}");

// 7.	Check if any grade equals 100
bool IsPerfect = studentGrades.Any(g => g < 100);
Console.WriteLine($"\nContains 100? {IsPerfect}\n");

// 8.	Create a List<string> where each grade becomes "Grade: X"
List<string> stringGrades = studentGrades.Select(g => $"Grade: {g}").ToList();
foreach (var item in stringGrades)
    Console.WriteLine(item);
#endregion

#region Exercise 2: Leaderboard
Console.WriteLine("\n==========Exercise 2: Leaderboard==========");
// 1.	Add: 500="Ahmed", 200="Sara", 800="Ali", 350="Mona"
SortedList<int, string> Leaderboard = new()
{
    [500] = "Ahmed",
    [200] = "Sara",
    [800] = "Ali",
    [350] = "Mona"
};

// 2.   Print all entries(they should be sorted by score automatically)
Console.WriteLine("Leaderboard:");
foreach (var item in Leaderboard)
    Console.WriteLine($"{item.Key}: {item.Value}");

// 3.   Access the first key and first value 
Console.WriteLine($"\nFirst Key: {Leaderboard.FirstOrDefault().Key} First Value: {Leaderboard.FirstOrDefault().Value}");

// 4.	Check if score 500 exists
Console.WriteLine($"\nIs score 500 exists? => {Leaderboard.ContainsKey(500)}");

// 5.	Safely get the player with score 999
if (Leaderboard.TryGetValue(999, out string? playerName))
    Console.WriteLine($"\nthe player with score 999? => {playerName}");
else
    Console.WriteLine("\nname not found");

// 6.	Remove the player with score 200 and print the updated list
Leaderboard.Remove(200);
Console.WriteLine("\nLeaderboard:");
foreach (var item in Leaderboard)
    Console.WriteLine($"{item.Key}: {item.Value}");
#endregion

#region Exercise 3: Phone Book
//1.    Create a Collection  with 4 contacts (name → phone number)
Dictionary<string, string> phoneBook = new()
{
    { "Ahmed", "01011111111" },
    { "Sara", "01122222222" },
    { "Ali", "01233333333" },
    { "Mona", "01544444444" },
};

//2.	Add a new contact using [] syntax (add or update)
phoneBook["Omar"] = "01055555555";      // add
phoneBook["Ahmed"] = "01099999999";     // update   

//3.    Try adding a duplicate using .Add() — catch the exception and print the error
try
{
    phoneBook.Add("Sara", "01100000000");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"\nError: {ex.Message}");
}

//4.	Try adding a duplicate using .TryAdd() — print whether it succeeded
bool added = phoneBook.TryAdd("Sara", "01199999999");
Console.WriteLine($"\nTryAdd Successful? {added}");

//5.	Search for a contact that doesn’t exist
Console.WriteLine($"\nContains 'Khaled'? {phoneBook.ContainsKey("Khaled")}");

//6.	Get a contact with a fallback of "Not Found"
string phone = phoneBook.TryGetValue("Khaled", out string? number) ? number : "Not Found";

Console.WriteLine($"Khaled's Number: {phone}");

//7.	Print all Keys on one line, then all Values on another line
Console.WriteLine("\nKeys:");
Console.WriteLine(string.Join(", ", phoneBook.Keys));

Console.WriteLine("\nValues:");
Console.WriteLine(string.Join(", ", phoneBook.Values));

#endregion

#region Exercise 4: Unique Email Validator
// 1. Create a case-insensitive HashSet
HashSet<string> emails =
    new(StringComparer.OrdinalIgnoreCase)
    {
        // 2. Add emails
        "ahmed@test.com",
        "AHMED@test.com",
        "sara@test.com",
        "Sara@Test.Com"
    };

// 3. Print Count
Console.WriteLine($"Email Count: {emails.Count}");

Console.WriteLine("\nStored Emails:");
foreach (string email in emails)
{
    Console.WriteLine(email);
}

Console.WriteLine("\nExplanation:");
Console.WriteLine("HashSet stores only unique values.");
Console.WriteLine("Because we used StringComparer.OrdinalIgnoreCase,");
Console.WriteLine("emails that differ only by letter case are considered equal.");

// 4. Create two sets
HashSet<int> setA = [1, 2, 3, 4, 5];
HashSet<int> setB = [4, 5, 6, 7, 8];

// 5. Union
HashSet<int> union = [.. setA];
union.UnionWith(setB);
Console.WriteLine($"\nUnion:{string.Join(", ", union)}");

// Intersection
HashSet<int> intersection = [.. setA];
intersection.IntersectWith(setB);
Console.WriteLine($"\nintersection:{string.Join(", ", intersection)}");

// Except
HashSet<int> except = [.. setA];
except.ExceptWith(setB);
Console.WriteLine($"\nExcept (A - B): {string.Join(", ", except)} ");

// 6. IsSubsetOf
HashSet<int> subset = [1, 2];
Console.WriteLine($"\nIs {{1,2}} a subset of Set A? {subset.IsSubsetOf(setA)}");
#endregion

#region Exercise 5: Print Queue Simulator
Queue<string> printQueue = new();

printQueue.Enqueue("Report.pdf");
printQueue.Enqueue("Invoice.pdf");
printQueue.Enqueue("Letter.docx");
printQueue.Enqueue("Resume.pdf");
printQueue.Enqueue("Photo.jpg");

// 1. Print queue contents and Count
Console.WriteLine("Queue Contents:");
Console.WriteLine(string.Join(", ", printQueue));
Console.WriteLine($"Count: {printQueue.Count}");

// 2. Peek at the next document
Console.WriteLine($"\nNext Document: {printQueue.Peek()}");

// 3. Process the queue
Console.WriteLine("\nPrinting Documents:");
while (printQueue.Count > 0)
    Console.WriteLine($"Printing: {printQueue.Dequeue()}");

// 4. TryDequeue on an empty queue
Console.WriteLine("\nTryDequeue on Empty Queue:");
if (printQueue.TryDequeue(out string? document))
    Console.WriteLine($"Printing: {document}");
else
    Console.WriteLine("Queue is empty. Nothing to print.");
#endregion

#region Exercise 6: Browser History (Undo)
Stack<string> history = new();

// 1. Push 5 URLs
history.Push("google.com");
history.Push("github.com");
history.Push("stackoverflow.com");
history.Push("youtube.com");
history.Push("claude.ai");

// 2. Peek at the current page
Console.WriteLine($"Current Page: {history.Peek()}");

// 3. Press Back 3 times
Console.WriteLine("\nGoing Back:");

for (int i = 0; i < 3; i++)
    Console.WriteLine($"Leaving: {history.Pop()}");

// 4. Current page after going back
Console.WriteLine($"\nCurrent Page: {history.Peek()}");

// Remove remaining pages to make the stack empty
while (history.Count > 0)
    history.Pop();

// 5. TryPop on an empty stack
Console.WriteLine("\nTryPop on Empty Stack:");
if (history.TryPop(out string? page))
    Console.WriteLine($"Leaving: {page}");
else
    Console.WriteLine("History is empty.");
#endregion