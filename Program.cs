using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a number (0 - 999): ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (number < 0 || number > 999)
        {
            Console.WriteLine("out of ability");
            return;
        }

        Console.WriteLine(NumberToWords(number));
    }

    static string NumberToWords(int number)
    {
        if (number == 0) return "zero";

        string words = "";

        // Xử lý hàng trăm
        if (number / 100 > 0)
        {
            words += Ones(number / 100) + " hundred";
            number %= 100;
            if (number > 0)
            {
                words += " and ";
            }
        }

        // Xử lý dưới 100
        if (number > 0)
        {
            if (number < 10)
            {
                words += Ones(number);
            }
            else if (number < 20)
            {
                words += Teens(number);
            }
            else
            {
                words += Tens(number / 10);
                if (number % 10 > 0)
                {
                    words += " " + Ones(number % 10);
                }
            }
        }

        return words;
    }

    // Đọc số 0-9
    static string Ones(int num)
    {
        switch (num)
        {
            case 0: return "zero";
            case 1: return "one";
            case 2: return "two";
            case 3: return "three";
            case 4: return "four";
            case 5: return "five";
            case 6: return "six";
            case 7: return "seven";
            case 8: return "eight";
            case 9: return "nine";
            default: return "";
        }
    }

    // Đọc số 10-19
    static string Teens(int num)
    {
        switch (num)
        {
            case 10: return "ten";
            case 11: return "eleven";
            case 12: return "twelve";
            case 13: return "thirteen";
            case 14: return "fourteen";
            case 15: return "fifteen";
            case 16: return "sixteen";
            case 17: return "seventeen";
            case 18: return "eighteen";
            case 19: return "nineteen";
            default: return "";
        }
    }

    // Đọc số hàng chục
    static string Tens(int num)
    {
        switch (num)
        {
            case 2: return "twenty";
            case 3: return "thirty";
            case 4: return "forty";
            case 5: return "fifty";
            case 6: return "sixty";
            case 7: return "seventy";
            case 8: return "eighty";
            case 9: return "ninety";
            default: return "";
        }
    }
}
