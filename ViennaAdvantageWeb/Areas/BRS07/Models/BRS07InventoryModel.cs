using CoreLibrary.DataBase;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using VAdvantage.Logging;
using VAdvantage.Model;
using VAdvantage.Utility;

namespace BRS07.Models
{
    public class BRS07InventoryModel
    {
        private static VLogger log = VLogger.GetVLogger(typeof(BRS07InventoryModel).FullName);

        public Dictionary<string, object> GetDocumentTypeInfo(Ctx ctx, int C_DocType_ID)
        {
            Dictionary<string, object> DocumentDetail = new Dictionary<string, object>();
            MDocType docType = MDocType.Get(ctx, C_DocType_ID);
            DocumentDetail.Add("BRS07_IsProductionConsumption", Util.GetValueOfBool(docType.Get_Value("BRS07_IsProductionConsumption")));
            return DocumentDetail;
        }

        public Dictionary<string, object> GetProductionOrder(Ctx ctx, int VAMFG_M_WorkOrder_ID)
        {
            Dictionary<string, object> DocumentDetail = new Dictionary<string, object>();
            string sql = $@"SELECT wo.VAMFG_M_WorkOrder_ID, wo.DocumentNo, wo.M_Product_ID, wo.M_AttributeSetInstance_ID 
                            FROM VAMFG_M_WorkOrder wo
                            WHERE wo.VAMFG_M_WorkOrder_ID = {VAMFG_M_WorkOrder_ID}";
            DataSet dsWorkOrder = DB.ExecuteDataset(sql, null, null);
            if (dsWorkOrder != null && dsWorkOrder.Tables.Count > 0 && dsWorkOrder.Tables[0].Rows.Count > 0)
            {
                DocumentDetail.Add("M_Product_ID", Util.GetValueOfInt(dsWorkOrder.Tables[0].Rows[0]["M_Product_ID"]));
                DocumentDetail.Add("M_AttributeSetInstance_ID", Util.GetValueOfInt(dsWorkOrder.Tables[0].Rows[0]["M_AttributeSetInstance_ID"]));
                DocumentDetail.Add("VAMFG_M_WorkOrder_ID", Util.GetValueOfInt(dsWorkOrder.Tables[0].Rows[0]["VAMFG_M_WorkOrder_ID"]));
            }
            return DocumentDetail;
        }
    }
}