namespace RestaurantManagement.Core.Enums;

public enum TableStatus { Available = 1, Occupied = 2, Reserved = 3, OutOfService = 4 }

public enum ReservationStatus { Pending = 1, Confirmed = 2, Seated = 3, Completed = 4, Cancelled = 5, NoShow = 6 }

public enum OrderType { DineIn = 1, Takeaway = 2, Delivery = 3 }

public enum OrderStatus { Pending = 1, Preparing = 2, Ready = 3, Served = 4, Paid = 5, Cancelled = 6 }

public enum PaymentMethod { Cash = 1, Card = 2, Wallet = 3 }
