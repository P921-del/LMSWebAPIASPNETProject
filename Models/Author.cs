using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FCILibararyManagementSystemReactApp.Server.Models
{
    public class Author : BaseModel
    {
     
        public string AuthorName { get; set; }

        [NotMapped]
        public virtual  IList<AuthorBook> AuthorBooks { get; set; } = new List<AuthorBook>();
    }
}
