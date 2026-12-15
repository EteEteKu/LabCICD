

//1221
class Lab1
{
    static public void QuickSort(int[] array, int start, int end)
    {
        int i = start;
        int j = end;
        if (start>=end) { return; }
        int pivot = array[(start + end) / 2];
        while (array[i] < pivot && i<j) { i++; }
        while (array[j] > pivot && j>i) { j--; }

        if (i <= j)
        {
            int temp = array[i];
            array[i] = array[j];
            array[j] = temp;
            i++;j--;
        }
        QuickSort(array, start, j);
        QuickSort(array, i, end);

    }
    static public bool CheckPalid(string str)
    {
        int len = str.Length;
        int i = 0;
        int j = str.Length - 1;
        int count_eq = 0;
        while (i < j)
        {
            if (str[i] == str[j]) { count_eq += 2; }
            i++; j--;
        }
        if ((len % 2 != 0 && count_eq == len - 1) || (len % 2 == 0 && count_eq == len))
        {
            return true;
        }
        return false;

    }
    //1*2*3*4*5
    static public int Factorial(int num)
    {
        if (num < 0) { return -1; }
        if (num == 0) { return 1; }
        int answer = 1;
        for (int i = 2; i <= num; i++)
        {
            answer *= i;
        }
        return answer;
    }

    static public int Fib(int n)
    {
        if (n < 0) return -1;
        if (n < 2) return n;
        return Fib(n - 1) + Fib(n - 2);
    }
    //test1 test2 test3
    static public int SearchSubstring(string str, string search_string)
    {
        int len_window = search_string.Length;
        int len_str = str.Length;

        if (len_window > len_str)
        {
            return -1;
        }

        for (int i = 0; i <= len_str - len_window; i++)   
        {
            bool match = true;
            for (int j = 0; j < len_window; j++)           
            {
                if (str[i + j] != search_string[j])
                {
                    match = false;
                    break;
                }
            }
            if (match)
            {
                return i;
            }
        }
        return -1;
    }
    static public bool CheckPrime(int num)
    {
        for (int i = 2; i * i <= num;i++)
        {
            if (num % i == 0 && i!=num) { return false; }
        }
        return true;
    }

    static public int inversNum(Int32 num)
    {
        int answer = 0;
        while (num != 0)
        {
            int digit = num % 10;

            if (answer > int.MaxValue / 10 ||
                (answer == int.MaxValue / 10 && digit > 7))
            {
                return 0;
            }
            if (answer < int.MinValue / 10 ||
                (answer == int.MinValue / 10 && digit < -8))
            {
                return 0;
            }

            answer = answer * 10 + digit;
            num /= 10;
        }
        return answer;
    }

    public static string ToRoman(int number)
    {
        if (number <= 0 || number >= 4000)
            return "Error";

        int[] values = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
        string[] sym = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };

        string result = "";

        for (int i = 0; i < values.Length; i++)
        {
            while (number >= values[i])
            {
                result += sym[i];
                number -= values[i];
            }
        }

        return result;
    }
}

class Program
{
}