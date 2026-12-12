using System;
using System.Text;

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Html;

namespace ChilliSource.Cloud.Web.MVC
{
    public static partial class HtmlHelperExtensions
    {
        /// <summary>
        /// Returns string for HTML attributes.
        /// </summary>
        /// <typeparam name="TModel">The type of the model.</typeparam>
        /// <param name="html">The System.Web.Mvc.HtmlHelper instance that this method extends.</param>
        /// <param name="htmlAttributes">An object that contains the HTML attributes.</param>
        /// <returns>An HTML-encoded string for HTML attributes.</returns>
        public static IHtmlContent Attributes<TModel>(this IHtmlHelper<TModel> html, object htmlAttributes)
        {
            var attributes = RouteValueDictionaryHelper.CreateFromHtmlAttributes(htmlAttributes);
            var result = MvcHtmlStringCompatibility.Empty();
            foreach (var key in attributes.Keys)
            {
                result = result.Append(String.Format(@" {0}=""{1}""", key, attributes[key]));
            }

            return result;
        }
    }
}