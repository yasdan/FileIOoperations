// See https://aka.ms/new-console-template for more information
using FileIOoperations;

Console.WriteLine("Hello, World! Welcome to File I/ O Operations");

using (FileStream f = new FileStream("temp.bin", FileMode.Create))
{
    byte[] data = { 65, 66, 67 };
    f.Write(data, 0, data.Length);
}
// read the file back
using (FileStream f = new FileStream("temp.bin", FileMode.Open))
{
    byte[] data = new byte[f.Length];
    f.Read(data, 0, data.Length);
    Console.WriteLine($"Data from the file : {data}");
    Console.WriteLine("Data read from file: " + BitConverter.ToString(data));
    foreach (byte b in data)
    {
        Console.WriteLine($"Byte: {b} Character: {(char)b}");
    }
}


//string? filePath = "Book.txt";
//string? filePath = "myfile.txt";

// FileClassDemo(filePath);

//StreamClassesDemo(filePath);


//string filePath = "people.dat";

//BinaryClassesDemo(filePath);
static object FileClassDemo(string filePath)
{
    while (true)
    {
        Console.WriteLine("\n--- Book App System ---");
        Console.WriteLine("1. Add New Book");
        Console.WriteLine("2. View All Books");
        Console.WriteLine("3. Exit");
        Console.Write("Choose an option (1-3): ");

        string? choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                    Book.AddBook(filePath);
                break;
            case "2":
                Book.ViewBooks(filePath);
                break;
            case "3":
                return Environment.Exit;
            default:
                Console.WriteLine("Invalid option. Please try again.");
                break;
        }
    }
}

static void StreamClassesDemo(string filePath)
{
    Console.WriteLine("Enter some text to write to file:");
    string? userInput = Console.ReadLine();

    FileWriter writer = new FileWriter(filePath);
    writer.WriteToFile(userInput);

    Console.WriteLine("\nReading from file:");
    FileReader reader = new FileReader(filePath);
    reader.ReadFromFile();
}

static void BinaryClassesDemo(string filePath)
{
    List<Person> people = new List<Person>();

    Console.WriteLine("Enter number of people:");
    int count = int.Parse(Console.ReadLine());

    for (int i = 0; i < count; i++)
    {
        Console.Write($"Enter name for person {i + 1}: ");
        string? name = Console.ReadLine();

        Console.Write($"Enter age for person {i + 1}: ");
        int age = int.Parse(Console.ReadLine());

        people.Add(new Person(name, age));
    }

    PersonWriter writer = new PersonWriter(filePath);
    writer.WritePeople(people);

    Console.WriteLine("\nReading people from file...");
    PersonReader reader = new PersonReader(filePath);
    reader.ReadPeople();
}