using CoreLibrary.Entities.PageDomen;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entatity
{
    public class ClassModel : LogerInfo
    {
        [Key]
        public int Id { get; set; }
        public  string ClassName { get; set; }
        public  int ClassId { get; set; }
    }
}
