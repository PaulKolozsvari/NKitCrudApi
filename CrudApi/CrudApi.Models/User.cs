namespace CrudApi.Models
{
    #region Using Directives

    using NKit.Data.DB.LINQ.Models;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    #endregion //Using Directives

    public class User : NKitBaseModel
    {
        #region Properties

        [Key]
        [Required]
        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        [Required]
        [Column(TypeName = DATE_TIME)]
        public DateTime DateCreated { get; set; }

        #endregion //Properties
    }
}
