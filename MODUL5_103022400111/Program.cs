using System;
using System.Collections.Generic;

public class PemrosesData
{
    public T DapatkanNilaiTerbesar<T>(T nilai1, T nilai2, T nilai3)
    {
        dynamic t1 = (dynamic)nilai1;
        dynamic t2 = (dynamic)nilai2;
        dynamic t3 = (dynamic)nilai3;
        dynamic temp = (dynamic)t1;

        if (temp < t2)
        {
            temp = t2;
        }
        if (temp < t3)
       
            {
                temp = t3;
            }
            return temp;
        
    }

}
 class mainprogram
{
    static void Main (string[] args)
    {
        PemrosesData data = new PemrosesData();
        float max  = data.DapatkanNilaiTerbesar<float>(10, 30, 22);
        Console.WriteLine("NILAI MAX = " + max);
    }
}