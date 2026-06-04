namespace DevHobby.RecruitmentQA;

public static class TypesDemo
{
    public struct PointStruct
    {
        public int X { get; set; }
        public int Y { get; set; }
        public override string ToString() => $"({X}, {Y})";
    }

    public class PointClass
    {
        public int X { get; set; }
        public int Y { get; set; }
        public override string ToString() => $"({X}, {Y})";
    }

    public static void Demo()
    {
        var s1 = new PointStruct { X = 1, Y = 2 };
        var s2 = s1;
        s2.X = 99;
        Console.WriteLine(s1);

        var r1 = new PointClass { X = 1, Y = 2 };
        var r2 = r1;
        r2.X = 99;
        Console.WriteLine(r1);
    }
}
