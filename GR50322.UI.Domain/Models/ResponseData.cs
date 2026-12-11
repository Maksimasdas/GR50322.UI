using System;
using System.Collections.Generic;
using System.Text;

namespace GR50322.UI.Domain.Models
{
    public class ResponseData<T>
    {
        public ResponseData() { }

        public T? Data { get; set; }
        public bool Success { get; set; } = true;
        public string? ErrorMessage { get; set; }

    }
}
