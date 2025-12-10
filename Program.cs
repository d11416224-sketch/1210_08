namespace _1210_08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //不規則陣列
            /*
            string[][] classes = new string[3][];//有三個班，但不知道各班有幾人(每個班級人數皆不同)
            classes[0] = new string[2];//第一班有兩人 
            classes[1] = new string[3];//第二班有三人
            classes[2] = new string[2];//第三班有兩人

            classes[0][0] = "陳會安";
            classes[0][1] = "江小魚";
            classes[1][0] = "張無忌";
            classes[1][1] = "楊過";
            classes[1][2] = "小龍女";
            classes[2][0] = "陳允傑";
            classes[2][1] = "陳允東";
            */

            /*
            //1.建立元素陣列時指定初值
            string[][] classes = new string[3][]
            class[0] = new string[] { "陳會安", "江小魚" };
            class[1] = new string[] { "張無忌", "楊過", "小龍女" };
            class[2] = new string[] { "陳允傑", "陳允東" } ;
            */

            //2.宣告二維不規則陣列時指定初值
            string[][] classes = new string[][]
            {
                new string[] { "陳會安", "江小魚" },
                new string[] { "張無忌", "楊過", "小龍女" },
                new string[] { "陳允傑", "陳允東" }
            };
            Console.WriteLine(classes[0][0]);
            Console.WriteLine(classes[1][0]);
            Console.WriteLine(classes[0][1]);
        }
    }
}
