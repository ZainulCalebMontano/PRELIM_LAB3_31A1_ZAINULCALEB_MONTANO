using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PRELIM_LAB3_31A1_ZAINULCALEB_MONTANO.Models;

namespace PRELIM_LAB3_31A1_ZAINULCALEB_MONTANO.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<BaseEntity> customers = new List<BaseEntity>
            {
               new Customer { CustomerID = "C001", FirstName = "Liam", MiddleName = "P", LastName = "Navarro", Birthday = new DateTime(1993, 9, 14) },
               new Customer { CustomerID = "C002", FirstName = "Mia", MiddleName = "Q", LastName = "Villanueva", Birthday = new DateTime(1996, 2, 27) },
               new Customer { CustomerID = "C003", FirstName = "Noah", MiddleName = "S", LastName = "Torres", Birthday = new DateTime(2001, 10, 3) },
               new Customer { CustomerID = "C004", FirstName = "Olivia", MiddleName = "V", LastName = "Ramos", Birthday = new DateTime(1999, 12, 19) },
               new Customer { CustomerID = "C005", FirstName = "Paul", MiddleName = "W", LastName = "Mendoza", Birthday = new DateTime(1994, 6, 8) },

               new PremiumCustomer { CustomerID = "P001", FirstName = "Quinn", MiddleName = "X", LastName = "Santiago", Birthday = new DateTime(1988, 3, 22) },
               new PremiumCustomer { CustomerID = "P002", FirstName = "Ruby", MiddleName = "Y", LastName = "Castro", Birthday = new DateTime(1991, 7, 30) },
               new PremiumCustomer { CustomerID = "P003", FirstName = "Sean", MiddleName = "Z", LastName = "Bautista", Birthday = new DateTime(1995, 11, 11) },
               new PremiumCustomer { CustomerID = "P004", FirstName = "Tina", MiddleName = "A", LastName = "Flores", Birthday = new DateTime(1993, 5, 25) },
               new PremiumCustomer { CustomerID = "P005", FirstName = "Uri", MiddleName = "B", LastName = "Domingo", Birthday = new DateTime(1987, 8, 16) }
            };

            return View(customers);
        }
    }
}
