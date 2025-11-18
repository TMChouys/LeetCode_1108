namespace LeetCode_1108
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("輸入網址，系統使其無效化");
            string str = Console.ReadLine();
            Console.WriteLine(DefangIPaddr(str));
        }

        static string DefangIPaddr(string address)
        {
            string result = "";
            //for (int i = 0; i < address.Length; i++)
            foreach (char item in address ) 
            {
                //if (address[i] == '.')
                if (item == '.' )
                {
                    result += "[.]";
                }
                else
                {
                    //result += address[i].ToString();
                    result += item;
                }
            }
            return result;
        }
    }
}
