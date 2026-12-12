using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ChilliSource.Cloud.Web.MVC
{
    /// <summary>
    /// Sets a custom label for a field.
    /// </summary>
    public class LabelAttribute : Attribute, IMetadataAware
    {
        public const string Key = "CharactersLeft";

        /// <summary>
        /// Label text
        /// </summary>
        public string Value { get; set; }

        public LabelAttribute(string value)
        {
            Value = value;
        }

        public void GetDisplayMetadata(DisplayMetadataProviderContext metadata)
        {
            metadata.AdditionalValues()[Key] = Value;
        }
    }
}