using System;

namespace Program
{
    public class Program
    {
        internal static void Main(string[] args)
        {
            /* int[] numbers = [1, 2, 3, 4, 5];
             int[] numbers2 = new int[5] {1, 2, 3, 4, 5};
             numbers[0] = 32;
             Console.WriteLine(numbers[1]);
             Console.WriteLine(numbers.Length);

             foreach(var i in numbers) 
             {
                 Console.WriteLine(i);
             }

             for(int i = 0; i < numbers.Length; i++) 
             {
                 Console.WriteLine(i);
             }


             object[] text = [1, 2, 4, "v", "Anton"];
             dynamic[] text2 = [1, 2, 4, "v", "Anton"];*/

            /*List<string> people = ["nika", "timur"];
            List<string> people2 = new List<string> { "nika", "timur" };

            Console.WriteLine(people.Count);
            foreach (var i in people) 
            {
                Console.WriteLine(i);
                
            }
            people.Add("bogdan");
            people.Add("bogdan");
            *//*people.Clear();*//*
            people.Remove("bogdan");
            people.RemoveAt(2);
            people.Insert(0, "anton");

            foreach( var i in people) 
            {
                Console.WriteLine(i);
            }*/

            // 6 шаг 

            /*int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34];
            int res = 0;

            foreach(var num in numbers) 
            {
                if (num > 0)
                    res++;
            }

            Console.WriteLine($"Число элементов больше нуля: {res} ");*/

            // инверсия массива

            /*int[] numbers3 = [-1, -2, -3, 4, 5, -6, 0, 43, 56];
            int n = numbers3.Length;
            int k = n / 2;
            int temp;

            for (int i = 0; i < k; i++) 
            {
                temp = numbers3[i];
                numbers3[i] = numbers3[n - i - 1];
                numbers3[n - i - 1] = temp;
            }

            foreach(int i in numbers3) 
            {
                Console.WriteLine($"{i} \t");
            }*/


            // сорт массивов

            /*int[] nums = [54, 7, -41, 2, 4, 2, 89, 33, -5, 12];
            int temp;

            for (int i = 0; i < nums.Length - 1; i++) 
            {
                for (int j = i + 1; j < nums.Length; j++) 
                {
                    if (nums[i] > nums[j]) 
                    {
                        temp = nums[i];
                        nums[i] = nums[j];
                        nums[j] = temp;
                    }
                }
            }

            Console.WriteLine("Вывод отсортированных массивов");
            for (int i = 0; i < nums.Length; i++) 
            {
                Console.WriteLine(nums[i]);
            }*/

            // 7 шаг 

            /* List<string> people = new List<string>();
             List<string> people3 = [];

             List<string> students = new List<string>() { "Иван", "Игорь", "Александр" };

             List<string> students2 = [ "Иван", "Игорь", "Александр" ];

             // Установка начальной емкости списка 

             List<string> student = new List<string>(10);

             List<string> student2 = new(10);*/

            // Обращение к элементам списка 

            /*List<string> student = ["Били", "Игорь", "Степан"];
            string firstStudent = student[0];

            Console.WriteLine(firstStudent);
            student[0] = "Богдан";
            Console.WriteLine(student[0]);*/

            // 1 задание

            string[] game = ["sword", "shield", "potion", "sword", "potion", "potion"];

            // 2 задание

            int[] points = [10, 20, 15, 30, 25];
            int res = 0;

            foreach (var i in points)
            {
                res += i;
            }

            Console.WriteLine(res);


            // 3 задание

            int[] nums = [1, 3, 7, 2, 5];
            int max = nums[0];

            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i] > max)
                {
                    max = nums[i];
                }
            }

            Console.WriteLine($"{max}");

            // 4 задание

            int[] nums1 = [1, 2, 3, 4, 5];
            int count1 = 0;
            int count2 = 0;

            for (int i = 0; i < nums1.Length; i++)
            {
                if (nums1[i] % 2 == 0)
                {
                    count1 += 1;
                }
                else
                {
                    count2 += 1;
                }
            }
            Console.WriteLine(count1);
            Console.WriteLine(count2);

            // 5 задание

            int[] nums2 = [120, 95, 110, 105, 100];
            int min = nums2[0];

            for (int i = 1; i < nums2.Length; i++)
            {
                if (nums2[i] < min)
                {
                    min = nums2[i];
                }
            }

            Console.WriteLine($"{min}");

            // 6 задание

            string[] winrate = ["win", "loss", "win", "win", "loss"];
            int count3 = 0;
            int count4 = 0;

            for (int i = 0; i < winrate.Length; i++)
            {
                if (winrate[i] == "win")
                {
                    count3 += 1;
                }
                else if (winrate[i] == "loss")
                {
                    count4 += 1;
                }
            }


            Console.WriteLine(count3);
            Console.WriteLine(count4);

            // 7 задание

            int[] points1 = [15, 20, 25, 30, 10];
            int sr = 0;
            for (int i = 0; i < points1.Length; i++)
            {
                sr += points1[i];
            }

            Console.WriteLine(sr / points1.Length);

            // 8 задание

            string[] potions = ["Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка"];

            for (int i = 0; i < potions.Length; i++)
            {
                if (potions[i] == "Ласточка")
                {
                    potions[i] = "Кошка";
                }
            }

            Console.WriteLine(string.Join(", ", potions));

            // 9 задание

            string[] people = ["Garrus", "Tali", "Mordin", "Grunt", "Jack"];
            string[] roles = ["Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка"];

            for (int i = 0; i < people.Length; i++)
            {
                Console.WriteLine($"{roles[i]}: {people[i]}");
            }

        }
    }
}