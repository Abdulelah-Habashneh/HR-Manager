using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication1.filters
{

    //note : Custom Filter to add filter during exection and after exection 
    public class MyCustomAttribute : Attribute, IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            throw new NotImplementedException();
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            throw new NotImplementedException();
        }
    }
}
