using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CafeManagment.Models
{
	public class Table
	{
        public int Id { get; set; }

        public int Number { get; set; }

        [DisplayName("Reserved")]
        public bool IsOccupied { get; set; }

        
        public string CreatedByUserId { get; set; }

        public bool IsDeleted { get; set; }

        public virtual ICollection<Order> Orders { get; set; }

    }
}