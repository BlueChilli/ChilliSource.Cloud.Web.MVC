using ChilliSource.Cloud.Core;
using ChilliSource.Core.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace ChilliSource.Cloud.Web.MVC
{
    public static partial class TemplateHelper
    {
        private static readonly SelectListItem[] SingleEmptyItem = { new SelectListItem { Text = "", Value = "" } };

        public static Task<IHtmlContent> FieldTemplateInnerForAsync<TModel, TValue>(this IHtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, object htmlAttributes)
        {
            var fieldOptions = TemplateOptions.CreateDefaultFieldTemplateOptions();
            fieldOptions.HtmlAttributes = htmlAttributes;

            return FieldTemplateInnerForAsync(html, expression, fieldOptions);
        }

        public static Task<IHtmlContent> FieldTemplateInnerForAsync<TModel, TValue>(this IHtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, IFieldTemplateOptions fieldOptions = null)
        {
            if (fieldOptions == null)
                fieldOptions = TemplateOptions.CreateDefaultFieldTemplateOptions();

            var templateModel = fieldOptions.CreateFieldInnerTemplateModel(html, expression);

            //Options may have changed, calling GetOptions()
            templateModel = templateModel.GetOptions().ProcessInnerField(templateModel);

            //Options may have changed, calling GetOptions()
            templateModel = templateModel.GetOptions().PostProcessInnerField(templateModel);

            return templateModel.GetOptions().RenderAsync(html, templateModel);
        }
    }
}