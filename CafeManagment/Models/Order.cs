using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace CafeManagment.Models
{
	public class Order
	{
        public int Id { get; set; }

        public int TableId { get; set; }

        public string CustomerId { get; set; }
        public int MenuItemId { get; set; }

        public int Quantity { get; set; }

        public float Total { get; set; }

        public virtual Table Table { get; set; }

        public virtual MenuItem MenuItem { get; set; }

    }
}