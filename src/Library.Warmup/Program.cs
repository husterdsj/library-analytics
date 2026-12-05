using Library.Warmup;

Console.WriteLine("Hello, Rebtel!");

Console.WriteLine("1. Check if a Book ID is a Power of Two");
Console.WriteLine(BookTasks.IsPowerOfTwo(16));

Console.WriteLine();

Console.WriteLine("2. Reverse a Book Title");
Console.WriteLine(BookTasks.ReverseTitle("Moby Dick"));

Console.WriteLine();

Console.WriteLine("3. Generate Book Title Replicas");
Console.WriteLine(BookTasks.ReplicateTitle("Read", 3));

Console.WriteLine();

Console.WriteLine("4. List Odd-Numbered Book IDs");
BookTasks.PrintOddBookIds();