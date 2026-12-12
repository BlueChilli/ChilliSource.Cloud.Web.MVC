using ChilliSource.Core.Extensions;
using ChilliSource.Cloud.Core;
using ChilliSource.Cloud.Web;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;

using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.DataProtection;

namespace ChilliSource.Cloud.Web.MVC
{

    /// <summary>
    /// Represents options of the navigation menu.
    /// </summary>
    public class NavMenuOptions
    {
        /// <summary>
        /// Creates a new instance of NavMenuOptions with default options.
        /// </summary>
        public NavMenuOptions()
        {
            NavCssClasses = "";
            MatchAction = true;
            Icon = "";
            IconActive = "";
            AjaxTarget = "menu-target";
        }

        /// <summary>
        /// Gets or sets the CSS classes for navigation menu.
        /// </summary>
        public string NavCssClasses { get; set; }
        /// <summary>
        /// Gets or sets route values.
        /// </summary>
        public object RouteValues { get; set; }
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        public Dictionary<string, bool> Status { get; set; }
        /// <summary>
        /// Indicates whether to match the action or not.
        /// </summary>
        public bool MatchAction { get; set; }
        /// <summary>
        /// Indicates whether to match action by status or not.
        /// </summary>
        public bool MatchActiveByStatus { get; set; }
        /// <summary>
        /// Gets or sets the icon of the navigation menu.
        /// </summary>
        public string Icon { get; set; }
        /// <summary>
        /// Gets or sets the active icon of the navigation menu.
        /// </summary>
        public string IconActive { get; set; }
        /// <summary>
        /// Indicates whether the navigation menu is making AJAX call or not. 
        /// </summary>
        public bool IsAjax { get; set; }
        /// <summary>
        /// Gets or sets the id of HTML "div" element which to be populated by AJAX call back. 
        /// </summary>
        public string AjaxTarget { get; set; }
    }

    /// <summary>
    /// Represents the navigation tab.
    /// </summary>
    public class NavTabItem
    {
        /// <summary>
        /// Creates a new instance of NavTabItem.
        /// </summary>
        public NavTabItem()
        {
            this.IconActive = "";
        }

        /// <summary>
        /// Creates a new instance of NavTabItem with specified MenuNode.
        /// </summary>
        /// <param name="menuNode">The menu node.</param>
        public NavTabItem(MenuNode menuNode) : this()
        {
            this.LinkText = menuNode.Title;
            this.Action = menuNode.Action;
            this.Controller = menuNode.Controller;
            this.Area = menuNode.Area;
            this.RouteName = menuNode.RouteName;
            this.Icon = menuNode.Icon;
        }

        /// <summary>
        /// Gets or sets the text of the link.
        /// </summary>
        public string LinkText { get; set; }     //Defaults to Action if not set
        /// <summary>
        /// Gets or sets the action name.
        /// </summary>
        public string Action { get; set; }       //Must be set
        /// <summary>
        /// Gets or sets the controller name.
        /// </summary>
        public string Controller { get; set; }   //Defaults to current controller if not set
        /// <summary>
        /// Gets or sets the area name.
        /// </summary>
        public string Area { get; set; }         //Defaults to currrent area if not set
        /// <summary>
        /// Gets or sets the route name.
        /// </summary>
        public string RouteName { get; set; }
        /// <summary>
        /// Gets or sets the icon of the link.
        /// </summary>
        public string Icon { get; set; }
        /// <summary>
        /// Gets or sets the active icon.
        /// </summary>
        public string IconActive { get; set; }   //If Icon is set, activeIcon defaults to "icon-ok" also used for when status is true
        /// <summary>
        /// Gets or sets the route values.
        /// </summary>
        public object RouteValues { get; set; }
        /// <summary>
        /// Indicates whether the link has status or not.
        /// </summary>
        public bool HasStatus { get; set; }
        /// <summary>
        /// Indicates whether the link is active or not.
        /// </summary>
        public bool IsActive { get; set; }       // For default when using Ajax menus

    }
}