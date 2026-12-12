using ChilliSource.Core.Extensions;
using ChilliSource.Cloud.Core;
using ChilliSource.Cloud.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Routing;

namespace ChilliSource.Cloud.Web.MVC
{
    /// <summary>
    /// Represents the base functionality for menu item.
    /// </summary>
    public class MenuNode
    {
        /// <summary>
        /// Initializes a new instance of the MenuNode class.
        /// </summary>
        public MenuNode()
        {
            Id = "";
            Area = "";
            Controller = "";
            Action = "";
            Title = "";
            Target = "";
            CssClass = "";

            Tags = new List<string>();
            NotTags = new List<string>();

            Children = new List<MenuNode>();
        }

        /// <summary>
        /// The menu id.
        /// </summary>
        public string Id { get; set; }  // Can be used to set an id on a html tag etc

        /// <summary>
        /// The formatted menu id by type.
        /// </summary>
        /// <param name="type">The menu id type.</param>
        /// <returns>The formatted menu id.</returns>
        public string GetIdAs(MenuIdType type)
        {
            return String.Format("{0}_{1}", type, this.Id);
        }

        //Route
        /// <summary>
        /// The area name.
        /// </summary>
        public string Area { get; set; }

        /// <summary>
        /// The controller name.
        /// </summary>
        public string Controller { get; set; }

        /// <summary>
        /// The action name.
        /// </summary>
        public string Action { get; set; }

        /// <summary>
        /// The route name.
        /// </summary>
        public string RouteName { get; set; }
        private string _View;
        /// <summary>
        /// The View name.
        /// </summary>
        public string View  //return View(MyMenu.Project_Index.View)
        {
            get
            {
                return this.ReturnMe()._View.DefaultTo(Action);
            }
            set { _View = value; }
        }

        private string _Title;

        /// <summary>
        /// The menu title.
        /// </summary>
        public string Title
        {
            get
            {
                var action = (Parent == null || Parent.Action == Action) ? Action : Action.TrimStart(Parent.Action);
                return _Title.DefaultTo(action.ToSentenceCase(splitByUppercase: true), Controller.ToSentenceCase(splitByUppercase: true));
            }
            set { _Title = value; }
        }

        /// <summary>
        /// Used to populate title in action items like buttons. Defaults to this.Action[space]this.controller all in sentence case eg "Create project".
        /// </summary>
        private string _ActionTitle;
        /// <summary>
        /// The action title.
        /// </summary>
        public string ActionTitle
        {
            get { return _ActionTitle.DefaultTo(Title); }
            set { _ActionTitle = value; }
        }

        /// <summary>
        /// Parent menu node.
        /// </summary>
        public MenuNode Parent { get; set; }

        /// <summary>
        /// Children menu nodes.
        /// </summary>
        public List<MenuNode> Children { get; set; }

        /// <summary>
        /// The alias for menu node.
        /// </summary>
        public MenuNode Alias { get; set; }

        private string _Target;
        /// <summary>
        /// The menu target.
        /// </summary>
        public string Target { get { return _Target.DefaultTo("menu-target"); } set { _Target = value; } }

        /// <summary>
        /// The role name.
        /// </summary>
        public string Role { set { Roles = new List<string> { value }; } }

        /// <summary>
        /// The list of roles.
        /// </summary>
        public List<string> Roles { get; set; }

        /// <summary>
        /// The tag name.
        /// </summary>
        public string Tag { set { Tags = new List<string> { value }; } }
        /// <summary>
        /// The list of tags.
        /// </summary>
        public List<string> Tags { get; set; }
        /// <summary>
        /// The not tag name.
        /// </summary>
        public string NotTag { set { NotTags = new List<string> { value }; } }
        /// <summary>
        /// The list of not tags.
        /// </summary>
        public List<string> NotTags { get; set; }

        /// <summary>
        /// Resolve tags based on the list of tags and notTags.
        /// </summary>
        /// <param name="tags">A list of tags.</param>
        /// <param name="notTags">A list of not tags.</param>
        /// <returns>True if any item in tags exists and any item in not tags exists, otherwise False.</returns>
        public bool ResolveTags(List<string> tags = null, List<string> notTags = null)
        {
            return (tags == null || Tags == null || Tags.Intersect(tags).Count() > 0) && (notTags == null || NotTags == null || NotTags.Intersect(notTags).Count() == 0);
        }

        private string _CssClass;
        /// <summary>
        /// Get the CssClass for this menu, generally this is used in the layout container so that targeting particular pages in css is made easy.
        /// </summary>
        public string CssClass
        {
            get { return _CssClass.DefaultTo(Id.ToCssClass()); }
            set { _CssClass = value; }
        }
        /// <summary>
        /// Get the icon name.
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// Get the icon name formatted with the icon class.
        /// </summary>
        /// <param name="iconClasses">The icon class name.</param>
        /// <returns>Returns formatted icon name.</returns>
        private string ResolveIcon(string iconClasses)
        {
            if (iconClasses.Equals("icon-white") && !String.IsNullOrEmpty(Icon)) return $"{Icon} {iconClasses}";
            return iconClasses.DefaultTo(Icon);
        }

        /// <summary>
        /// Get menu title.
        /// </summary>
        /// <returns>Menu title.</returns>
        public override string ToString()
        {
            return Title;
        }

        #region Url / Uri / RouteValue / Is Current


        /// <summary>
        /// Creates an instance of RouteValueDictionary from id and route value parameters.
        /// </summary>
        /// <param name="id">The value of id in the route values.</param>
        /// <param name="routeValues">The route value parameters.</param>
        /// <returns>An object of RouteValueDictionary.</returns>
        public RouteValueDictionary RouteValues(int id, object routeValues = null)
        {
            return RouteValues(id.ToString(), routeValues);
        }

        /// <summary>
        /// Creates an instance of RouteValueDictionary from id and route value parameters.
        /// </summary>
        /// <param name="id">The value of id in the route values.</param>
        /// <param name="routeValues">The route value parameters.</param>
        /// <returns>An object of RouteValueDictionary.</returns>
        public RouteValueDictionary RouteValues(string id = "", object routeValues = null)
        {
            MenuNode menuNode = this.ReturnMe();
            var routeValuesDictionary = routeValues as RouteValueDictionary;
            if (routeValuesDictionary == null) routeValuesDictionary = new RouteValueDictionary(routeValues);
            routeValuesDictionary["area"] = menuNode.Area;
            routeValuesDictionary["controller"] = menuNode.Controller;
            routeValuesDictionary["action"] = menuNode.Action;
            if (!String.IsNullOrEmpty(id)) routeValuesDictionary["id"] = id;
            return routeValuesDictionary;
        }

        #region Get Menu
        /// <summary>
        /// Creates an instance of MenuNode by area, controller and action.
        /// </summary>
        /// <param name="area">The area name.</param>
        /// <param name="controller">The Controller Name.</param>
        /// <param name="action">The action Name.</param>
        /// <returns>An object of MenuNode.</returns>
        public static MenuNode GetMenu(string area = "", string controller = "", string action = "")
        {
            var fields = MenuBase.MenuType.GetFields();
            var controllers = new List<MenuNode>();
            foreach (var field in fields)
            {
                var menuNode = field.GetValue(null) as MenuNode;
                if (menuNode.Action.Equals(action, StringComparison.OrdinalIgnoreCase) &&
                    menuNode.Controller.Equals(controller, StringComparison.OrdinalIgnoreCase) &&
                    menuNode.Area.Equals(area, StringComparison.OrdinalIgnoreCase))
                {
                    return menuNode.ReturnMe();
                }
                if (menuNode.Controller.Equals(controller, StringComparison.OrdinalIgnoreCase) &&
                    menuNode.Area.Equals(area, StringComparison.OrdinalIgnoreCase))
                {
                    controllers.Add(menuNode);
                }

            }
            if (controllers.Count > 0) return controllers[0];
            return new MenuNode();
        }

        public static MenuNode GetMenuFromRouteData(RouteData routeData)
        {
            if (routeData.DataTokens.ContainsKey(RouteHelper.KeyArea)) routeData.Values.AddOrSkipIfExists(RouteHelper.KeyArea, routeData.DataTokens[RouteHelper.KeyArea]);

            return GetMenuFromRouteData(routeData.Values);
        }

        /// <summary>
        /// Creates an instance of MenuNode from route data.
        /// </summary>
        /// <param name="routeData">A System.Web.Routing.RouteValueDictionary.</param>
        /// <returns>An object of MenuNode.</returns>
        public static MenuNode GetMenuFromRouteData(RouteValueDictionary routeData)
        {
            var area = RouteHelper.CurrentArea(routeData) ?? "";
            var controller = RouteHelper.CurrentController(routeData) ?? "";
            var action = RouteHelper.CurrentAction(routeData) ?? "";
            return GetMenu(area, controller, action);
        }

        public static List<MenuNode> GetRootNodes(Type menuType)
        {
            var result = new List<MenuNode>();
            var fields = menuType.GetFields();
            foreach (var field in fields)
            {
                var menu = field.GetValue(null) as MenuNode;
                if (menu != null && menu.Parent == null)
                {
                    result.Add(menu);
                }
            }
            return result;
        }
        #endregion


        #endregion


        /// <summary>
        /// Returns true if menu node is visible.
        /// </summary>
        /// <param name="visibility">The menu node visibility.</param>
        /// <returns>True if menu node is visible; otherwise, False.</returns>
        private bool IsVisible(IMenuNodeVisibility visibility)
        {
            if (visibility == null)
                return true;

            if (this.Alias != null)
                return this.Alias.IsVisible(visibility);

            return visibility.IsVisible(this);
        }

        #region NavTab
        #endregion

        /// <summary>
        /// Retrieve a list of parent menu nodes starting from the First.
        /// </summary>
        /// <param name="childMenuNode">The child menu item.</param>
        /// <returns>A list of parent menu nodes.</returns>
        public List<MenuNode> GetAncestry(MenuNode childMenuNode)
        {
            var result = new List<MenuNode>();

            while (childMenuNode.Parent != null)
            {
                result.Insert(0, childMenuNode.Parent);
                childMenuNode = childMenuNode.Parent;
            }
            return result;
        }


        #region Misc Helpers
        /// <summary>
        /// Get menu node or its Alias.
        /// </summary>
        /// <returns>An instance of MenuNode class.</returns>
        public MenuNode ReturnMe()
        {
            return this.Alias == null ? this : this.Alias;
        }
        #endregion
    }

    /// <summary>
    /// This interface is intended to establish menu node visibility.
    /// </summary>
    public interface IMenuNodeVisibility
    {
        /// <summary>
        /// Checks whether the menu item is visible or not.
        /// </summary>
        /// <param name="Menu">The MenuNode.</param>
        /// <returns>True if menu item is visible, otherwise false.</returns>
        bool IsVisible(MenuNode Menu);
    }

    /// <summary>
    /// This interface allows the customisation of the menu status (active or inactive)
    /// </summary>
    public interface IMenuNodeStatus
    {
        /// <summary>
        /// Checks whether the menu item is active or not
        /// </summary>
        /// <param name="menu">The MenuNode.</param>
        /// <param name="routeValues"></param>
        /// <returns>True if menu item is active, otherwise false</returns>
        bool IsActive(MenuNode menu, object routeValues = null);
    }
}
