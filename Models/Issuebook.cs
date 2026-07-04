using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LibraryManagementSystems.Models
{
    public class Issue
    {
        
            public int IssueId { get; set; }
            public int UserId { get; set; }
            public int BookId { get; set; }
            public DateTime IssueDate { get; set; }
            public DateTime? ReturnDate { get; set; }
        }

    }
