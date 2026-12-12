using System;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace ChilliSource.Cloud.Web.MVC
{
    public static partial class HtmlHelperExtensions
    {
        public static IUrlHelper GetUrlHelper(this IHtmlHelper htmlHelper)
        {
            IServiceProvider serviceProvider = htmlHelper.ViewContext.HttpContext.RequestServices;
            var urlHelperFactory = serviceProvider.GetRequiredService<IUrlHelperFactory>();

            // should we use GetRequiredService<IActionContextAccessor>().ActionContext ?
            var urlHelper = urlHelperFactory.GetUrlHelper(htmlHelper.ViewContext);
            return urlHelper;
        }
    }
}