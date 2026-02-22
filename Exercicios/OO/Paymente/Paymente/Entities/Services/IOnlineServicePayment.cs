namespace Paymente.Entities.Services {
    interface IOnlineServicePayment {
        public double PaymentFee(double amount);
        public double Interest(double amount, int months);
    }
}