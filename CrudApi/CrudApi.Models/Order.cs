namespace CrudApi.Models
{
    using Ical.Net.DataTypes;
    using NKit.Data.DB.LINQ.Models;
    #region Using Directives

    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    #endregion //Using Directives

    public class Order : NKitBaseModel
    {
        [Key]
        [Required]
        public Guid OrderId { get; set; }

        [Required]
        [StringLength(200)]
        public string OrderNumber { get; set; }

        [Required]
        [Column(TypeName = DATE_TIME)]
        public DateTime DateCreated { get; set; }
    }
}
