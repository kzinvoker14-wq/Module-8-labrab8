using System;

namespace LemonadeOrderSystem
{
    public interface IBeverage
    {
        double GetCost();
        string GetDescription();
    }

    public class Lemonade : IBeverage
    {
        public double GetCost() => 400;
        public string GetDescription() => "Лимонад";
    }

    public abstract class BeverageDecorator : IBeverage
    {
        protected IBeverage _beverage;
        public BeverageDecorator(IBeverage beverage) { _beverage = beverage; }
        public virtual double GetCost() => _beverage.GetCost();
        public virtual string GetDescription() => _beverage.GetDescription();
    }

    public class MintDecorator : BeverageDecorator
    {
        public MintDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 80;
        public override string GetDescription() => base.GetDescription() + ", Мята";
    }

    public class IceDecorator : BeverageDecorator
    {
        public IceDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 50;
        public override string GetDescription() => base.GetDescription() + ", Лёд";
    }

    public class SyrupDecorator : BeverageDecorator
    {
        public SyrupDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 120;
        public override string GetDescription() => base.GetDescription() + ", Сироп";
    }

    public interface IPaymentProcessor
    {
        void ProcessPayment(double amount);
        void RefundPayment(double amount);
    }

    public class KaspiPaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(double amount) => Console.WriteLine($"Kaspi: Оплачено {amount} тг.");
        public void RefundPayment(double amount) => Console.WriteLine($"Kaspi: Возврат {amount} тг.");
    }

    public class HalykPaymentSystem
    {
        public void Send(double amount) => Console.WriteLine($"Halyk: Оплата {amount} тг.");
        public void Refund(double amount) => Console.WriteLine($"Halyk: Возврат {amount} тг.");
    }

    public class HalykAdapter : IPaymentProcessor
    {
        private readonly HalykPaymentSystem _halyk = new HalykPaymentSystem();
        public void ProcessPayment(double amount) => _halyk.Send(amount);
        public void RefundPayment(double amount) => _halyk.Refund(amount);
    }

    public class CashSystem
    {
        public void Pay(double amount) => Console.WriteLine($"Наличные: передано {amount} тг кассиру.");
        public void Return(double amount) => Console.WriteLine($"Наличные: возвращено {amount} тг.");
    }

    public class CashAdapter : IPaymentProcessor
    {
        private readonly CashSystem _cash = new CashSystem();
        public void ProcessPayment(double amount) => _cash.Pay(amount);
        public void RefundPayment(double amount) => _cash.Return(amount);
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            IBeverage beverage = new Lemonade();
            beverage = new MintDecorator(beverage);
            beverage = new IceDecorator(beverage);
            beverage = new SyrupDecorator(beverage);

            Console.WriteLine($"Вы заказали: {beverage.GetDescription()}");
            Console.WriteLine($"Стоимость: {beverage.GetCost()} тг\n");

            Console.WriteLine("Выберите способ оплаты:");
            Console.WriteLine("1 - Kaspi");
            Console.WriteLine("2 - Halyk");
            Console.WriteLine("3 - Наличные");
            Console.Write("Ваш выбор: ");
            string? choice = Console.ReadLine();

            IPaymentProcessor processor = choice switch
            {
                "1" => new KaspiPaymentProcessor(),
                "2" => new HalykAdapter(),
                "3" => new CashAdapter(),
                _ => new KaspiPaymentProcessor()
            };

            processor.ProcessPayment(beverage.GetCost());
            processor.RefundPayment(100);

            Console.WriteLine("\nСпасибо за заказ! ");
        }
    }
}

