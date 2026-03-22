using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace MvcCoreCubosJorge.Filters
{
    public class AuthorizeUsersAttribute : AuthorizeAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;

            string controller =
                context.RouteData.Values["controller"].ToString();

            string action =
                context.RouteData.Values["action"].ToString();

            var id =
                context.RouteData.Values["idCubo"];

            ITempDataProvider provider =
                context.HttpContext.RequestServices.GetService<ITempDataProvider>();

            //ESTA CLASE TIENE EL TEMPDATA DE NUESTRA APP
            var tempData = provider.LoadTempData(context.HttpContext);

            //ALMACENAMOS LA INFROMACION
            tempData["controller"] = controller;
            tempData["action"] = action;

            if (id != null)
            {
                tempData["idCubo"] = id.ToString();
            }
            else
            {
                //ELIMINAMOS LA CLAVE PARA QUE NO SE QUEDE ENTRE PETICIONES
                tempData.Remove("idCubo");
            }

            provider.SaveTempData(context.HttpContext, tempData);

            if (user.Identity.IsAuthenticated == false)
            {
                context.Result = GetRoute("Managed", "LogIn");
            }

        }

        private RedirectToRouteResult GetRoute
            (string controller, string action)
        {
            RouteValueDictionary ruta =
                new RouteValueDictionary(new
                {
                    controller = controller,
                    action = action
                });
            RedirectToRouteResult result =
                new RedirectToRouteResult(ruta);
            return result;
        }
    }
}
