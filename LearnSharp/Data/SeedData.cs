using System.Collections.Generic;
using LearnSharp.Models;

namespace LearnSharp.Data
{
    /// <summary>
    /// The built-in course content: 10 lessons (2 per category) and 4 questions per lesson.
    /// It is kept in its own file so Database.cs stays short and easy to read.
    /// The texts are verbatim strings (@"..."): inside them a double quote is written as "".
    /// </summary>
    public static class SeedData
    {
        private static readonly LessonRepository lessonRepository = new LessonRepository();
        private static readonly QuestionRepository questionRepository = new QuestionRepository();

        /// <summary>
        /// Adds all lessons and their questions. categoryIds must hold the Ids of the
        /// 5 categories in this order: Basics, Control Flow, OOP, Collections, Exceptions.
        /// Returns the new lesson Ids in the order they were added.
        /// </summary>
        public static List<int> AddLessonsAndQuestions(int[] categoryIds)
        {
            List<int> lessonIds = new List<int>();
            lessonIds.Add(AddVariablesLesson(categoryIds[0]));
            lessonIds.Add(AddInputOutputLesson(categoryIds[0]));
            lessonIds.Add(AddIfSwitchLesson(categoryIds[1]));
            lessonIds.Add(AddLoopsLesson(categoryIds[1]));
            lessonIds.Add(AddClassesLesson(categoryIds[2]));
            lessonIds.Add(AddInheritanceLesson(categoryIds[2]));
            lessonIds.Add(AddArraysLesson(categoryIds[3]));
            lessonIds.Add(AddListDictionaryLesson(categoryIds[3]));
            lessonIds.Add(AddTryCatchLesson(categoryIds[4]));
            lessonIds.Add(AddCustomExceptionsLesson(categoryIds[4]));
            return lessonIds;
        }

        // ---------------- C# Basics ----------------

        private static int AddVariablesLesson(int categoryId)
        {
            string content = @"A variable is a named place in memory that stores a value. In C# every variable has a TYPE, and the type decides which values it can hold.
Common built-in types:
- int: whole numbers, for example 42 (from about -2.1 billion to 2.1 billion)
- double: numbers with decimals, for example 3.14
- decimal: very precise decimal numbers, the best choice for money (write the suffix m: 19.99m)
- bool: only true or false
- char: one single character in single quotes, for example 'A'
- string: text in double quotes, for example ""Hello""
You declare a variable by writing the type, the name and (optionally) a starting value: int age = 20;
C# is STRONGLY TYPED: you cannot put a string into an int variable, the compiler stops you.
The keyword var lets the compiler work out the type from the value: var x = 5; makes x an int. The type is still fixed after that.
A constant is declared with const and can never change: const double Pi = 3.14159;
Use meaningful names in camelCase for local variables, for example totalPrice or studentName.";

            string code = @"using System;

class Program
{
    static void Main()
    {
        int age = 20;
        double height = 1.75;
        decimal price = 19.99m;
        bool isStudent = true;
        char grade = 'A';
        string name = ""Sara"";
        var city = ""London"";        // the compiler infers string
        const double Pi = 3.14159;

        Console.WriteLine(""Name: "" + name);
        Console.WriteLine(""Age: "" + age + "", Height: "" + height);
        Console.WriteLine(""Price: "" + price + "", Student: "" + isStudent);
        Console.WriteLine(""Grade: "" + grade + "", City: "" + city);
        Console.WriteLine(""Pi = "" + Pi);
    }
}";
            int lessonId = AddLesson(categoryId, "Variables & Data Types", "Beginner", 1, content, code);
            AddQuestion(lessonId, "Which type is the best choice for storing money values?",
                "double", "int", "char", "decimal", "D");
            AddQuestion(lessonId, "What type does x get in: var x = 10;",
                "string", "int", "object", "double", "B");
            AddQuestion(lessonId, "Which of these is a valid char literal?",
                "'A'", "\"A\"", "'AB'", "A", "A");
            AddQuestion(lessonId, "What happens when you write: int n = \"5\";",
                "n becomes 5", "n becomes 0", "A compile-time error", "Only a warning is shown", "C");
            return lessonId;
        }

        private static int AddInputOutputLesson(int categoryId)
        {
            string content = @"Console programs talk to the user through the Console class.
- Console.WriteLine(text) prints the text and moves to a new line; Console.Write(text) stays on the same line.
- Console.ReadLine() reads a whole line typed by the user and ALWAYS returns a string.
Because ReadLine returns a string, numbers must be converted: int.Parse(text), or the safer int.TryParse(text, out number), which returns false instead of crashing when the text is not a number.
String interpolation makes output easy: $""Hello {name}"" puts the value of name inside the text.
Arithmetic operators: + - * / and % (the remainder of a division).
Be careful: dividing two ints gives an int, so 7 / 2 is 3, while 7.0 / 2 is 3.5.
Comparison operators (== != < > <= >=) always return a bool.
Logical operators combine bools: && (and), || (or), ! (not).
Assignment shortcuts: x += 5 means x = x + 5, and x++ adds one to x.
Precedence works like in math: * and / are done before + and -. Use parentheses to make your intention clear.";

            string code = @"using System;

class Program
{
    static void Main()
    {
        Console.Write(""Enter your name: "");
        string name = Console.ReadLine();

        Console.Write(""Enter a whole number: "");
        string input = Console.ReadLine();

        int number;
        if (int.TryParse(input, out number))
        {
            Console.WriteLine($""Hello {name}!"");
            Console.WriteLine($""{number} * 2 = {number * 2}"");
            Console.WriteLine($""{number} / 2 = {number / 2} (integer division)"");
            Console.WriteLine($""{number} % 2 = {number % 2} (remainder)"");
            bool isEven = number % 2 == 0;
            Console.WriteLine($""Is even: {isEven}"");
        }
        else
        {
            Console.WriteLine(""That was not a valid number."");
        }
    }
}";
            int lessonId = AddLesson(categoryId, "Input/Output & Operators", "Beginner", 2, content, code);
            AddQuestion(lessonId, "What type does Console.ReadLine() return?",
                "int", "char", "object", "string", "D");
            AddQuestion(lessonId, "What is the result of 7 / 2 when both numbers are int?",
                "3.5", "3", "4", "3.0", "B");
            AddQuestion(lessonId, "What does the % operator calculate?",
                "The remainder of a division", "A percentage", "A power", "The quotient", "A");
            AddQuestion(lessonId, "Which method converts text to int WITHOUT throwing an exception when the text is not a number?",
                "int.Parse", "Convert.ToInt32", "int.TryParse", "(int)text", "C");
            return lessonId;
        }

        // ---------------- Control Flow ----------------

        private static int AddIfSwitchLesson(int categoryId)
        {
            string content = @"Programs often need to make decisions. The if statement runs a block of code only when a condition (a bool expression) is true.
Form: if (condition) { ... } else if (otherCondition) { ... } else { ... }
C# checks the conditions from top to bottom and runs only the FIRST block whose condition is true. The else block runs when none of them is true.
Conditions can be combined with && (both must be true) and || (at least one must be true).
Always use braces { } even for one line - it prevents bugs when more code is added later.
The switch statement is cleaner when you compare ONE value against many fixed values.
Each case section ends with break (or return). C# does not allow ""falling through"" from one case with code into the next one.
default runs when no case matches, just like else.
Several cases can share one block by writing them one after another: case ""Sat"": case ""Sun"": ...
The ternary operator is a short if/else that gives back a value: string result = score >= 50 ? ""Pass"" : ""Fail"";";

            string code = @"using System;

class Program
{
    static void Main()
    {
        int score = 78;

        if (score >= 90)
        {
            Console.WriteLine(""Grade: A"");
        }
        else if (score >= 70)
        {
            Console.WriteLine(""Grade: B"");      // this one runs
        }
        else
        {
            Console.WriteLine(""Grade: C"");
        }

        string day = ""Sat"";
        switch (day)
        {
            case ""Sat"":
            case ""Sun"":
                Console.WriteLine(""Weekend"");
                break;
            case ""Mon"":
                Console.WriteLine(""Start of the week"");
                break;
            default:
                Console.WriteLine(""Weekday"");
                break;
        }

        string result = score >= 50 ? ""Pass"" : ""Fail"";
        Console.WriteLine(result);
    }
}";
            int lessonId = AddLesson(categoryId, "if/else & switch", "Beginner", 1, content, code);
            AddQuestion(lessonId, "In: if (x > 5) {A} else if (x > 2) {B} else {C} - which block runs when x = 8?",
                "Only block A", "Blocks A and B", "Only block C", "All three blocks", "A");
            AddQuestion(lessonId, "Which keyword normally ends each case section in a switch statement?",
                "stop", "exit", "end", "break", "D");
            AddQuestion(lessonId, "When does the default section of a switch run?",
                "Always, before the cases", "When no case matches", "After every case", "Never", "B");
            AddQuestion(lessonId, "What is the value of s after: int a = 10; string s = a > 5 ? \"big\" : \"small\";",
                "\"small\"", "true", "\"big\"", "It does not compile", "C");
            return lessonId;
        }

        private static int AddLoopsLesson(int categoryId)
        {
            string content = @"Loops repeat a block of code. C# has four kinds of loops:
- for: best when you know how many times to repeat. for (int i = 0; i < 5; i++) has a start, a condition and a step.
- while: repeats while the condition is true. The condition is checked BEFORE each run, so the body may run zero times.
- do...while: checks the condition AFTER each run, so the body always runs at least once (good for menus).
- foreach: visits every item of an array or collection, without needing an index.
break leaves the loop immediately. continue skips the rest of the current repetition and jumps to the next one.
Watch out for infinite loops: the condition must become false at some point, for example by changing the counter.
Off-by-one errors are very common: i < 5 starting at 0 runs 5 times (0, 1, 2, 3, 4), but i <= 5 runs 6 times.
Loops can be nested (a loop inside a loop), for example to print a multiplication table.
Choose the loop that makes your intention clearest to the reader.";

            string code = @"using System;

class Program
{
    static void Main()
    {
        // for: known number of repetitions
        for (int i = 1; i <= 5; i++)
        {
            Console.Write(i + "" "");
        }
        Console.WriteLine();

        // while: repeat while a condition is true
        int countdown = 3;
        while (countdown > 0)
        {
            Console.WriteLine(""Countdown: "" + countdown);
            countdown--;
        }

        // do...while: the body runs at least once
        int number = 10;
        do
        {
            Console.WriteLine(""do-while ran with "" + number);
            number++;
        } while (number < 5);

        // foreach with continue and break
        string[] fruits = { ""apple"", ""banana"", ""cherry"", ""date"" };
        foreach (string fruit in fruits)
        {
            if (fruit == ""banana"")
            {
                continue;   // skip banana
            }
            if (fruit == ""date"")
            {
                break;      // stop before date
            }
            Console.WriteLine(fruit);
        }
    }
}";
            int lessonId = AddLesson(categoryId, "Loops", "Beginner", 2, content, code);
            AddQuestion(lessonId, "How many times does the body of for (int i = 0; i < 5; i++) run?",
                "4", "5", "6", "It never stops", "B");
            AddQuestion(lessonId, "Which loop always runs its body at least once?",
                "do...while", "while", "for", "foreach", "A");
            AddQuestion(lessonId, "What does continue do inside a loop?",
                "It exits the loop", "It restarts the program", "It skips to the next repetition", "It pauses the loop", "C");
            AddQuestion(lessonId, "Which loop is the simplest way to visit every element of a collection?",
                "goto", "do...while", "switch", "foreach", "D");
            return lessonId;
        }

        // ---------------- Object-Oriented Programming ----------------

        private static int AddClassesLesson(int categoryId)
        {
            string content = @"A CLASS is a blueprint that describes data (fields and properties) and behavior (methods). An OBJECT is a real instance made from that blueprint with the new keyword.
Example: class Car describes all cars; new Car() creates one particular car in memory.
Fields store the object's data. Usually fields are private, so other code cannot change them directly. This is called ENCAPSULATION.
Properties (get / set) give controlled access to the data. A setter can check a value before saving it.
Auto-properties such as public string Name { get; set; } are a short form when no checks are needed.
A CONSTRUCTOR is a special method with the same name as the class and no return type. It runs automatically when the object is created and sets the starting values.
Methods are functions that belong to the class and work with its data.
The keyword this means ""the current object"".
Access modifiers control who can see a member: public (everyone), private (only inside the class), protected (the class and its children), internal (the same project).
Every object has its own copy of the fields, so changing one account's balance does not change another account.
static members belong to the class itself, not to one object.";

            string code = @"using System;

class BankAccount
{
    private decimal balance;               // field: hidden data

    public string Owner { get; set; }      // auto-property

    public decimal Balance                 // read-only property
    {
        get { return balance; }
    }

    public BankAccount(string owner, decimal startBalance)   // constructor
    {
        this.Owner = owner;
        this.balance = startBalance;
    }

    public void Deposit(decimal amount)    // method with a check
    {
        if (amount <= 0)
        {
            Console.WriteLine(""Amount must be positive."");
            return;
        }
        balance += amount;
    }
}

class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount(""Ana"", 100m);
        account.Deposit(50m);
        account.Deposit(-5m);
        Console.WriteLine(account.Owner + "" has "" + account.Balance);   // Ana has 150
    }
}";
            int lessonId = AddLesson(categoryId, "Classes & Objects", "Intermediate", 1, content, code);
            AddQuestion(lessonId, "Which keyword creates a new object from a class?",
                "class", "this", "new", "create", "C");
            AddQuestion(lessonId, "What is a constructor?",
                "A method that deletes an object", "A special method that runs when an object is created",
                "A private field", "A kind of loop", "B");
            AddQuestion(lessonId, "Which access modifier makes a member visible ONLY inside its own class?",
                "public", "protected", "internal", "private", "D");
            AddQuestion(lessonId, "What is the relationship between a class and an object?",
                "An object is an instance of a class", "They are exactly the same thing",
                "A class is an instance of an object", "A class can have only one object", "A");
            return lessonId;
        }

        private static int AddInheritanceLesson(int categoryId)
        {
            string content = @"INHERITANCE lets a new class (the child or derived class) reuse the code of an existing class (the parent or base class). It is written with a colon: class Dog : Animal
The child gets all public and protected members of the parent and can add its own. This is an ""is-a"" relationship: a Dog IS an Animal.
In C# a class can have only ONE direct parent class, but it can implement many interfaces.
POLYMORPHISM means ""many forms"": the same method call can behave differently depending on the real type of the object.
To allow this, the parent marks a method virtual (or abstract), and the child replaces it with override.
An abstract class cannot be created with new; it exists only to be inherited. An abstract method has no body, and every child must override it.
A variable of the parent type can hold a child object: Animal a = new Dog(); then a.Speak() runs the Dog version.
The base keyword calls the parent's version: base.Describe() or a constructor : base(name).
The sealed keyword stops a class from being inherited any further.
Every class in C# inherits from object. That is why every object has ToString(), Equals() and GetHashCode().";

            string code = @"using System;
using System.Collections.Generic;

abstract class Animal
{
    public string Name { get; set; }

    protected Animal(string name)
    {
        Name = name;
    }

    public abstract string Speak();         // children MUST override

    public virtual string Describe()         // children MAY override
    {
        return Name + "" is an animal."";
    }
}

class Dog : Animal
{
    public Dog(string name) : base(name) { }

    public override string Speak()
    {
        return ""Woof"";
    }
}

class Cat : Animal
{
    public Cat(string name) : base(name) { }

    public override string Speak()
    {
        return ""Meow"";
    }

    public override string Describe()
    {
        return base.Describe() + "" It likes to sleep."";
    }
}

class Program
{
    static void Main()
    {
        List<Animal> animals = new List<Animal>();
        animals.Add(new Dog(""Rex""));
        animals.Add(new Cat(""Tom""));

        foreach (Animal animal in animals)
        {
            // Same call, different behavior: polymorphism
            Console.WriteLine(animal.Name + "" says "" + animal.Speak());
            Console.WriteLine(animal.Describe());
        }
    }
}";
            int lessonId = AddLesson(categoryId, "Inheritance & Polymorphism", "Intermediate", 2, content, code);
            AddQuestion(lessonId, "How do you write that class Dog inherits from class Animal?",
                "class Dog extends Animal", "class Animal : Dog", "class Dog : Animal", "class Dog inherits Animal", "C");
            AddQuestion(lessonId, "Which keyword does a child class use to replace a virtual method?",
                "override", "new", "virtual", "base", "A");
            AddQuestion(lessonId, "Can you create an object of an abstract class with new?",
                "Yes, always", "Only inside Main", "Only if it has no methods", "No, it can only be inherited", "D");
            AddQuestion(lessonId, "How many classes can a C# class inherit from directly?",
                "None", "Only one", "Two", "As many as you want", "B");
            return lessonId;
        }

        // ---------------- Collections ----------------

        private static int AddArraysLesson(int categoryId)
        {
            string content = @"An ARRAY stores a fixed number of values of the same type, one after another in memory.
Create an array: int[] numbers = new int[5]; makes 5 ints, and every element starts at 0.
You can also fill it directly: string[] days = { ""Mon"", ""Tue"", ""Wed"" };
Elements are reached with an INDEX in square brackets. Indexes start at 0, so the last element is at Length - 1.
Using an index outside the range (for example numbers[5] in an array of 5) throws an IndexOutOfRangeException.
The Length property tells how many elements the array has. The size cannot change after creation - use List<T> when you need to add or remove items.
Loop through an array with for (when you need the index) or with foreach (when you only need the values).
The Array class has useful static methods: Array.Sort(arr), Array.Reverse(arr), Array.IndexOf(arr, value).
Multi-dimensional arrays store tables: int[,] grid = new int[3, 4]; has 3 rows and 4 columns.
Arrays are reference types: if you assign one array variable to another, both point to the SAME array.";

            string code = @"using System;

class Program
{
    static void Main()
    {
        int[] scores = { 72, 95, 58, 88, 64 };

        Console.WriteLine(""Number of scores: "" + scores.Length);
        Console.WriteLine(""First: "" + scores[0] + "", Last: "" + scores[scores.Length - 1]);

        int sum = 0;
        for (int i = 0; i < scores.Length; i++)
        {
            sum += scores[i];
        }
        double average = (double)sum / scores.Length;
        Console.WriteLine(""Average: "" + average);       // 75.4

        Array.Sort(scores);
        Console.Write(""Sorted: "");
        foreach (int score in scores)
        {
            Console.Write(score + "" "");
        }
        Console.WriteLine();

        int[,] grid = new int[2, 3];
        grid[1, 2] = 7;
        Console.WriteLine(""grid[1,2] = "" + grid[1, 2]);
    }
}";
            int lessonId = AddLesson(categoryId, "Arrays", "Beginner", 1, content, code);
            AddQuestion(lessonId, "What is the index of the first element of a C# array?",
                "1", "-1", "0", "It depends on the type", "C");
            AddQuestion(lessonId, "Which property gives the number of elements of an array?",
                "Length", "Count", "Size", "Total", "A");
            AddQuestion(lessonId, "int[] numbers = new int[5]; What happens when you read numbers[5]?",
                "It returns 0", "The array grows", "It returns null", "An IndexOutOfRangeException is thrown", "D");
            AddQuestion(lessonId, "What is the starting value of each element in new int[3]?",
                "null", "0", "1", "A random number", "B");
            return lessonId;
        }

        private static int AddListDictionaryLesson(int categoryId)
        {
            string content = @"Generic collections live in the namespace System.Collections.Generic. The <T> means YOU choose the element type, so the compiler checks the types for you.
List<T> is like an array that can grow and shrink:
- Add(item) adds at the end; Insert(index, item) adds at a position.
- Remove(item) removes the first match; RemoveAt(index) removes by position.
- Count gives the number of items (arrays use Length, lists use Count).
- Contains(item) checks whether an item exists; Sort() sorts the list.
Dictionary<TKey, TValue> stores KEY-VALUE pairs and finds a value by its key very quickly.
- Keys must be unique: Add with an existing key throws an exception, while dict[key] = value adds or replaces.
- Reading dict[key] for a missing key throws KeyNotFoundException; use ContainsKey or TryGetValue to be safe.
- A foreach over a dictionary gives KeyValuePair items with .Key and .Value.
Use a List when order matters and you work by position; use a Dictionary when you look things up by a key, like a phone book.";

            string code = @"using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> names = new List<string>();
        names.Add(""Ana"");
        names.Add(""Ben"");
        names.Add(""Cara"");
        names.Insert(0, ""Zed"");
        names.Remove(""Ben"");
        names.Sort();                         // Ana, Cara, Zed

        Console.WriteLine(""Count: "" + names.Count);
        foreach (string name in names)
        {
            Console.WriteLine(name);
        }

        Dictionary<string, int> ages = new Dictionary<string, int>();
        ages.Add(""Ana"", 21);
        ages[""Ben""] = 19;
        ages[""Ana""] = 22;                   // replaces the old value

        int age;
        if (ages.TryGetValue(""Cara"", out age))
        {
            Console.WriteLine(""Cara is "" + age);
        }
        else
        {
            Console.WriteLine(""Cara not found"");
        }

        foreach (KeyValuePair<string, int> pair in ages)
        {
            Console.WriteLine(pair.Key + "" -> "" + pair.Value);
        }
    }
}";
            int lessonId = AddLesson(categoryId, "List<T> & Dictionary", "Intermediate", 2, content, code);
            AddQuestion(lessonId, "Which property gives the number of items in a List<T>?",
                "Length", "Size", "Count", "Items", "C");
            AddQuestion(lessonId, "What happens when you call ages.Add(\"Ana\", 5) and the key \"Ana\" already exists?",
                "The value is replaced", "A second \"Ana\" is added", "Nothing happens", "An ArgumentException is thrown", "D");
            AddQuestion(lessonId, "Which method reads a Dictionary value safely, without an exception when the key is missing?",
                "TryGetValue", "Get", "Find", "ReadValue", "A");
            AddQuestion(lessonId, "Which namespace contains List<T> and Dictionary<TKey, TValue>?",
                "System.IO", "System.Collections.Generic", "System.Text", "System.Drawing", "B");
            return lessonId;
        }

        // ---------------- Exception Handling ----------------

        private static int AddTryCatchLesson(int categoryId)
        {
            string content = @"An EXCEPTION is an error that happens while the program is running, for example dividing by zero, opening a missing file or converting invalid text to a number.
If an exception is not handled, the program crashes. A try/catch block lets you handle it gracefully.
- try: contains the code that might fail.
- catch: runs only if an exception of a matching type is thrown inside try. You can write several catch blocks, from the MOST SPECIFIC type to the most general (Exception) - the compiler gives an error if the order is wrong.
- finally: runs ALWAYS, whether an exception happened or not. It is used for clean-up, like closing files or database connections.
The exception object, as in catch (FormatException ex), gives details: ex.Message describes the problem.
Common types: FormatException, DivideByZeroException, NullReferenceException, IndexOutOfRangeException, FileNotFoundException.
The using statement is a shortcut that calls Dispose() automatically at the end - like a built-in finally.
Do not use exceptions for normal decisions: check with if or TryParse when you can.
Catch only what you can handle, and show friendly messages to users instead of technical details.";

            string code = @"using System;

class Program
{
    static void Main()
    {
        string[] inputs = { ""10"", ""abc"", ""0"" };

        foreach (string input in inputs)
        {
            try
            {
                int number = int.Parse(input);
                int result = 100 / number;
                Console.WriteLine(""100 / "" + number + "" = "" + result);
            }
            catch (FormatException)
            {
                Console.WriteLine(""'"" + input + ""' is not a number."");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(""Math error: "" + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(""Unexpected error: "" + ex.Message);
            }
            finally
            {
                Console.WriteLine(""Finished checking '"" + input + ""'"");
            }
        }
    }
}";
            int lessonId = AddLesson(categoryId, "try/catch/finally", "Intermediate", 1, content, code);
            AddQuestion(lessonId, "When does the finally block run?",
                "Only when an exception is thrown", "Only when no exception is thrown", "Always", "Never", "C");
            AddQuestion(lessonId, "In what order should several catch blocks be written?",
                "From the most specific type to the most general", "From the most general to the most specific",
                "Alphabetically", "The order does not matter", "A");
            AddQuestion(lessonId, "Which exception does int.Parse(\"abc\") throw?",
                "DivideByZeroException", "NullReferenceException", "IndexOutOfRangeException", "FormatException", "D");
            AddQuestion(lessonId, "Which property of an exception contains a description of the error?",
                "ex.Text", "ex.Message", "ex.Error", "ex.Info", "B");
            return lessonId;
        }

        private static int AddCustomExceptionsLesson(int categoryId)
        {
            string content = @"Besides the built-in exceptions, you can create your OWN exception classes for errors that belong to your program, such as InsufficientFundsException or InvalidGradeException.
A custom exception is a normal class that inherits from Exception (directly or through another exception class). By convention its name ends with ""Exception"".
Usually you add a constructor that passes the message (and optionally an inner exception) to the base class: public MyException(string message) : base(message) { }
You can also add extra properties that carry useful data, for example the amount of money that was missing.
Use the throw keyword to raise the exception when a rule is broken: throw new InsufficientFundsException(...);
The caller catches it like any other exception: catch (InsufficientFundsException ex) { ... }
Custom exceptions make code easier to read, because each catch block clearly says WHICH problem it handles.
Inside a catch block, writing only throw; re-throws the same exception and keeps the original stack trace (throw ex; would reset it).
Wrapping a low-level exception as the InnerException of your own exception hides technical details from the user but keeps them for debugging.
This application does exactly that: the repositories turn a SqliteException into a friendly DatabaseException.";

            string code = @"using System;

class InsufficientFundsException : Exception
{
    public decimal Missing { get; private set; }

    public InsufficientFundsException(string message, decimal missing)
        : base(message)
    {
        Missing = missing;
    }
}

class Wallet
{
    public decimal Balance { get; private set; }

    public Wallet(decimal balance)
    {
        Balance = balance;
    }

    public void Pay(decimal amount)
    {
        if (amount > Balance)
        {
            throw new InsufficientFundsException(""Not enough money."", amount - Balance);
        }
        Balance -= amount;
    }
}

class Program
{
    static void Main()
    {
        Wallet wallet = new Wallet(50m);
        try
        {
            wallet.Pay(30m);
            wallet.Pay(40m);      // only 20 left -> exception
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine(ex.Message + "" Missing: "" + ex.Missing);   // Missing: 20
        }
        Console.WriteLine(""Balance: "" + wallet.Balance);                 // Balance: 20
    }
}";
            int lessonId = AddLesson(categoryId, "Custom Exceptions", "Advanced", 2, content, code);
            AddQuestion(lessonId, "Which class should a custom exception inherit from?",
                "Program", "Exception", "Error", "Console", "B");
            AddQuestion(lessonId, "Which keyword raises (starts) an exception?",
                "catch", "raise", "error", "throw", "D");
            AddQuestion(lessonId, "What is the naming convention for exception classes?",
                "Start with \"Ex\"", "Use only capital letters", "End with \"Exception\"", "End with \"Error\"", "C");
            AddQuestion(lessonId, "Inside a catch block, which statement re-throws the exception and keeps the original stack trace?",
                "throw;", "throw ex;", "rethrow;", "return ex;", "A");
            return lessonId;
        }

        // ---------------- Helpers ----------------

        /// <summary>Creates and saves one lesson, returns its new Id.</summary>
        private static int AddLesson(int categoryId, string title, string difficulty, int orderNo,
            string content, string code)
        {
            Lesson lesson = new Lesson();
            lesson.CategoryId = categoryId;
            lesson.Title = title;
            lesson.Difficulty = difficulty;
            lesson.OrderNo = orderNo;
            lesson.Content = ToWindowsNewLines(content);
            lesson.CodeExample = ToWindowsNewLines(code);
            int lessonId = lessonRepository.Add(lesson);
            // Every lesson is also split into short slides for the slide player
            SlideSeedData.AddSlides(lessonId, title);
            return lessonId;
        }

        /// <summary>Creates and saves one question.</summary>
        private static void AddQuestion(int lessonId, string text, string optionA, string optionB,
            string optionC, string optionD, string correctOption)
        {
            Question question = new Question();
            question.LessonId = lessonId;
            question.QuestionText = text;
            question.OptionA = optionA;
            question.OptionB = optionB;
            question.OptionC = optionC;
            question.OptionD = optionD;
            question.CorrectOption = correctOption;
            questionRepository.Add(question);
        }

        /// <summary>
        /// A multi-line TextBox only breaks lines on "\r\n", so we make sure every line ends that way,
        /// no matter how this source file was saved.
        /// </summary>
        private static string ToWindowsNewLines(string text)
        {
            return text.Replace("\r\n", "\n").Replace("\n", "\r\n");
        }
    }
}
