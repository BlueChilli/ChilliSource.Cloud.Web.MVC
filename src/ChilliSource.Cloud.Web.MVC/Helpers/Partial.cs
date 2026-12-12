using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.DataProtection;

namespace ChilliSource.Cloud.Web.MVC
{
    public static partial class HtmlHelperExtensions
    {
        public static Task<IHtmlContent> PartialForAsync<TModel, TProperty>(this IHtmlHelper<TModel> html, System.Linq.Expressions.Expression<Func<TModel, TProperty>> expression, string partialViewName)
        {
            var expressionProvider = new ModelExpressionProvider(html.MetadataProvider);
            var explorer = expressionProvider.CreateModelExpression(html.ViewData, expression).ModelExplorer;
            string htmlFieldName = expressionProvider.GetExpressionText(expression);
            object model = explorer.Model;

            string htmlFieldPrefix;
            if (html.ViewData.TemplateInfo.HtmlFieldPrefix != "")
            {
                htmlFieldPrefix = $"{html.ViewData.TemplateInfo.HtmlFieldPrefix}{(htmlFieldName == "" ? "" : "." + htmlFieldName)}";
            }
            else
            {
                htmlFieldPrefix = htmlFieldName;
            }

            var viewData = new ViewDataDictionary(html.ViewData);
            viewData.TemplateInfo.HtmlFieldPrefix = htmlFieldPrefix;

            return html.PartialAsync(partialViewName, model, viewData);
        }
    }
}
