using MauiJegyzet13c12025.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using SQLite;

namespace MauiJegyzet13c12025.mvvm.model
{
    [System.ComponentModel.DataAnnotations.Schema.Table("tasks")]
    public class Jegyzet : TableData
    {
        [NotNull]
        public string Title { get; set; }
        [NotNull]
        public string Description { get; set; }
        [NotNull]
        public string Status { get; set; }
        [NotNull]
        public string Priority { get; set; }
        [NotNull]
        public DateTime DueDate { get; set; }
        [NotNull]
        public DateTime CreatedAt { get; set; }
        [NotNull]
        public DateTime UpdatedAt { get; set; }
        [NotNull]
        public string People { get; set; }
    }
}
