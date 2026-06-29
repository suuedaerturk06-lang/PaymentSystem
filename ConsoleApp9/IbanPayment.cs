using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp9
{
    internal class IbanPayment : payment
    {
        public override void Odeme (decimal money)
        {
            Console.WriteLine("Iban ile ödeme yapabilirsiniz.");
        }
    }
}
