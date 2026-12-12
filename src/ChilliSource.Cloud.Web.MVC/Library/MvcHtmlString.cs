using Microsoft.AspNetCore.Html;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;

namespace ChilliSource.Cloud.Web.MVC
{
    public static partial class MvcHtmlStringCompatibility
    {
        [DebuggerDisplay("{DebuggerToString()}")]
        private class SimpleMvcHtmlString : HtmlString
        {
            public SimpleMvcHtmlString(string value)
                : base(value ?? String.Empty) { }

            public override string ToString()
            {
                throw new ApplicationException("SimpleMvcHtmlString.ToString() is not intended to be used");
            }

            private string DebuggerToString()
            {
                return base.Value;
            }
        }

        [DebuggerDisplay("{DebuggerToString()}")]
        private class CompositeMvcHtmlString : IHtmlContent
        {
            private List<IHtmlContent> _contentList = new List<IHtmlContent>();

            public CompositeMvcHtmlString() { }

            public void AddElement(IHtmlContent content)
            {
                if (content is CompositeMvcHtmlString)
                {
                    //flattens structure when adding a composite.
                    _contentList.AddRange((content as CompositeMvcHtmlString)._contentList);
                }
                else
                {
                    _contentList.Add(content);
                }
            }

            public void AddElements(IEnumerable<IHtmlContent> contents)
            {
                foreach (var content in contents)
                {
                    //using append method to flatten structure if needed
                    this.Append(content);
                }
            }

            public void WriteTo(TextWriter writer, HtmlEncoder encoder)
            {
                for (int i = 0; i < _contentList.Count; i++)
                {
                    _contentList[i].WriteTo(writer, encoder);
                }
            }

            public override string ToString()
            {
                throw new ApplicationException("CompositeMvcHtmlString.ToString() is not intended to be used");
            }

            private string DebuggerToString()
            {
                using (var writer = new StringWriter())
                {
                    this.WriteTo(writer, HtmlEncoder.Default);
                    return writer.ToString();
                }
            }
        }
    }
}
