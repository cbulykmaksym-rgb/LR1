using System;

namespace GroceryStore
{
  class Program
  {



    static void Main(string[] args)
    {
      Console.OutputEncoding = System.Text.Encoding.UTF8;
      Console.InputEncoding = System.Text.Encoding.UTF8;
      Console.ForegroundColor = ConsoleColor.DarkGreen;
      Console.WriteLine("===Вітаємо у ервісі доставки їжі===");
      Console.WriteLine("\n===Наші товари===");
      Console.WriteLine("\nпіца-300 грн/кг");
      Console.WriteLine("суші-450 грн/кг");
      Console.WriteLine("голубці-350 грн/кг");
      Console.WriteLine("кока кола-50 грн/кг");
      Console.WriteLine("пепсі-50 грн/банка");
      Console.WriteLine("спрайт-45 грн/кг");
      Console.ResetColor();

      double price1 = 300, price2 = 450, price3 = 350, price4 = 50, priсe5 = 50, price6 = 45;

      Console.ForegroundColor = ConsoleColor.Red;
      Console.Write("\nвага піцци(кг)");
      int qty1 = Convert.ToInt32(Console.ReadLine());
      Console.Write("Вага суш(кг)");
      int qty2 = Convert.ToInt32(Console.ReadLine());
      Console.Write("Вага голубців(кг)");
      int qty3 = Convert.ToInt32(Console.ReadLine());
      Console.Write("кокакола(кг)");
      int qty4 = Convert.ToInt32(Console.ReadLine());
      Console.Write("пепсі(кг)");
      int qty5 = Convert.ToInt32(Console.ReadLine());
      Console.Write("спрайт(кг)");
      int qty6 = Convert.ToInt32(Console.ReadLine());
      Console.ResetColor();

      double sum1 = price1 * qty1;
      double sum2 = price2 * qty2;
      double sum3 = price3 * qty3;
      double sum4 = price4 * qty4;
      double sum5 = priсe5 * qty5;
      double sum6 = price6 * qty6;
      double total = sum1 + sum2 + sum3 + sum4 + sum5 + sum6;

      Random rnd = new Random();
      double discount = Math.Round(rnd.NextDouble() * 10, 2);
      double discountAmount = total * discount / 100;
      double finalTotal = total - discountAmount;

      Console.ForegroundColor = ConsoleColor.Yellow;
      Console.WriteLine("\n=== Рахунок покупця ===");
      Console.ResetColor();

      Console.WriteLine($"піца: {qty1} шт × {price1} грн = {sum1} грн");
      Console.WriteLine($"суші: {qty2} шт × {price2} грн = {sum2} грн");
      Console.WriteLine($"голубці: {qty3} шт × {price3} грн = {sum3} грн");
      Console.WriteLine($"кока кола: {qty4} шт × {price4} грн = {sum4} грн");
      Console.WriteLine($"пепсі: {qty5} шт × {priсe5} грн = {sum5} грн");
      Console.WriteLine($"спрайт: {qty6} шт × {price6} грн = {sum6} грн");

      Console.ForegroundColor = ConsoleColor.Green;
      Console.WriteLine($"\nЗагальна сума: {Math.Round(total, 2)} грн");
      Console.WriteLine($"Знижка: {discount}% (-{Math.Round(discountAmount, 2)} грн)");
      Console.WriteLine($"До оплати: {Math.Round(finalTotal, 2)} грн");
      Console.ResetColor();

      Console.ForegroundColor = ConsoleColor.Cyan;
      Console.WriteLine("\nДякуємо за покупку!");
      Console.ResetColor();

    }
  }
}