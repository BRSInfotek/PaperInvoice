using BRS07.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VAdvantage.Utility;

namespace BRS07.Controllers
{
    public class BRS07InventoryController : Controller
    {
        // GET: BRS07/BRS07BarcodeScan
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult GetDocumentTypeInfo(string fields)
        {
            string retJSON = "";
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;
                BRS07InventoryModel obj = new BRS07InventoryModel();
                retJSON = JsonConvert.SerializeObject(obj.GetDocumentTypeInfo(ctx, Convert.ToInt32(fields)));
            }
            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProductionOrderInfo(string fields)
        {
            string retJSON = "";
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;
                BRS07InventoryModel obj = new BRS07InventoryModel();
                retJSON = JsonConvert.SerializeObject(obj.GetProductionOrder(ctx, Convert.ToInt32(fields)));
            }
            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

    }
}