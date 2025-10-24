using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CafeManagment.Models
{
	public class DailyReport
	{
        public int Id { get; set; }
            
        public DateTime Date { get; set; }
        public decimal Total { get; set; }
    }
}