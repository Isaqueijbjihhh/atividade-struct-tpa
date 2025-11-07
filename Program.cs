using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade__tpa
{
    internal class Program
    {
        public struct data
        {
            public int dia,mes,ano;
        }
        static void Main(string[] args)
        {
            data data;
            Console.WriteLine("digite uma data:");
            Console.Write("digite o dia:");
            data.dia=int.Parse(Console.ReadLine());
            Console.Write("digite o mes:");
            data.mes = int.Parse(Console.ReadLine());
            Console.Write("digite o ano:");
            data.ano = int.Parse(Console.ReadLine());
             
  
            if (data.dia < 1 || data.mes > 12 || data.mes < 1 || data.ano < 0)
            {
                Console.Write("data invalida,por favor insira outra data");
            }

           else  if (data.mes == 2)
            {
                if (data.ano % 4 == 0 && data.ano % 100 != 0 || data.ano % 400 == 0)
                {
                    if (data.dia > 29)
                    {
                        Console.Write("data invalida,por favor insira outra data");
                    }
                    else
                    {
                        Console.WriteLine($"A data {data.dia}/{data.mes}/{data.ano} é válida.");

                    }
                }

                else
                {
                    if (data.dia > 28)
                    {
                        Console.Write("data invalida,por favor insira outra data");
                    }
                    else
                    {
                        Console.WriteLine($"A data {data.dia}/{data.mes}/{data.ano} é válida.");
                    }
                }
            }

            else if (data.mes == 4 || data.mes == 6 || data.mes == 9 || data.mes == 11)
            {
                if (data.dia > 30)
                {
                    Console.Write("data invalida,por favor insira outra data");
                }
                else
                {
                    Console.WriteLine($"A data {data.dia}/{data.mes}/{data.ano} é válida.");
                }
            }
      

            else
            {
                if (data.dia > 31)
                {
                    Console.Write("data invalida,por favor insira outra data");
                }
                else
                {
                    Console.WriteLine($"A data {data.dia}/{data.mes}/{data.ano} é válida.");
                }
              
            }
            Console.ReadKey();

        }
    }
}
