using ContaBancaria.Entities.Exceptions;

namespace ContaBancaria.Entities {
    public class Conta {
        public int Number { get; set; }
        public string? Holder { get; set; }
        public double Balance { get; set; }
        public double WithdrawLimit { get; set; }

        public Conta() { }

        public Conta(int number, string holder, double balance, double withdrawLimit) {
            Number = number;
            Holder = holder;
            Balance = balance;
            WithdrawLimit = withdrawLimit;
        }

        public void Deposit(double amount) {
            Balance += amount;
        }

        public void WithDraw(double amout) {
            if (amout > WithdrawLimit) {
                throw new DomainExceptions("Withdraw error: The amount exceeds withdraw limit");
            } else if (amout > Balance) {
                throw new DomainExceptions("Withdraw error: Not enough balance");
            }
            Balance -= amout;
        }
    }
}
