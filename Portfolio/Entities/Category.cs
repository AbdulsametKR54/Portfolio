using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Portfolio.Entities
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        [ValidateNever]
        public List<Project> Projects { get; set; }
    }
}
