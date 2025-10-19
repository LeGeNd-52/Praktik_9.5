using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik_9._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pet Пёс_5 = new Pet("Пёс_5", 100);
            Пёс_5.Play();
            Пёс_5.Play();
            Пёс_5.Play();
            Пёс_5.Play();
            Пёс_5.Rest();
            Пёс_5.Rest();
            Пёс_5.Play();
        }
    }
}
