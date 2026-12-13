using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Разработка_мини_игр_на_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool game = true;
            while (game)
            {
            Console.Clear();
            Console.WriteLine("\tДобро пожаловать в Разработка мини игр на C#!\n1.Викторина.\n2.Виселица.\n\n0.ВЫХОД.");
            var key = Console.ReadLine();
                switch (key)
                {
                    case "1":
                        Victorina.start();
                        break;
                    case "2":
                        Viseletca.start();
                        break;
                    case "0":
                        game = false;
                        break;

                }
            }

        }
    }
}
