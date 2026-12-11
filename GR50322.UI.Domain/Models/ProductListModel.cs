using System;
using System.Collections.Generic;
using System.Text;

namespace GR50322.UI.Domain.Models
{
    public class ProductListModel<T>
    {
        public List<T> Items { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
    }
}
