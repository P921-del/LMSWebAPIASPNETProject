using FCILibararyManagementSystemReactApp.Server.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace FCILibararyManagementSystemReactApp.Server.Models
{
    public class Publisher :BaseModel
    {
        public string PublisherName { get; set; }

        [NotMapped]
        public virtual IList<PublisherBook> PublisherBooks { get; set; } = new List<PublisherBook>();
    }
}
