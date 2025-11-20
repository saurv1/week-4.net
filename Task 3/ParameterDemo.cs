class ParameterDemo
{
    // 1. Increase method using ref (modifies original value)
    public void Increase(ref int number)
    {
        number = number + 10;
    }

    // 2. GetFullName method using out (must assign a value inside method)
    public void GetFullName(out string fullname)
    {
        fullname = "Saurav Thapa";   // write your full name here
    }

    // 3. SumAll using params (accepts any number of integers)
    public int SumAll(params int[] numbers)
    {
        int sum = 0;

        foreach (int num in numbers)
        {
            sum += num;
        }

        return sum;
    }
}