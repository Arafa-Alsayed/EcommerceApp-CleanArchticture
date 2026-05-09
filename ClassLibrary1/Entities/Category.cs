using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Core.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string? Description { get; set; }

        public int? ParentCategoryId { get; set; }

        public Category? ParentCategory { get; set; }////ParentCategory (كائن) يجيب لك بيانات الفئة نفسها (Name + Id ...)

        public ICollection<Category> SubCategories { get; set; }//و SubCategories (قائمة) لتمثيل العلاقة بين الفئات الرئيسية والفرعية
           
       
    




    }
}
