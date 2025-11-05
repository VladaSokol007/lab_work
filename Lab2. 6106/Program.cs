using System;


namespace Lab2._6106
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const double PI = Math.PI;
            const double E = Math.E;
            double answer;
            int input;
            int num1;
            int num2;
            double input_answer;
            int attempts;
            bool while_input1 = true;
            bool while_input2 = true;
            bool while_input3 = true;
            while (while_input1)
            {
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Выход");
                while (!int.TryParse(Console.ReadLine(), out input))
                {
                    Console.WriteLine("Введите ответ");
                }

                switch(input)
                {
                      case 1:
                        Console.WriteLine("Введите число a");
                        while ((!int.TryParse(Console.ReadLine(), out num1)) || (num1 < 1 && num1 > -1))
                        {
                             Console.WriteLine("Введите корректное число а");

                        }
                        Console.WriteLine("Введите число b");
                        while ((!int.TryParse(Console.ReadLine(), out num2)) || (num2 < 0))
                        {
                            Console.WriteLine("Введите корректное число b");
                        }
                        answer = Math.Pow(Math.Log(num2), 2) / Math.Cos(num1) - 1;
                        Console.WriteLine("Попробуйте отгадать ответ ");
                        int r = 3;
                        for (int i = 0; i < 3; i++)
                        {
                            
                            r--;
                            string input_answer1 = Console.ReadLine();
                            while (!(double.TryParse(input_answer1, out input_answer)))
                            {
                                Console.WriteLine("некорректный ввод");
                                input_answer1 = Console.ReadLine();
                            }
                            input_answer = Math.Round(input_answer, 2);
                            if (input_answer == answer)
                            {
                                Console.WriteLine("Вы отгадали!!!");
                                i = 7;
                            }
                            else
                            {
                               
                                Console.WriteLine($"Вы не отгадади, попробуйте еще раз. Осталось {r} попыток!");
                                if ( r == 0)
                                {
                                    Console.WriteLine($"Попытки кончились! Правильный ответ {Math.Round(answer, 2)}");
                                }

                            }

                        }
                        
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case 2:
                        Console.WriteLine("ФИО: Соколова Влада Александровна");
                        Console.WriteLine("Группа: 6106-090301D");
                        break;
                    case 3:
                        Console.Write("Вы уверены, что хотите выйти? (д/н): ");
                        while (while_input3)
                        {
                            string answer1 = Console.ReadLine();
                            if (answer1 == "д")
                            {
                                Console.WriteLine("Вы вышли из порграммы! До свидания!");
                                while_input1 = false;
                                while_input3 = false;
                                Console.ReadLine();
                                Console.Clear();
                            }
                            else if (answer1 == "н")
                            {
                                Console.ReadLine();
                                Console.Clear();
                                while_input3 = false;
                            }
                            else
                            {
                                Console.WriteLine("Произошла ошибка! Введите н или д");
                            }
 
                        }
                        while_input3 = true;
                        break;


                }




            }



        }
    }
}
