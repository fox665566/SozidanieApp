using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace SozidanieApp.Models
{
        public class Application
        {
            public int Id { get; set; }
            public string FullName { get; set; } 
            public string Phone { get; set; }
            public string Email { get; set; }
            public string PreferredTopic { get; set; }
            public DateTime PreferredDate { get; set; }
            public string Status { get; set; } 

            
            public Application()
            {
                Status = "Новая";
            }
        }
    }
