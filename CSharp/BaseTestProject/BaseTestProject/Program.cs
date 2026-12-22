using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseTestProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            // Від першого включно, до останнього, виключаючи останнє
            int secretNumber = random.Next(1, 101);
            // Число яке буде вводити гравець
            int playerNumber = 0;
            // Кількість спроб вгадати
            int attempts = 0;

            // Повідомлення про очаток і умови гри
            Console.WriteLine("Вгадай число від 1 до 100: ");
            // Основний ігровий цикл. Працює допоки числа не рівні
            while (playerNumber != secretNumber)
            {
                // Зчитуємо рядок і пропуємо перетворити на число
                playerNumber = Convert.ToInt32(Console.ReadLine());

                if (playerNumber > secretNumber)
                {
                    Console.WriteLine("Загадане число меньше.");
                }
                else if (playerNumber < secretNumber)
                {
                    Console.WriteLine("Загадане число більше.");
                }
            }
        }
    }
}
