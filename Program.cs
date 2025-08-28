using System.Diagnostics;

namespace Switch_Case_Kullanarak_Hesap_Makinesi_Yapma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Kullanıcıdan 2 sayı alarak. Bir dört işlem yapabilen hesap makinesi yapalım.

            Console.Write("1.Sayıyı Giriniz ! ");
            int sayi1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("2.Sayıyı Giriniz ! ");
            int sayi2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("+,-,*,/ Bir Sembol Giriniz ! ");
            string sembol = Console.ReadLine();

            switch (sembol)
            {
                case "+":
                    Console.Write($"Toplama Sonucunuz :  {sayi1 + sayi2}");
                    break;

                case "-":
                    Console.Write($"Çıkartma Sonucunuz : {sayi1 - sayi2}");
                    break;

                case "*":
                    Console.Write($"Çarpma Soncunuz {sayi1 * sayi2}");
                    break;

                case "/":
                    Console.Write($"Bölme Soncunuz {sayi1 / sayi2}");
                    break;

                default:
                    Console.Write("Geçersiz İşlem Sembolü Girdiniz !");
                    break;

                    Console.ReadLine();
            }

            
        }
                 
                
        


        
    }
}
