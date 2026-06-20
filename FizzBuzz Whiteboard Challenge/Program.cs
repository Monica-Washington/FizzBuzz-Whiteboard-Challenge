namespace FizzBuzz_Whiteboard_Challenge;

class Program
{
    public static string FizzBuzz(int number)
    {
        var answer = "";
        if (number % 3 == 0)
        {
            answer = "fizz";
        }

        if (number % 5 == 0)
        {
            answer += "buzz";
        }
        return answer;
    }

    static void Main(string[] args)
    {
        Console.Write("Please enter a number divisible by 3 or by 5:");
        var input = Console.ReadLine();

        int number = int.Parse(input);

        string result = FizzBuzz(number);

        Console.WriteLine($"Your answer is: {result}"); 
    }
}


        