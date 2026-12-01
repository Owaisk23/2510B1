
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

int j = 10;
do
{
    Console.WriteLine("J");
    j++;
} while (j < 23);


//int num;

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
////                          length

//temperatures[0] = 43;
//temperatures[1] = 40;
//temperatures[2] = 13;
//temperatures[3] = 23;
//temperatures[4] = 33;
////temperatures[5] = 60;


//Console.WriteLine(temperatures[4]);

//int[] itemPrice = { 440, 60, 120, 770, 1200, 800 };

//foreach (var item in itemPrice)
//{
//    Console.WriteLine(item);
//}


//string[] countries = { "Pak", "Ind", "Afg", "Iran", "Iraq", "China", "Pak", "America" };

//Array.Sort(countries);
//Array.Reverse(countries);



//foreach (var country in countries){ 
//    Console.WriteLine(country);
//}

//Console.WriteLine(Array.IndexOf(countries, "China"));
//Console.WriteLine(Array.LastIndexOf(countries, "Pak"));


//Multi Dimensional Arrays

//int[,] multiArr =
//{
//    {23, 55},
//   //00   01
//    {27, 25},
//  //10   11
//    {25, 35},
// //  20   21
//    {24, 45},
//    {21, 65},
//    {20, 75},
//};

//Console.WriteLine(multiArr[1, 1]);


//for(int i = 0; i < multiArr.GetLength(0); i++)
//{
//    for(int j = 0; j < multiArr.GetLength(1); j++)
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

//Console.WriteLine(skillSet[3][1]);


//for(int i = 0; i < skillSet.Length; i++)
//{
//    for(int j = 0; j < skillSet[i].Length; j++)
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











