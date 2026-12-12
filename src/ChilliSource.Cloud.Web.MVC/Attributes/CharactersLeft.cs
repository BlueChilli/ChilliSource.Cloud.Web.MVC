using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace ChilliSource.Cloud.Web.MVC
{
    /// <summary>
    /// Use StringLength in combination with CharactersLeft to show the characters left countdown close to a string input field.
    /// </summary>
    public class CharactersLeftAttribute : Attribute, IMetadataAware
    {
        public const string Key = "CharactersLeft";

        public void GetDisplayMetadata(DisplayMetadataProviderContext metadata)
        {
            metadata.AdditionalValues()[Key] = true;
        }
    }
}
