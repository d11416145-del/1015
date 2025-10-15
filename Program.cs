namespace _1015
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            int FindClosest(int x, int y, int z)
            {

                //1. 輸入
                //先算 x與y 到z的距離
                int dx = x - z;
                int dy = y - z;

                //2. 處理
                if (dx < 0) dx = -dx;
                if (dy < 0) dy = -dy;

                if (dx < dy)
                {
                    return 1;
                }
                else if (dx > dy)
                {
                    return 2;
                }
                else
                {
                    return 0;
                }



            }
        }
    }
}
