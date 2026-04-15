using ControlUtil.log;
using ControlViewModel.kpi.Queries;
using ControlViewModel.kpi.Tables;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace Angle.Helpers
{
    public class JqGridModelBinder : DefaultModelBinder
    {

        private List<string> Skip = new List<string>() {"id", "filters","nd",
"rows",
"page",
"sidx",
"sord" };


        public override object BindModel(ControllerContext controllerContext,
            ModelBindingContext bindingContext)
        {

            if (bindingContext.ModelType == typeof(PageQuery))
            {

                HttpRequestBase request = controllerContext.HttpContext.Request;

                int page = Convert.ToInt32(request.QueryString.Get("page").ToString());
                bool isSearch = Convert.ToBoolean(request.QueryString.Get("_search").ToString());
                int rows = Convert.ToInt32(request.QueryString.Get("rows").ToString());
                string sidx = request.QueryString.Get("sidx").ToString();
                string sord = request.QueryString.Get("sord").ToString();
                RulesFilter filter = null;
                StringDictionary Params = new StringDictionary();

                if (!string.IsNullOrEmpty(request.QueryString.Get("filters"))) {
                    filter = JsonConvert.DeserializeObject<RulesFilter>(request.QueryString.Get("filters").ToString());
                }

                foreach (string item in controllerContext.HttpContext.Request.QueryString.Keys)
                {
                    if (!string.IsNullOrEmpty(item)) {
                        if (Skip.IndexOf(item.ToLower()) < 0)
                        {
                            Params.Add(item, controllerContext.HttpContext.Request.QueryString[item]);
                        }
                    }
                    
                }

                return new PageQuery
                {
                     Page = page, IsSearch = isSearch, Rows= rows,
                    Sidx = sidx, Sord = sord, Filter = filter,  Params = Params

                };


            }
            else
            {
                return base.BindModel(controllerContext, bindingContext);
            }
        }

    }
}