using TempManager.Models;
using Microsoft.AspNetCore.Mvc;


namespace TempManager.Controllers
{
    public class ValidationController : Controller
    {
        private TempManagerContext context;
        public ValidationController(TempManagerContext ctx) => context = ctx;
        public JsonResult CheckDate(string date)
        {
            {
                // convert to DateTime
                if (!DateTime.TryParse(date, out DateTime dt))
                {
                    
                    return Json("Invalid date format.");
                }

                
                bool exists = context.Temps.Any(t => t.Date == dt);

                if (!exists)
                {
                    // valid if not in use
                    return Json(true);
                }
                else
                {
                    // date exists send error message
                    return Json("That date is already in the database.");
                }
            }
        }
    }
}

