using Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public interface IOrdersService
    {
        Task<Order> AddOrder(Order order);
        Task<Order> GetOrderById(int id);
    }
}
