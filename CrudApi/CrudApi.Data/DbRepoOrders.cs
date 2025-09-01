namespace CrudApi.Data
{
    using CrudApi.Models;
    #region Using Directives

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    #endregion //Using Directives

    public partial class DbRepo
    {
        #region Methods

        public Order GetOrderByOrderNumber(string orderNumber)
        {
            orderNumber = GetSearchFilterLowered(orderNumber);
            Order result = (from o in Set<Order>()
                            where o.OrderNumber.ToLower() == orderNumber
                            select o).FirstOrDefault();
            return result;
        }

        #endregion //Methods
    }
}
