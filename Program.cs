// You are climbing a staircase. It takes n steps to reach the top. Each time you can
// either climb 1 or 2 steps. In how many distinct ways can you climb to the top?

int number = 4;

Console.WriteLine(WaysToClimbStairs(number));

static int WaysToClimbStairs (int num)
{
    if ((num == 0) || (num == 1))
    {
        return 1;
    }

    return WaysToClimbStairs(num - 1) + WaysToClimbStairs(num - 2);

}
