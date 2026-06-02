using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Учет.Models
{
    public partial class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int? ParentDepartmentId { get; set; }
        public virtual Department? ParentDepartment { get; set; }
        public virtual ICollection<Department> InverseParentDepartment { get; set; } = new List<Department>();
        public virtual ICollection<Asset> Assets { get; set; } = new List<Asset>();
        public ObservableCollection<Department> Children { get; set; } = new ObservableCollection<Department>();
    }
}