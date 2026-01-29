
//Stores the user's menu choice ("1", "2", anything else to exit)
string? choice;
//File name where Mario character data is stored
string file = "marioCharacters.txt";

//Keep showing the menu as long ass the user chooses option 1 or 2
do
{
    //Display Menu
    Console.WriteLine("1) Display all characters from file.");
    Console.WriteLine("2) Append a character to the file.");
    Console.WriteLine("Enter any other key to exit.");

    //Read the user's menu choice
    choice = Console.ReadLine();
    Console.WriteLine();

    //Option 1: Display characters from file
    if (choice == "1")
    {
        if (File.Exists(file)) //Checks for file
        {
            int count = 0; //Counter to track number of characters

            StreamReader sr = new(file); //Open file for reading

            //Read each line until end of file is reached 
            while (!sr.EndOfStream)
            {
                string? line = sr.ReadLine(); //Read one line from the file
                if (string.IsNullOrWhiteSpace(line)) continue; //Skip empty or whitespace lines

                // expected format: Id,Name,Relationship to Mario
                string[] arr = line.Split(',');

                // skip lines that don't match format
                if (arr.Length != 3) continue;

                //Display formatted character data
                Console.WriteLine("Id: {0}", arr[0]);
                Console.WriteLine("Name: {0}", arr[1]);
                Console.WriteLine("Relationship to Mario: {0}", arr[2]);
                Console.WriteLine();

                count++; //Increment character counter 
            }
            sr.Close(); //Closes StreamReader 

            Console.WriteLine("{0} characters saved to file.\n", count); //Displays how many characters were read
        }
        else
        {   
            //Error message if file does not exist
            Console.WriteLine("File does not exist.\n");
        }
    }
    //Option 2, Append new character to file
    else if (choice == "2")
    {
        // Open the file in append mode so existing data is not overwritten
        using StreamWriter sw = new(file, append: true);

        // Prompts user for character details
        Console.Write("Enter Id: ");
        string? id = Console.ReadLine();

        Console.Write("Enter Name: ");
        string? name = Console.ReadLine();

        Console.Write("Enter Relationship to Mario: ");
        string? relationship = Console.ReadLine();

        // Write the character data the file in CSV format
        sw.WriteLine("{0},{1},{2}", id, name, relationship);

        Console.WriteLine("\nCharacter appended!\n"); //Confirmation
    }

} while (choice == "1" || choice == "2"); //Repeats the menu ONLY if option 1 or 2 was selected
