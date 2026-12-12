using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ChilliSource.Core.Extensions;

using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ChilliSource.Cloud.Web.MVC
{
    /// <summary>
    /// Base class for CheckSum attributes
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public abstract class CheckSumNumberAttribute : ValidationAttribute
        , IClientModelValidator
    {
        /// <summary>
        /// Description of CheckSumType to be used in client validation rules.
        /// </summary>
        public string CheckSumType { get; private set; }

        protected CheckSumNumberAttribute(string checkSumType)
        {
            CheckSumType = checkSumType;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes.AddOrSkipIfExists("data-val", "true");
            context.Attributes.AddOrSkipIfExists("data-val-checksum", FormatErrorMessage(context.ModelMetadata.DisplayName));
            context.Attributes.AddOrSkipIfExists("data-val-checksum-checksumtype", this.CheckSumType);
        }

        protected static string RemoveWhitespacesInBetween(string number)
        {
            return number.Replace(" ", "");
        }
    }
}