using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ControlUtil.log;
namespace Angle
{
    public static class HTMLHelperExtensions
    {

        public static string SortedTableHeader(this HtmlHelper html, string ColName, string Label, string SortField, string SortDirection)
        {

            string img = "";
            if (ColName.ToLower() == SortField.ToLower())
            {
                if (SortDirection.ToLower() == "asc")
                {
                    UrlHelper urlHelper = new UrlHelper(html.ViewContext.RequestContext);
                    String imgUrl = urlHelper.Content("~/Content/Images/col-up-icon.png");

                    img = $"<img src='{imgUrl}' style='vertical-align:central' />";
                }
                else
                {
                    UrlHelper urlHelper = new UrlHelper(html.ViewContext.RequestContext);
                    String imgUrl = urlHelper.Content("~/Content/Images/col-down-icon.png");

                    img = $"<img src='{imgUrl}' style='vertical-align:central' />";
                }
            }

            string htmlstring = $@"
                    <table>
                    <tr style='vertical-align:bottom;'>
                           <td>
                               {Label}
                           </td>
   
                           <td>
{img}                             
                        </td>
                    </tr>
                </table>
        ";


            return htmlstring;
        }


        public static string VisibleColumn(this HtmlHelper html, string Col, List<string> Columnas) {
            if (Columnas.Count == 0) return "";

            if (Columnas.IndexOf(Col) < 0) {
                return "display:none;";
            }

            return "";
        }

        public static string isCollapsed(this HtmlHelper html, string area)
        {

            try
            {
                string Colapsed = "collapsed";
                string actualArea = (string)html.ViewContext.RouteData.DataTokens["area"];


                //ControlUtil.log.FileLog.Log(area.ToLower() + "==" + actualArea.ToLower());
                if (!string.IsNullOrEmpty(area))
                {
                    if (actualArea.ToLower() == area.ToLower())
                    {
                        Colapsed = "";
                    }
                }


                //ControlUtil.log.FileLog.Log(area.ToLower() + "==>" + Colapsed);
                return Colapsed;

            }
            catch (Exception ex)
            {

                return "";
            }
          

        }


        public static string isExpanded(this HtmlHelper html, string area)
        {

            try
            {
                string Expanded = "false";
                string actualArea = (string)html.ViewContext.RouteData.DataTokens["area"];

                //ControlUtil.log.FileLog.Log(area.ToLower() + "==" + actualArea.ToLower());
                if (!string.IsNullOrEmpty(area))
                {
                    if (actualArea.ToLower() == area.ToLower())
                    {
                        Expanded = "true";
                    }
                }

                //ControlUtil.log.FileLog.Log(area.ToLower() + "==>" + Expanded);

                return Expanded;

            }
            catch (Exception)
            {

                return "true";
            }
       
        }

        public static string isActive(this HtmlHelper html, string area = null, string controller = null, string action = null)
        {

            try
            {

                string activeClass = "active"; // change here if you another name to activate sidebar items
                                               // detect current app state

                string actualArea = (string)html.ViewContext.RouteData.DataTokens["area"];
                string actualAction = (string)html.ViewContext.RouteData.Values["action"];
                string actualController = (string)html.ViewContext.RouteData.Values["controller"];

                if (String.IsNullOrEmpty(controller) && String.IsNullOrEmpty(action))
                {

                    return (area.ToLower() == actualArea.ToLower()) ? activeClass : String.Empty;

                }
                else
                {
                    if (String.IsNullOrEmpty(area))
                        area = actualArea;

                    if (String.IsNullOrEmpty(controller))
                        controller = actualController;

                    if (String.IsNullOrEmpty(action))
                        action = actualAction;


                    if (action == "*")
                    {
                        return (area.ToLower() == actualArea.ToLower() && controller.ToLower() == actualController.ToLower()) ? activeClass : String.Empty;
                    }
                    else
                    {
                        return (area.ToLower() == actualArea.ToLower() && controller.ToLower() == actualController.ToLower() && action.ToLower() == actualAction.ToLower()) ? activeClass : String.Empty;
                    }



                }


            }
            catch (Exception ex)
            {

                return string.Empty;
            }



        }
    }
}
