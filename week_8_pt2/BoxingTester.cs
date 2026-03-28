using System.Xml.Schema;

namespace week_8_pt2;

public static class BoxingTester
{
    public static void Test()
    {
        int a = 10;  //creating integer value a
        object boxedA = a;    //making value 'a' an object 'boxedA' (boxing)
        int unboxedA = (int) boxedA;   //turning object 'boxedA' back into integer value 'unboxedA' (unboxing)
        Console.WriteLine(a);
        Console.WriteLine(boxedA);
        Console.WriteLine(unboxedA);
    }
    

}