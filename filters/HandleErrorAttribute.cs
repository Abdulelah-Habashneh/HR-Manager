using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication1.filters
{
    public class HandleErrorAttribute : Attribute,IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {

            ViewResult viewResult = new ViewResult();
            viewResult.ViewName = "Error";
            context.Result=viewResult;




            //catch code
            //ContentResult contentResult = new ContentResult();
            //contentResult.Content = "Some exception throw";
            //context.Result= contentResult;
        }
    }
}
