
using System.Collections;
using System.ComponentModel.Design;
using System.Net.Http.Headers;

Console.WriteLine("Hello, 2510B1!");

//DATATYPES

////STRING

//string userName = "Zaryab";

//char bloodGroup = 'B';

//Console.WriteLine(userName + " has blood group: " + bloodGroup);

////numbers

//byte age = 45;

//int idNum = 557;

//long largeNum = 1314546726374356743L;

//float height = 5.7F;

//double dNum = 998.54D;

//decimal deciNum = 78900.450M;

////Bool

//bool isValid = true;

//Console.WriteLine(age);

////Arithematic Operators

//Console.WriteLine(76 + 90);
//Console.WriteLine(176 - 90);
//Console.WriteLine(6 * 9);
//Console.WriteLine(75 / 5);
//Console.WriteLine(77 % 5);


////Assignment Operators

//int num = 12;

//Console.WriteLine(num += 4); //num = num + 4 
//Console.WriteLine(num -= 4); //num = num - 4 
//Console.WriteLine(num *= 4); //num = num * 4 
//Console.WriteLine(num /= 4); //num = num / 4 
//Console.WriteLine(num %= 4); //num = num % 4 


//Comparision Operators

//int a = 45; int b = 75;

//Console.WriteLine(a == b); //F
//Console.WriteLine(a != b); //T
//Console.WriteLine(a <= b); //T
//Console.WriteLine(a >= b); //F
//Console.WriteLine(a > b); //F
//Console.WriteLine(a < b); //T


//LOGICAL OPERATORS (AND &&, OR ||, NOT !)
////AND
//// T     T  = T
//// T     F  = F
//// F     T  = F
//// F     F  = F
//Console.Write(a <= b && a != b);// T
//Console.Write(a >= b && a != b);// F


////OR
//// T     T  = T
//// T     F  = T
//// F     T  = T
//// F     F  = F
//Console.WriteLine(a <= b || a != b); //T
//Console.WriteLine(a >= b || a != b); //T
//Console.WriteLine(a >= b || a == b); //F

////NOT !

//Console.WriteLine(!(a == b));
//Console.WriteLine(a != b);

//// Salary System

//Console.WriteLine("Enter salary...");

//int salary = Int32.Parse(Console.ReadLine());

////Console.WriteLine("Your salary: " + salary);

//if(salary > 100000 && !(salary >= 140000))
//{
//    Console.WriteLine("Good Salary Package");
//}
//else if(salary < 100000)
//{
//    Console.WriteLine("Do you get fuel allowance");
//    string answer = Console.ReadLine();

//    answer = answer.ToLower();

//    if(answer == "yes" || answer == "y")
//    {
//        Console.WriteLine("Achi bat he!");
//    }
//    else if(answer == "no" || answer == "n")
//    {
//        Console.WriteLine("Try to switch your Job asap!");
//    }
//    else
//    {
//        Console.WriteLine("Please enter yes or no.");
//    }
//}
//else
//{
//    Console.WriteLine("MASHALLAH!");
//}


//SWITCH 1 to 7 || 1==Monday   7==Sunday

//Console.WriteLine("Enter number between 1 to 7");
//int num = Int32.Parse(Console.ReadLine());

//switch (num)
//{
//    case 1:
//        Console.WriteLine("Monday");
//        break;
//    case 2:
//        Console.WriteLine("Tuesday");
//        break;
//    case 3:
//        Console.WriteLine("Wednesday");
//        break;
//    case 4:
//        Console.WriteLine("Thursday");
//        break;
//    case 5:
//        Console.WriteLine("Friday");
//        break;
//    case 6:
//        Console.WriteLine("Saturday");
//        break;
//    case 7:
//        Console.WriteLine("Sunday");
//        break;
//    default:
//        Console.WriteLine("Invalid Number");
//        break;
//}


////sting interpolation

//int six = 6;

//string company = "Aptech";

//Console.WriteLine($"This is some number: {six * 2} company name {company}");

////Concat

//Console.WriteLine("This is some number:" + "{six * 2}" +  "company name" +  company);

//Loops
//for loop

//for(int i = 0; i <= 70; i++)
//{
//    Console.WriteLine(i);
//}

//for(int i = 50; i >= 0; i--)
//{
//    Console.WriteLine(i);
//}

////Odd Numbers
//for(int i = 1; i <= 101; i++)
//{
//    if (i % 2 != 0)
//    {
//        Console.WriteLine(i);
//    }
//}

//PRIME NUMBER



//WHILE Loop

//int k = 23;

//while (k < 23)
//{
//    Console.WriteLine(k);
//    k++;
//}


//Do- While

//int j = 10;
//do
//{
//    Console.WriteLine("J");
//    j++;
//} while (j < 23);


//int num; //22

//char ans;

//do
//{
//    Console.WriteLine("Enter any number");
//    num = Convert.ToInt32(Console.ReadLine());

//    if (num % 2 == 0)
//    {
//        Console.WriteLine("Even Number");
//    }
//    else
//    {
//        Console.WriteLine("Odd Number");
//    }

//    Console.WriteLine("Do you want to continue?? Press Y");
//    ans = Convert.ToChar(Console.ReadLine());
//} while (ans == 'Y' || ans == 'y');


// ARRAY FIXED SIZED

//int[] temperatures = new int[5];
//////                          length

//temperatures[0] = 43;
//temperatures[1] = 40;
//temperatures[2] = 13;
//temperatures[3] = 23;
//temperatures[4] = 33;
////temperatures[5] = 33;
//////temperatures[5] = 60;


//Console.WriteLine(temperatures[5]);

//int[] itemPrice = { 440, 60, 120, 770, 1200, 800, 1400 };

//foreach (var item in itemPrice)
//{
//    Console.WriteLine(item);
//}


//string[] countries = { "Pak", "Ind", "Afg", "Iran", "Iraq", "China", "Pak", "America" };

////Array.Sort(countries);
////Array.Reverse(countries);



//foreach (var country in countries)
//{
//    Console.WriteLine(country);
//}

////Console.WriteLine(Array.IndexOf(countries, "China"));
//Console.WriteLine(Array.LastIndexOf(countries, "Pak"));


//Multi Dimensional Arrays

//int[,] multiArr =
//{
//    {23, 55},
//    {27, 25},
//    {25, 35},
//    {24, 45},
//    {21, 65},
//    {20, 75},
//};

//Console.WriteLine(multiArr[3, 0]);


//for(int i = 0; i < multiArr.GetLength(0); i++)
//{
//    for (int j = 0; j < multiArr.GetLength(1); j++)
//    {
//        Console.WriteLine(multiArr[i, j]);
//    }
//}

//C# unintialized variables bool = true, int = 0, str = null default values

//Math.Power

//Console.WriteLine(Math.Pow(3,3));


//Jagged Array
//size of sub array is not fixed


//string[][] skillSet =
//{
//    new string[6] {"Html", "CSS", "JS", "Bootsrap", "SEO", "UIUX"},
//    new string[5] {"Mysql", "PHP", "PJS", "LARAVEL", "FME"},
//    new string[3] {"SQL Server", "C#", ".Net MVC"},
//    new string[2] {"Dart", "Flutter"}
//};

//Console.WriteLine(skillSet[0][3]);


//for(int i = 0; i < skillSet.Length; i++)
//{
//    for (int j = 0; j < skillSet[i].Length; j++)
//    {
//        Console.WriteLine(skillSet[i][j]);
//    }
//}

//foreach(var skills in skillSet)
//{
//    foreach (var skill in skills)
//    {
//        Console.WriteLine(skill);
//    }
//}

//FUNCTIONS IN C#

// return type function() {body}
//NO RETURN NO PARAMETER

//void Greet()
//{
//    Console.WriteLine("Good Morning from KHI!");
//}

////CALLING
//Greet();

////NO RETURN WITH PARAMETER

//void Greet(string name)
//{
//    Console.WriteLine($"Hi, {name}, Good Morning from KHI!");
//}

////CALLING
//Greet("Imran");
//Greet("Faraz");
//Greet("Haris");
//Greet("Usama");

//RETURN WITH NO PARAMETER
//string Greet()
//{
//    return "Good Morning from KHI!";
//}

//CALLING
//Console.WriteLine(Greet());

//int add()
//{
//    return 23 + 23;
//}

//Console.WriteLine(add());

//////RETURN WITH PARAMETER
//string EmpDetails(string name, byte age)
//{
//    return ($"Employee Name: {name}, Employee Age: {age}");
//}

//////CALLING
//Console.WriteLine(EmpDetails("Hassan", 22));

//DATA STRUCTURES

//COLLECTIONS 
//GENERIC COLLECTIONS
//LIST, STACK, QUEUE, DICTIONARY
//LIST: Add

//List<string> SuperCars = new List<string>();
//SuperCars.Add("Supra"); //0
//SuperCars.Add("BMW"); //1
//SuperCars.Add("GTR");
//SuperCars.Add("Mark X");


//List<string> Cars = new List<string>();
//Cars.Add("Accord CL7"); //0
//Cars.Add("Civic"); //1
//Cars.Add("Yaris");
//Cars.Add("City");
//Cars.Add("Mercedes");
//Cars.Add("Audi");
//Cars.Add("Boss");

//Console.WriteLine(Cars[2]);
//Console.WriteLine(Cars.Count);
//Console.WriteLine(Cars.Contains("Audi"));
////Console.WriteLine(Cars.Remove("Boss"));
////Cars.RemoveAt(2);
//Cars.Insert(5, "Cultus");

//Cars.AddRange(SuperCars);
//Cars.RemoveRange(1, 3);

//foreach (string Car in Cars)
//{
//    Console.WriteLine(Car);
//}

// STACK: LIFO (Last In First Out)
//e.g: piles of plate
//Methods: Insert: Push, Delete: Pop
//Stack<string> cities = new Stack<string>();
////INSERTION
//cities.Push("Khi");
//cities.Push("Isb");
//cities.Push("Lhr");
//cities.Push("Hyd");
//cities.Push("Mul");

////DELETE
//cities.Pop(); //mul
//cities.Pop(); //Hyd


//foreach (var city in cities)
//{
//    Console.WriteLine(city);
//}
//QUEUE: FIFO (First In First Out)
//e.g: Passport office line
//methods: Insert: Enqueue, Delete:     Dequeue
//Queue<string> stdNames = new Queue<string>();
////INSERTION
//stdNames.Enqueue("Khi");
//stdNames.Enqueue("Isb");
//stdNames.Enqueue("Lhr");
//stdNames.Enqueue("Hyd");
//stdNames.Enqueue("Mul");

////DELETE
//stdNames.Dequeue(); //Khi
//stdNames.Dequeue(); //Isb


//foreach (var std in stdNames)
//{
//    Console.WriteLine(std);
//}


//DICTIONARY(Key: Val)

//Dictionary<string, string> empDetails = new Dictionary<string, string>();
//empDetails.Add("empName", "Owais");
//empDetails.Add("empDesig", "Software Developer");
//empDetails.Add("empAddress", "North Nazimabad");
//empDetails.Add("empImg", "owais.jpg");
//empDetails.Add("empEmail", "owais@gmail.com");
//empDetails.Add("empPass", "Karachi786@");

//Console.WriteLine(empDetails["empImg"]);
//foreach(var item in empDetails)
//{
//    string[] test = (item.ToString().Split(','));
//    //string key = test[0]; //[
//    //string value = test[1]; //]

//    string key = test[0].Trim('[');
//    string value = test[1].Trim(']');

//    Console.WriteLine(key);
//    Console.WriteLine(value);
//    Console.WriteLine(item);
//}

//foreach(var item in empDetails)
//{
//    Console.WriteLine(item.Key + ": " + item.Value);
//}

//NON GENERIC COLLECTIONS(NO FIXED DATATYPE)
//HASHTABLES
//Hashtable students = new Hashtable();
//students.Add("stdName", "Rayyan");
//students.Add("stdMarks", 90);
//students.Add("stdExamStatus", "Pass");
//students.Add("stdImg", "rayyan.png");
//students.Add("stdValid", true);


//Console.WriteLine(students["stdName"]);
//Console.WriteLine(students.Contains("stdMarks"));
//Console.WriteLine(students.ContainsValue(90));

//foreach(DictionaryEntry student in students)
//{
//    Console.WriteLine(student.Key + ": " + student.Value);
//}

//Console.WriteLine(students.GetHashCode());

////ARRAY LIST

//ArrayList Cars = new ArrayList();
//Cars.Add("Accord");
//Cars.Add("Honda");
//Cars.Add("CL7");
//Cars.Add("Silver");
//Cars.Add("2000cc");
//Cars.Add(true);


//Console.WriteLine(Cars.Count);

//foreach(var Car in Cars)
//{
//    Console.WriteLine(Car);
//}

//STRING METHODS

//string test = """{ "name": "Owais"}""";
//Console.WriteLine(test);

//string test = "We are learning \"C#\"";
//Console.WriteLine(test);
//Console.WriteLine(test.Replace("learning", "Mastering"));

//CODING BEST EXAMPLES

//Indentation (Readable by using spaces and new lines)
//Comments
//Meaningful Identifiers(Var Names) Employee -> Emp || X -> a, b, c
//Errors (Exceptional Handling)
//Less repeatition

//OOP(Object Oriented Programming)
//It is an approach to write code cleaner and better
//readable
//reuseable
//optimize
//proper structure of code is maintained

//INHERITANCE
//1. Single Level Inheritance e.g Vehicle -> Car
//2. Multi Level Inheritance e.g Vehicle -> Car -> ECar
//3. Heirarichial Inheritance e.g Vehicle -> Car, e.g Vehicle -> Bike
//4. Multiple Inheritance
//5. Hybrid Inheritance e.g Vehicle -> Car, Vehicle -> Car -> ECar, Car -> ECar



//Object

// ClassName    ObjName  = new Constructor
//Aeroplane  Boeing707 = new Aeroplane(); //default contructor
//Console.WriteLine(Boeing707.Airline);
//Console.WriteLine(Boeing707.Name);
//Console.WriteLine(Boeing707.Seats);
//Console.WriteLine(Boeing707.Crew);
//Console.WriteLine(Boeing707.Power);

//Boeing707.Name = "Boeing707";
//Console.WriteLine(Boeing707.Name);

//Boeing707.takeOff();

//// ClassName    ObjName  = new Constructor
//Aeroplane f16 = new Aeroplane("PAF"); //default contructor\
//f16.takeOff();
//Console.WriteLine(f16.Airline);
//Console.WriteLine(f16.Name);

//Aeroplane f17 = new Aeroplane("PAF", "F-17 Thunder", 2, 2, "8500hp"); //default contructor\
//f17.takeOff();
//f17.land();
////Class

//public class Aeroplane
//{
//    //Properties
//    public string? Airline;
//    public string? Name;
//    public int Seats;
//    public int Crew;
//    public string? Power;

//    //Default Constructors
//    public Aeroplane()
//    {
//        this.Airline = "Not Specified";
//        this.Name = "unknown";
//        this.Seats = 0;
//        this.Crew = 0;
//        this.Power = null;
//    }

//    public Aeroplane(string Name)
//    {
//        this.Airline = "Not Specified";
//        this.Name = Name;
//        this.Seats = 0;
//        this.Crew = 0;
//        this.Power = null;
//    }

//    //Parameterized Constructor
//    public Aeroplane(string Aline, string name, int seat, int crew, string pow)
//    {
//        this.Airline = Aline;
//        this.Name = name;
//        this.Seats = seat;
//        this.Crew = crew;
//        this.Power = pow;
//    }

//    //Methods

//    public void takeOff()
//    {
//        Console.WriteLine($"{this.Name} is taking off. Best Wishes...!");
//    }
//    public void land()
//    {
//        Console.WriteLine($"{this.Name} is landing on 4th runway...!");
//    }
//}

// Polymorphism
// Method Overloading
// Method Overriding
// 3. Abstraction
//4. Encapsulation

////Object

//Vehicle abc = new Vehicle("ASQ-820", "Silver");
//abc.Run();

//Car mercedez = new Car("TZ-8905", "Black", "Mercedez", "Benz C-Class", 34000000);
//mercedez.Run();
//mercedez.Run(450);


//// Parent Class | Base Class | Super Class

//public class Vehicle
//{
//    //Properties
//    public string regNo;
//    public string color;

//    //constructor
//    public Vehicle(string regNo, string color)
//    {
//        this.regNo = regNo;
//        this.color = color;
//    }

//    //method
//    public void Run()
//    {
//        Console.WriteLine($"{this.regNo} vehicle started running");
//    }
//}

////Child Class | Derived Class | Sub Class

//public class Car : Vehicle
//{
//    //properties
//    public string brand;
//    public string model;
//    public int price;

//    //constructor
//    public Car(string regno, string color, string brand, string model, int price) : base(regno, color)
//    {
//        this.brand = brand;
//        this.model = model;
//        this.price = price;
//    }

//    //method overriding 
//    public void Run()
//    {
//        Console.WriteLine($"{this.brand} {this.model} car started running");
//    }

//    //method overloading
//    public void Run(int speed)
//    {
//        Console.WriteLine($"{this.brand} {this.model} {this.regNo} started running " +
//            $"at the {speed} MPH");
//    }
//}

////Interface Calling Object
//FrontEndDeveloper tayyab = new FrontEndDeveloper();
//tayyab.ComplexDesign("Tayyab");
//tayyab.SimpleDesign();

//FullStackDeveloper Zaryab = new FullStackDeveloper();
//Zaryab.SimpleDesign();
//Zaryab.ComplexAPI();


////Interfaces,{Static, Abstract}

//interface FrontEndDevelopment
//{
//    public void SimpleDesign();
//    public void ComplexDesign(string name);
//}

//interface BackendEndDevelopment
//{
//    public void SimpleCrud();
//    public void ComplexAPI();
//    public void Authentication();
//}

//public class FrontEndDeveloper : FrontEndDevelopment
//{
//    //method implementation

//    public void SimpleDesign()
//    {
//        Console.WriteLine("WE will provide you simple and responsive design using HTML, CSS and JS");
//    }

//    public void ComplexDesign(string name)
//    {
//        Console.WriteLine($"Hi this is {name}, We will provide you animated and complex design using HTML, CSS, JS, React And NextJS");
//    }
//}

////Multiple Inheritance

//public class FullStackDeveloper: FrontEndDevelopment, BackendEndDevelopment
//{
//    public void SimpleDesign()
//    {
//        Console.WriteLine("WE will provide you simple and responsive design using HTML, CSS and JS");
//    }

//    public void ComplexDesign(string name)
//    {
//        Console.WriteLine($"Hi this is {name}, We will provide you animated and complex design using HTML, CSS, JS, React And NextJS");
//    }

//    public void SimpleCrud()
//    {
//        Console.WriteLine("WE will provide you simple crud operations");
//    }
//    public void ComplexAPI()
//    {
//        Console.WriteLine("WE will provide you complex API");
//    }
//    public void Authentication()
//    {
//        Console.WriteLine("WE will provide you simple authenication");
//    }

//}


//ACCESS Modifiers

//1.PUBLIC (anyone can access from any where in the program.)
//2.PRIVATE (Only owner class can access)
//3.PROTECTED (Only owner class and child class can access it)

//DELEGATES
//Normal delegates

//MyMaths.MyMathsDelegate Eval = new MyMaths.MyMathsDelegate(MyMaths.Add);
//Eval(55, 23);


////MultiCast Delegates
//MyMaths.MyMathsDelegate MultiEval;

//MultiEval = MyMaths.Mult;
//MultiEval(5, 9);

//MultiEval = MyMaths.Div;
//MultiEval(15, 5);


//MultiEval = MyMaths.Sub;
//MultiEval(25, 9);


//public class MyMaths
//{
//    public delegate void MyMathsDelegate(double num1, double num2);

//    public static void Add(double a, double b) 
//    { 
//        Console.WriteLine(a + b);
//    }
//    public static void Sub(double a, double b) 
//    { 
//        Console.WriteLine(a - b);
//    }public static void Mult(double a, double b) 
//    { 
//        Console.WriteLine(a * b);
//    }public static void Div(double a, double b) 
//    {
//        if(b != 0)
//        {
//            Console.WriteLine(a / b);
//        }
//        else
//        {
//            Console.WriteLine("Can't divide by zero");
//        }
//    }
//}

//Shopping.GetItem buy;
//buy = Shopping.GetEatables;
//buy("Jam", 550, "Black cuurent jam with great delight");



//public class Shopping
//{
//    public delegate void GetItem(string name, int price, string description);

//    public static void GetEatables(string name, int price, string desc)
//    {
//        Console.WriteLine("You have bought eatable {0} at Rs. {1}.  {2}.", name, price, desc);
//    }

//    public static void GetGadgets(string name, int price, string desc)
//    {
//        Console.WriteLine("You have bought gadgets {0} at Rs. {1}.  {2}.", name, price, desc);
//    }
//}

////Getter & Setter

//Animal cat = new Animal();
//cat.Name = "TOM";
//cat.Age = 17;
//Console.WriteLine(cat.Name);
//Console.WriteLine(cat.Age);

//public class Animal
//{
//    public string? Name { get; set; } //auto complete properties
//    private int age;

//    public int Age
//    {
//        get { return age; }

//        set
//        {
//            if (value < 10)
//            {
//                age = value;
//            }
//            else { }
//        }
//    }
//}


////Records VS Class

//User Zaryab = new User();
//Zaryab.id = 1;
//Zaryab.name = "Zaryab Shah";

//User Hassan = new User();
//Hassan.id = 1;
//Hassan.name = "Zaryab Shah";

////Console.WriteLine(Zaryab);
//Console.WriteLine(Zaryab == Hassan);


//User1 Sharjeel = new User1();
//Sharjeel.id = 1;
//Sharjeel.name = "Sharjeel Ali";

//User1 Mohsin = new User1();
//Mohsin.id = 1;
//Mohsin.name = "Sharjeel Ali";

////Console.WriteLine(Sharjeel);
//Console.WriteLine(Sharjeel == Mohsin);

//public class User
//{
//    public int id { get; set; }
//    public string? name { get; set; }
//}

//public record User1
//{
//    public int id { get; set; }
//    public string? name { get; set; }
//}


//Events
myCar AccordCL7 = new myCar();
AccordCL7.speedUp += new myCar.speedCar(myCar.carMoved);
AccordCL7.drive();

public class myCar
{
    public delegate void speedCar();
    public event speedCar speedUp;

    public int speed = 0;

    public void drive()
    {
        for (int i = 1; i < 100; i++)
        {
            if(i > 50)
            {
                speedUp();
            }
            Console.WriteLine($"The car is moving at {i} mph");
            System.Threading.Thread.Sleep(300);
        }
    }

    public static void carMoved()
    {
        Console.WriteLine("The speed limit has exceeded");
    }
}




























