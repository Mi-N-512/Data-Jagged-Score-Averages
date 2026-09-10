namespace Student_JaggedArr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] students = { {79,85,99 },{ 88,100,70},{50,65,65 } };

            int[][] studentScore = new int[3][];
            studentScore[0] = new int[] { 79, 89 };
            studentScore[1] = new int[] { 88, 100, 70 };
            studentScore[2] = new int[] { 50, 60, 65 };

            for (int i = 0; i < studentScore.Length; i++)
            {
                int sum = 0;
                Console.WriteLine($"Student {i + 1} Scores: \n");
                    for (int j = 0; j < studentScore[i].Length; j++)
                {
                    Console.WriteLine($"Student scores for test {j+1} \t: {studentScore[i][j]} % ");
                    sum += studentScore[i][j];
                }
                double average = (double)sum / studentScore[i].Length;
                Console.WriteLine($"Student Average\t\t\t: {average} % \n");
            }

        }
    }
}
