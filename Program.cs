// See https://aka.ms/new-console-template for more information


Console.WriteLine("Quiz Application");

int score = 0;

Console.WriteLine("Question 1: What is the capital of Poland?");
Console.WriteLine("a) Berlin");
Console.WriteLine("b) Bangkok");
Console.WriteLine("c) Warsaw");
Console.WriteLine("d) Rome");

 string answer = Console.ReadLine();

if (answer == "c")
{
    score = score + 1;
}

Console.WriteLine("Question 2: What is 10 * 10?");
Console.WriteLine("a) 20");
Console.WriteLine("b) 100");
Console.WriteLine("c) 110");
Console.WriteLine("d) 1010");

answer = Console.ReadLine();

if (answer == "b")
{
    score = score + 1;
}

Console.WriteLine("Question 3: What is the oldest country in the world?");
Console.WriteLine("a) Iran");
Console.WriteLine("b) Brasil");
Console.WriteLine("c) Scotland");
Console.WriteLine("d) Norway");

answer = Console.ReadLine();

if (answer == "a")
{
    score = score + 1;
}


Console.WriteLine("Question 4: What is the color of the sea?");
Console.WriteLine("a) Green");
Console.WriteLine("b) Blue");
Console.WriteLine("c) Red");
Console.WriteLine("d) Black and Yellow");

answer = Console.ReadLine();

if (answer == "b")
{
    score = score + 1;
}

Console.WriteLine("Question 5: How many colors are in a rainbow?");
Console.WriteLine("a) 5");
Console.WriteLine("b) 6");
Console.WriteLine("c) 7");
Console.WriteLine("d) 8");

answer = Console.ReadLine();

if (answer == "c")
{
    score = score +1;
}
Console.WriteLine("Your score is: " + score);