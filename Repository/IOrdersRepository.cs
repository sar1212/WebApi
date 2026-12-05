using Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public interface IOrdersRepository
    {
        Task<Order> AddOrder(Order order);
        Task<Order> GetOrderById(int id);
    }
}
