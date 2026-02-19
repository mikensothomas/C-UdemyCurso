namespace OrderManagement.Entities {
    enum OrderStatus : int {
        Pinding_payment = 0,
        Processing = 1,
        Shipped = 2,
        Delivered = 3
    }
}