namespace NextTech_WaterContainerComparer
{
    internal class Program
    {
        enum waterContainer
        {
            con0 = 80,
            con1 = 51,
            con2 = 62,
            con3 = 43,
            con4 = 34,
            con5 = 25
        }
        static void Main(string[] args)
        {
            Pool1 pool0 = new Pool1(Convert.ToInt32(waterContainer.con0));
            Pool1 pool1 = new Pool1(Convert.ToInt32(waterContainer.con1));
            Pool1 pool2 = new Pool1(Convert.ToInt32(waterContainer.con2));
            Pool1 pool3 = new Pool1(Convert.ToInt32(waterContainer.con3));
            Pool1 pool4 = new Pool1(Convert.ToInt32(waterContainer.con4));
            Pool1 pool5 = new Pool1(Convert.ToInt32(waterContainer.con5));
            IComparable[] pools = { pool0.water, pool1.water, pool2.water, pool3.water, pool4.water, pool5.water };
            pools = pools.OrderBy(p => p).ToArray();
            List<int> poolDifferences = new List<int>();

            for (int i = 0; i < pools.Length; i++)
            {
                poolDifferences.Add(Convert.ToInt32(pools[i]));
            }
            int count = poolDifferences.Count;
            for (int i = 0; i < poolDifferences.Count - 1; i++)
            {
                Console.WriteLine("Pool Index: {0} \n Next: {1}\n", i, i + 1);
                Console.WriteLine("Difference between pools: {0}\n", poolDifferences[i], Convert.ToInt32(poolDifferences[i] - Convert.ToInt32(poolDifferences[i + 1])));

            }

        }
        internal class Pool1(int water)
        {
            public int water { get; set; } = water;

        }

    }
}

