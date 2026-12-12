using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace ChilliSource.Cloud.Web.MVC
{
    public static partial class TemplateHelper
    {
        #region Container Template
        private static async Task<FieldTemplateContent> CreateTemplateContentAsync(this IHtmlHelper html, ITemplatePathProvider template, object model)
        {
            var content = await html.PartialAsync($"{template.ViewPath}", model);

            return new FieldTemplateContent(content);
        }        

        public static Task<IHtmlContent> TemplateAsync(this IHtmlHelper html, ITemplatePathProvider template, object model = null)
        {
            return html.PartialAsync($"{template.ViewPath}", model);
        }

        public static async Task<IDisposable> ContainerTemplateAsync(this IHtmlHelper html, ITemplatePathProvider template, object model = null)
        {
            var templateContent = await CreateTemplateContentAsync(html, template, model);

            return new DisposableWrapper(html, () => templateContent.BeginContent(), () => templateContent.EndContent());
        }

        public static async Task<IHtmlContent> ContainerTemplateBeginAsync(IHtmlHelper html, ITemplatePathProvider template, object model)
        {
            return (await CreateTemplateContentAsync(html, template, model)).BeginContent();
        }

        public static async Task<IHtmlContent> ContainerTemplateEnd(IHtmlHelper html, ITemplatePathProvider template, object model)
        {
            return (await CreateTemplateContentAsync(html, template, model)).EndContent();
        }
        #endregion
    }

    internal class FieldTemplateContent
    {
        IHtmlContent _beginHtmlContent;
        IHtmlContent _endHtmlContent;

        public int ContentLength { get; private set; }

        internal FieldTemplateContent(IHtmlContent content)
        {
            var sb = new StringBuilder();
            using (var writer = new StringWriter(sb))
            {
                content.WriteTo(writer, HtmlEncoder.Default);
            }

            var htmlContentStr = sb.ToString();

            this.ContentLength = htmlContentStr.Length;

            var index = htmlContentStr.IndexOf(FieldTemplateModel.InnerTemplateMarker);
            if (index >= 0)
            {
                _beginHtmlContent = MvcHtmlStringCompatibility.Create(htmlContentStr.Substring(0, index));
                _endHtmlContent = MvcHtmlStringCompatibility.Create(htmlContentStr.Substring(index + FieldTemplateModel.InnerTemplateMarker.Length));
            }
            else
            {
                _beginHtmlContent = MvcHtmlStringCompatibility.Empty();
                _endHtmlContent = MvcHtmlStringCompatibility.Empty();
            }
        }

        public IHtmlContent BeginContent()
        {
            return _beginHtmlContent;
        }

        public IHtmlContent EndContent()
        {
            return _endHtmlContent;
        }
    }

    internal class FieldTemplateHtmlContent : IHtmlContent
    {
        FieldTemplateContent _templateContent;
        IHtmlContent _innerContent;

        public FieldTemplateHtmlContent(FieldTemplateContent templateContent, IHtmlContent innerContent)
        {
            _templateContent = templateContent;
            _innerContent = innerContent;
        }

        public void WriteTo(TextWriter writer, HtmlEncoder encoder)
        {
            _templateContent.BeginContent().WriteTo(writer, encoder);
            _innerContent.WriteTo(writer, encoder);
            _templateContent.EndContent().WriteTo(writer, encoder);
        }
    }
}