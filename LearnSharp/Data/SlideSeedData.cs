using System;
using System.Collections.Generic;
using LearnSharp.Models;

namespace LearnSharp.Data
{
    /// <summary>
    /// The slide content of the 10 lessons of the built-in course. Every lesson is split into 5-7 short slides:
    /// Intro (with a real-life analogy), Concept, Code, Check (a small interactive question)
    /// and Summary. The texts are verbatim strings (@"..."): inside them a quote is written as "".
    /// </summary>
    public static class SlideSeedData
    {
        private static readonly LessonSlideRepository slideRepository = new LessonSlideRepository();

        /// <summary>The titles of the lessons we have slides for.</summary>
        private static readonly List<string> KnownTitles = new List<string>
        {
            "Variables & Data Types", "Input/Output & Operators", "if/else & switch", "Loops",
            "Classes & Objects", "Inheritance & Polymorphism", "Arrays", "List<T> & Dictionary",
            "try/catch/finally", "Custom Exceptions"
        };

        /// <summary>True when the built-in course has slides for a lesson with this title.</summary>
        public static bool HasSlidesFor(string lessonTitle)
        {
            return KnownTitles.Contains(lessonTitle ?? "");
        }

        /// <summary>
        /// Adds the slides of one lesson, chosen by its title. Unknown titles add nothing.
        /// Used by the first seed AND by the upgrade of an old database.
        /// </summary>
        public static void AddSlides(int lessonId, string lessonTitle)
        {
            switch (lessonTitle)
            {
                case "Variables & Data Types": AddVariablesSlides(lessonId); break;
                case "Input/Output & Operators": AddInputOutputSlides(lessonId); break;
                case "if/else & switch": AddIfSwitchSlides(lessonId); break;
                case "Loops": AddLoopsSlides(lessonId); break;
                case "Classes & Objects": AddClassesSlides(lessonId); break;
                case "Inheritance & Polymorphism": AddInheritanceSlides(lessonId); break;
                case "Arrays": AddArraysSlides(lessonId); break;
                case "List<T> & Dictionary": AddListDictionarySlides(lessonId); break;
                case "try/catch/finally": AddTryCatchSlides(lessonId); break;
                case "Custom Exceptions": AddCustomExceptionsSlides(lessonId); break;
            }
        }

        // ---------------- C# Basics ----------------

        private static void AddVariablesSlides(int lessonId)
        {
            AddSlide(lessonId, 1, "Intro", "Variables are labeled boxes",
@"Imagine a kitchen full of jars with labels: ""Sugar"", ""Salt"", ""Rice"".
A variable is the same idea: a labeled box in memory that holds one value.
The label is the variable's NAME. What may go inside is decided by its TYPE.",
                "", "", "");

            AddSlide(lessonId, 2, "Concept", "Every variable has a type",
@"• int: whole numbers like 42
• double: numbers with decimals like 3.14
• decimal: precise numbers, best for money (19.99m)
• bool: only true or false
• char: one character in single quotes, 'A'
• string: text in double quotes, ""Hello""",
                "", "", "");

            AddSlide(lessonId, 3, "Code", "Declaring variables",
@"Write the type, the name, and (optionally) a starting value.
var lets the compiler find the type from the value. const can never change.",
@"int age = 20;
double height = 1.75;
decimal price = 19.99m;
bool isStudent = true;
char grade = 'A';
string name = ""Sara"";
var city = ""London"";      // city is a string
const double Pi = 3.14159; // can never change

Console.WriteLine(name + "" is "" + age);",
                "", "");

            AddSlide(lessonId, 4, "Concept", "C# is strongly typed",
@"Once a variable has a type, it keeps it forever.
You cannot put text into an int box - the compiler stops you before the program even runs.
This catches many mistakes early.",
                "", "", "");

            AddSlide(lessonId, 5, "Check", "Quick check",
@"var looks at the value 10, which is a whole number, so x becomes an int.",
                "", "Fill the blank: in  var x = 10;  the type of x is ___", "int");

            AddSlide(lessonId, 6, "Check", "True or false?",
@"Correct answer: False. A string can not be stored in an int variable - this is a compile-time error.",
                "", "True or false: the line  int n = \"5\";  compiles without errors.", "False");

            AddSlide(lessonId, 7, "Summary", "What you learned",
@"• A variable is a named box that stores a value
• The type decides what the box can hold
• Use decimal for money, bool for yes/no
• var infers the type, const never changes",
                "", "", "");
        }

        private static void AddInputOutputSlides(int lessonId)
        {
            AddSlide(lessonId, 1, "Intro", "Talking to the user",
@"A console program is like a conversation at a ticket counter.
The program asks a question (output), the user answers (input), and the program reacts.
In C# the Console class does all the talking.",
                "", "", "");

            AddSlide(lessonId, 2, "Concept", "Reading and writing",
@"• Console.WriteLine(text) prints text and moves to a new line
• Console.Write(text) prints but stays on the same line
• Console.ReadLine() reads a whole line - and ALWAYS returns a string
• int.TryParse converts text to a number safely",
                "", "", "");

            AddSlide(lessonId, 3, "Code", "Input with TryParse",
@"TryParse returns false instead of crashing when the text is not a number.
$""..."" (string interpolation) puts values inside the text.",
@"Console.Write(""Enter a number: "");
string input = Console.ReadLine();

int number;
if (int.TryParse(input, out number))
{
    Console.WriteLine($""Double: {number * 2}"");
}
else
{
    Console.WriteLine(""Not a number!"");
}",
                "", "");

            AddSlide(lessonId, 4, "Concept", "Operators",
@"• Arithmetic: + - * / and % (the remainder)
• Comparison: == != < > <= >= give a bool
• Logical: && (and), || (or), ! (not)
• Careful: int / int gives an int, so 7 / 2 is 3",
                "", "", "");

            AddSlide(lessonId, 5, "Check", "What does this print?",
@"Both numbers are int, so C# does integer division and throws the decimal part away: 7 / 2 is 3.",
@"int a = 7;
int b = 2;
Console.WriteLine(a / b);",
                "What does this code print?", "3");

            AddSlide(lessonId, 6, "Check", "The remainder",
@"10 divided by 3 is 3 with 1 left over. The % operator gives that remainder: 1.",
@"Console.WriteLine(10 % 3);",
                "What does this code print?", "1");

            AddSlide(lessonId, 7, "Summary", "What you learned",
@"• WriteLine prints, ReadLine reads a string
• Use int.TryParse to convert text safely
• % gives the remainder of a division
• int / int drops the decimals",
                "", "", "");
        }

        // ---------------- Control Flow ----------------

        private static void AddIfSwitchSlides(int lessonId)
        {
            AddSlide(lessonId, 1, "Intro", "Making decisions",
@"Every morning you decide: ""If it rains, I take an umbrella, else I take sunglasses.""
Programs decide the same way. The if statement checks a condition (true or false)
and runs different code for each answer.",
                "", "", "");

            AddSlide(lessonId, 2, "Concept", "if, else if, else",
@"• if (condition) runs its block when the condition is true
• else if checks another condition when the first was false
• else runs when nothing above was true
• Only ONE block of the chain runs - the first true one",
                "", "", "");

            AddSlide(lessonId, 3, "Code", "A grade calculator",
@"The conditions are checked from top to bottom. The first true one wins.",
@"int score = 82;

if (score >= 90)
{
    Console.WriteLine(""Grade A"");
}
else if (score >= 75)
{
    Console.WriteLine(""Grade B"");
}
else
{
    Console.WriteLine(""Try again"");
}",
                "", "");

            AddSlide(lessonId, 4, "Code", "switch for many fixed values",
@"switch compares one value with many cases. break ends each case.
default runs when no case matches.",
@"int day = 3;
switch (day)
{
    case 1:
        Console.WriteLine(""Monday"");
        break;
    case 3:
        Console.WriteLine(""Wednesday"");
        break;
    default:
        Console.WriteLine(""Another day"");
        break;
}",
                "", "");

            AddSlide(lessonId, 5, "Check", "Fill the blank",
@"Each case section normally ends with break, so the program leaves the switch.",
                "", "Fill the blank: in a switch, each case section normally ends with the keyword ___", "break");

            AddSlide(lessonId, 6, "Check", "What does this print?",
@"8 > 5 is true, so the first block runs and the rest of the chain is skipped: it prints A.",
@"int x = 8;
if (x > 5) Console.WriteLine(""A"");
else if (x > 2) Console.WriteLine(""B"");
else Console.WriteLine(""C"");",
                "What does this code print?", "A");

            AddSlide(lessonId, 7, "Summary", "What you learned",
@"• if / else if / else choose ONE path
• Conditions are bool expressions
• switch is clean for many fixed values
• break ends a case, default catches the rest",
                "", "", "");
        }

        private static void AddLoopsSlides(int lessonId)
        {
            AddSlide(lessonId, 1, "Intro", "Doing things again and again",
@"A coach says: ""Run 5 laps."" You do not get 5 separate orders - one rule repeats.
A loop is that rule in code. It repeats a block while a condition is true.",
                "", "", "");

            AddSlide(lessonId, 2, "Concept", "Four kinds of loops",
@"• for: when you know how many times (count from 0 to 4)
• while: repeat while a condition is true (checked FIRST)
• do-while: runs at least once (condition checked AFTER)
• foreach: visit every item of a collection",
                "", "", "");

            AddSlide(lessonId, 3, "Code", "for and foreach",
@"The for loop has three parts: start; condition; step.",
@"for (int i = 1; i <= 3; i++)
{
    Console.WriteLine(""Lap "" + i);
}

string[] names = { ""Ana"", ""Ben"" };
foreach (string name in names)
{
    Console.WriteLine(""Hi "" + name);
}",
                "", "");

            AddSlide(lessonId, 4, "Concept", "break and continue",
@"• break leaves the loop immediately
• continue skips the rest of this round and starts the next one
• Be careful: a condition that is never false makes an endless loop",
                "", "", "");

            AddSlide(lessonId, 5, "Check", "Count the rounds",
@"i takes the values 0, 1 and 2. When i becomes 3, i < 3 is false and the loop stops: 3 times.",
@"for (int i = 0; i < 3; i++)
{
    Console.WriteLine(""Hello"");
}",
                "How many times is \"Hello\" printed?", "3");

            AddSlide(lessonId, 6, "Check", "True or false?",
@"Correct answer: True. do-while checks its condition at the END, so the body always runs at least once.",
                "", "True or false: a do-while loop always runs its body at least once.", "True");

            AddSlide(lessonId, 7, "Summary", "What you learned",
@"• for when you know the count, while for a condition
• do-while runs at least once
• foreach visits every item
• break leaves, continue skips to the next round",
                "", "", "");
        }

        // ---------------- Object-Oriented Programming ----------------

        private static void AddClassesSlides(int lessonId)
        {
            AddSlide(lessonId, 1, "Intro", "Blueprints and houses",
@"An architect draws ONE blueprint, and builders make many houses from it.
In C# the blueprint is a CLASS, and each house is an OBJECT.
Every house has its own color and address, but all follow the same plan.",
                "", "", "");

            AddSlide(lessonId, 2, "Concept", "What is inside a class",
@"• Fields: the data, usually private
• Properties: safe public access to the data (get / set)
• Methods: what the object can DO
• Constructor: a special method that runs when the object is created",
                "", "", "");

            AddSlide(lessonId, 3, "Code", "A bank account class",
@"The balance is private: only Deposit can change it. That is ENCAPSULATION.",
@"class BankAccount
{
    private decimal balance;

    public string Owner { get; set; }

    public BankAccount(string owner)
    {
        Owner = owner;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0) balance += amount;
    }
}",
                "", "");

            AddSlide(lessonId, 4, "Code", "Creating objects with new",
@"new calls the constructor and gives you a fresh object.",
@"BankAccount a = new BankAccount(""Sara"");
BankAccount b = new BankAccount(""Omar"");

a.Deposit(100);
Console.WriteLine(a.Owner); // Sara
Console.WriteLine(b.Owner); // Omar",
                "", "");

            AddSlide(lessonId, 5, "Check", "Fill the blank",
@"The keyword new creates an object and runs its constructor.",
                "", "Fill the blank: BankAccount acc = ___ BankAccount(\"Ana\");", "new");

            AddSlide(lessonId, 6, "Check", "True or false?",
@"Correct answer: False. A private member can only be used INSIDE its own class.",
                "", "True or false: a private field can be changed directly from any other class.", "False");

            AddSlide(lessonId, 7, "Summary", "What you learned",
@"• A class is the blueprint, an object is the thing built from it
• Fields hold data, methods hold behavior
• The constructor runs when you write new
• private + public methods = encapsulation",
                "", "", "");
        }

        private static void AddInheritanceSlides(int lessonId)
        {
            AddSlide(lessonId, 1, "Intro", "Family traits",
@"Children inherit traits from their parents - eye color, maybe a funny laugh.
In C# a child class inherits the fields and methods of a parent class,
and can add or change things of its own.",
                "", "", "");

            AddSlide(lessonId, 2, "Concept", "Inheritance",
@"• Write class Dog : Animal to make Dog a child of Animal
• Dog gets everything public and protected from Animal
• A class can inherit from only ONE class directly
• Use it for ""is a"" relations: a Dog IS an Animal",
                "", "", "");

            AddSlide(lessonId, 3, "Concept", "Polymorphism",
@"""Many shapes"": the same method call does different things for different objects.
• The parent marks a method virtual (or abstract)
• The child replaces it with override
• Calling animal.Speak() runs the version of the REAL object",
                "", "", "");

            AddSlide(lessonId, 4, "Code", "Animals that speak",
@"The list holds Animal references, but each object answers in its own way.",
@"class Animal
{
    public virtual string Speak() { return ""..."";  }
}
class Dog : Animal
{
    public override string Speak() { return ""Woof""; }
}
class Cat : Animal
{
    public override string Speak() { return ""Meow""; }
}

Animal pet = new Cat();
Console.WriteLine(pet.Speak()); // Meow",
                "", "");

            AddSlide(lessonId, 5, "Check", "Fill the blank",
@"The child class uses override to replace a virtual method of its parent.",
                "", "Fill the blank: a child class replaces a virtual method with the keyword ___", "override");

            AddSlide(lessonId, 6, "Check", "True or false?",
@"Correct answer: False. C# allows only ONE direct base class. (A class can implement many interfaces, though.)",
                "", "True or false: in C# a class can inherit directly from two classes.", "False");

            AddSlide(lessonId, 7, "Summary", "What you learned",
@"• class Child : Parent reuses the parent's code
• Only one direct base class
• virtual + override = polymorphism
• abstract classes cannot be created with new",
                "", "", "");
        }

        // ---------------- Collections ----------------

        private static void AddArraysSlides(int lessonId)
        {
            AddSlide(lessonId, 1, "Intro", "A row of lockers",
@"Picture a school hallway with numbered lockers: 0, 1, 2, 3...
An array is that row: many values of the SAME type, each in a numbered place.
The number of a place is called its INDEX.",
                "", "", "");

            AddSlide(lessonId, 2, "Concept", "Array rules",
@"• All elements have the same type
• The size is fixed when the array is created
• The first index is 0, the last is Length - 1
• A wrong index throws IndexOutOfRangeException",
                "", "", "");

            AddSlide(lessonId, 3, "Code", "Creating and using arrays",
@"new int[5] makes 5 elements, all starting at 0.",
@"int[] scores = new int[5];   // 0, 0, 0, 0, 0
scores[0] = 90;

string[] days = { ""Mon"", ""Tue"", ""Wed"" };
Console.WriteLine(days[1]);       // Tue
Console.WriteLine(days.Length);   // 3

Array.Sort(scores);",
                "", "");

            AddSlide(lessonId, 4, "Check", "What does this print?",
@"Indexes start at 0, so index 2 is the THIRD element: 30.",
@"int[] numbers = { 10, 20, 30, 40 };
Console.WriteLine(numbers[2]);",
                "What does this code print?", "30");

            AddSlide(lessonId, 5, "Check", "Fill the blank",
@"Length gives the number of elements of an array.",
                "", "Fill the blank: days.___ gives the number of elements of the array days.", "Length");

            AddSlide(lessonId, 6, "Summary", "What you learned",
@"• An array stores many values of one type
• Indexes go from 0 to Length - 1
• The size can not change after creation
• new int[n] fills the array with zeros",
                "", "", "");
        }

        private static void AddListDictionarySlides(int lessonId)
        {
            AddSlide(lessonId, 1, "Intro", "A shopping list and a phone book",
@"A shopping list grows and shrinks while you shop - that is a List<T>.
A phone book finds a number by a NAME - that is a Dictionary.
Both live in the namespace System.Collections.Generic.",
                "", "", "");

            AddSlide(lessonId, 2, "Concept", "List<T>",
@"• Like an array, but it grows by itself
• Add, Remove, Contains, Insert
• Count gives the number of items
• T is the type of the items, for example List<string>",
                "", "", "");

            AddSlide(lessonId, 3, "Code", "Working with a List",
@"The list starts empty and grows with every Add.",
@"List<string> fruits = new List<string>();
fruits.Add(""Apple"");
fruits.Add(""Banana"");
fruits.Remove(""Apple"");

Console.WriteLine(fruits.Count);   // 1
Console.WriteLine(fruits[0]);      // Banana",
                "", "");

            AddSlide(lessonId, 4, "Code", "Dictionary: key -> value",
@"Every key is unique. TryGetValue reads safely, without an exception.",
@"Dictionary<string, int> ages = new Dictionary<string, int>();
ages.Add(""Ana"", 21);
ages[""Ben""] = 25;

int age;
if (ages.TryGetValue(""Ana"", out age))
{
    Console.WriteLine(""Ana is "" + age);
}",
                "", "");

            AddSlide(lessonId, 5, "Check", "Fill the blank",
@"A List uses Count (an array uses Length).",
                "", "Fill the blank: fruits.___ gives the number of items in a List.", "Count");

            AddSlide(lessonId, 6, "Check", "True or false?",
@"Correct answer: True. Keys must be unique, so Add with an existing key throws an ArgumentException.",
                "", "True or false: calling Add with a key that already exists in a Dictionary throws an exception.", "True");

            AddSlide(lessonId, 7, "Summary", "What you learned",
@"• List<T> is a growing array: Add, Remove, Count
• Dictionary<TKey, TValue> finds values by key
• Keys are unique
• Use TryGetValue to read safely",
                "", "", "");
        }

        // ---------------- Exception Handling ----------------

        private static void AddTryCatchSlides(int lessonId)
        {
            AddSlide(lessonId, 1, "Intro", "A safety net",
@"Acrobats work above a net. If they slip, the net catches them and the show goes on.
try/catch is the safety net of your program: when an error (an EXCEPTION) happens,
catch handles it instead of letting the program crash.",
                "", "", "");

            AddSlide(lessonId, 2, "Concept", "try, catch, finally",
@"• try: the code that might fail
• catch: runs only when an exception happens
• finally: runs ALWAYS, error or not (good for cleanup)
• Write specific catch blocks first, Exception last",
                "", "", "");

            AddSlide(lessonId, 3, "Code", "Catching a bad number",
@"int.Parse(""abc"") throws a FormatException, which our catch handles.",
@"try
{
    int n = int.Parse(""abc"");
    Console.WriteLine(n);
}
catch (FormatException ex)
{
    Console.WriteLine(""Not a number: "" + ex.Message);
}
finally
{
    Console.WriteLine(""Done"");
}",
                "", "");

            AddSlide(lessonId, 4, "Check", "Fill the blank",
@"The finally block runs whether an exception happened or not.",
                "", "Fill the blank: the block that ALWAYS runs, error or not, is called ___", "finally");

            AddSlide(lessonId, 5, "Check", "What does this print?",
@"Dividing an int by zero throws a DivideByZeroException, so the catch block prints Error.",
@"try
{
    int zero = 0;
    Console.WriteLine(10 / zero);
}
catch (DivideByZeroException)
{
    Console.WriteLine(""Error"");
}",
                "What does this code print?", "Error");

            AddSlide(lessonId, 6, "Summary", "What you learned",
@"• try holds risky code, catch handles the error
• finally always runs
• Catch specific exceptions first
• ex.Message describes the error",
                "", "", "");
        }

        private static void AddCustomExceptionsSlides(int lessonId)
        {
            AddSlide(lessonId, 1, "Intro", "Your own error messages",
@"A doctor does not just say ""You are sick"" - they name the exact problem.
Custom exceptions let your program name its own problems,
like InsufficientFundsException for a bank account.",
                "", "", "");

            AddSlide(lessonId, 2, "Concept", "Making your own exception",
@"• Create a class that inherits from Exception
• End the name with ""Exception""
• Pass the message to the base constructor
• Add extra properties if useful (for example Missing amount)",
                "", "", "");

            AddSlide(lessonId, 3, "Code", "Defining the exception",
@"base(message) sends the text to the Exception class, so ex.Message works.",
@"class InsufficientFundsException : Exception
{
    public decimal Missing { get; private set; }

    public InsufficientFundsException(decimal missing)
        : base(""Not enough money. Missing: "" + missing)
    {
        Missing = missing;
    }
}",
                "", "");

            AddSlide(lessonId, 4, "Code", "Throwing and catching it",
@"throw creates the error. The caller catches exactly this type.",
@"void Withdraw(decimal amount)
{
    if (amount > balance)
    {
        throw new InsufficientFundsException(amount - balance);
    }
    balance -= amount;
}

try { Withdraw(500); }
catch (InsufficientFundsException ex)
{
    Console.WriteLine(ex.Message);
}",
                "", "");

            AddSlide(lessonId, 5, "Check", "Fill the blank",
@"throw raises an exception, for example: throw new InsufficientFundsException(50);",
                "", "Fill the blank: to raise an exception you write ___ new MyException();", "throw");

            AddSlide(lessonId, 6, "Check", "True or false?",
@"Correct answer: True. A custom exception should inherit from Exception (directly or through another exception class).",
                "", "True or false: a custom exception class should inherit from Exception.", "True");

            AddSlide(lessonId, 7, "Summary", "What you learned",
@"• Custom exceptions inherit from Exception
• Their names end with ""Exception""
• throw raises them, catch handles them
• They make errors clear and specific",
                "", "", "");
        }

        // ---------------- Helper ----------------

        /// <summary>Creates and saves one slide.</summary>
        private static void AddSlide(int lessonId, int orderNo, string type, string title, string body,
            string code, string checkQuestion, string checkAnswer)
        {
            LessonSlide slide = new LessonSlide();
            slide.LessonId = lessonId;
            slide.OrderNo = orderNo;
            slide.SlideType = type;
            slide.Title = title;
            slide.Body = ToWindowsNewLines(body);
            slide.CodeExample = ToWindowsNewLines(code);
            slide.CheckQuestion = checkQuestion;
            slide.CheckAnswer = checkAnswer;
            slideRepository.Add(slide);
        }

        /// <summary>Makes every line end with "\r\n", which multi-line TextBoxes need.</summary>
        private static string ToWindowsNewLines(string text)
        {
            return (text ?? "").Replace("\r\n", "\n").Replace("\n", "\r\n");
        }
    }
}
