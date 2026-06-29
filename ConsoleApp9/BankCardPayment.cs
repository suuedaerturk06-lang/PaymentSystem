using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp9
{
    internal class BankCardPayment : payment
    {
        public override void Odeme(decimal money)
        {
            Console.WriteLine("Banka Kartı ile Ödendi");
        }
    }
}
