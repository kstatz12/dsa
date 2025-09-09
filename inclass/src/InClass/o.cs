using Linq;

public class O
{
    //linear
    public bool ElementExists(IEnumerable<int> input, int target)
    {
        foreach (int x in input)
        {
            if (x == target)
            {
                return true;
            }
        }
        return false;
    }

    public bool IsEmpty(IEnumerable<int> input, int target)
    {
        return input?.First() == null;
    }

    public bool Duplicate(IList<int> input)
    {
        for(int i = 0; i < input.Count; i++)
        {
            for(int j = i; j < input.Count; i++)
            {
                if(input[i] == input[j])
                {
                    return true;
                }
            }
        }
        return false;
    }

    public int Fibonacci(int n)
    {
        if(n == 0 || n == 1)
        {
            return n;
        }
        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }
}
