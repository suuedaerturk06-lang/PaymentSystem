//abstract class payment
//{
//    public abstract void Odeme(decimal money);
//}

using ConsoleApp9;

Console.WriteLine("Hangi Ödeme Yöntemini İstiyorsunuz? 1-Kredi Kartı 2-Banka Kartı 3-Iban");
int odeme = int.Parse(Console.ReadLine());

if (odeme == 1)
{
    CreditCardPayment creditCardPayment = new CreditCardPayment();
    creditCardPayment.Odeme(odenecek);
}

if (odeme == 2)
{
    BankCardPayment bankCardPayment = new BankCardPayment();
    bankCardPayment.Odeme(odenecek);
}

