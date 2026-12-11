using BaseLibrary.CloudService;
using BRS07Svc.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VAdvantage.DataBase;
using VAdvantage.Logging;
using VAdvantage.Model;
using VAdvantage.Utility;

namespace BRS07Svc.Model
{
    public class BRS07ModelValidator : ModelValidator
    {
        int AD_Client_ID = 0;
        private static VLogger _log = VLogger.GetVLogger(typeof(BRS07ModelValidator).FullName);
        public void BindModelAction(PO po)
        {
            if (po is MInventory)
            {
                po.ModelAction = new BRS07MInventory(po);
            }
        }

        public string DocValidate(PO po, int docTiming)
        {
            string message = string.Empty;
            if (po is MInventory)
            {
                if (ModelValidatorVariables.DOCTIMING_AFTER_COMPLETE == docTiming)
                {
                    MInventory inventory = ((MInventory)po);
                    MDocType dt = MDocType.Get(inventory.GetCtx(), inventory.GetC_DocType_ID());
                    if (inventory.IsInternalUse() && Util.GetValueOfBool(dt.Get_Value("BRS07_IsProductionConsumption"))
                        && Util.GetValueOfInt(inventory.Get_Value("VAMFG_M_WorkOrder_ID")) > 0
                        && Util.GetValueOfInt(inventory.Get_Value("M_Product_ID")) > 0)
                    {
                        // Get the current cost of the product in the inventory
                        DataSet dsCost = CommonSQL.GetMaterialProductCost(inventory.GetAD_Client_ID(), inventory.GetAD_Org_ID(), 0,
                            Util.GetValueOfInt(inventory.Get_Value("M_Product_ID")),
                            Util.GetValueOfInt(inventory.Get_Value("M_AttributeSetInstance_ID")),
                            inventory.Get_Trx(), inventory.GetM_Warehouse_ID());

                        string sql = $@"SELECT SUM(il.qtyinternaluse * COALESCE(NULLIF(il.postcurrentcostprice, 0), il.currentcostprice)) AS avg_cost 
                                        FROM m_inventory i 
                                        INNER JOIN m_inventoryline il ON (i.M_Inventory_ID = il.m_inventory_id) 
                                        WHERE i.M_Inventory_ID = {inventory.GetM_Inventory_ID()}";
                        decimal avgLineCost = Util.GetValueOfDecimal(DB.ExecuteScalar(sql, null, inventory.Get_Trx()));
                        if (avgLineCost == 0)
                        {
                            inventory.SetProcessMsg("Component Cost not found");
                        }

                        if (dsCost != null && dsCost.Tables.Count > 0 && dsCost.Tables[0].Rows.Count > 0)
                        {
                            _log.Log(Level.INFO, $@" Avg Line Cost from line = {avgLineCost},
                                    FG Current Cost = {Util.GetValueOfDecimal(dsCost.Tables[0].Rows[0]["CURRENTCOSTPRICE"])}
                                    FG Current Qty = {Util.GetValueOfDecimal(dsCost.Tables[0].Rows[0]["CurrentQty"])}
                                    FG M_CostElement_ID = {Util.GetValueOfInt(dsCost.Tables[0].Rows[0]["M_CostElement_ID"])}");

                            sql = $@"UPDATE M_Cost SET CurrentCostPrice = ROUND(CurrentCostPrice + ({avgLineCost} /
                                        NULLIF({Util.GetValueOfDecimal(dsCost.Tables[0].Rows[0]["CurrentQty"])}, 0)), 10)
                                     WHERE M_Product_ID = {Util.GetValueOfInt(inventory.Get_Value("M_Product_ID"))}
                                            AND M_AttributeSetInstance_ID = {Util.GetValueOfInt(dsCost.Tables[0].Rows[0]["M_AttributeSetInstance_ID"])}
                                            AND AD_Org_ID = {Util.GetValueOfInt(dsCost.Tables[0].Rows[0]["AD_Org_ID"])}
                                            AND M_Warehouse_ID = {Util.GetValueOfInt(dsCost.Tables[0].Rows[0]["M_Warehouse_ID"])}
                                            AND M_CostElement_ID = {Util.GetValueOfInt(dsCost.Tables[0].Rows[0]["M_CostElement_ID"])}
                                            AND M_CostType_ID = {Util.GetValueOfInt(dsCost.Tables[0].Rows[0]["M_CostType_ID"])}
                                            AND C_ACCTSCHEMA_ID = {Util.GetValueOfInt(dsCost.Tables[0].Rows[0]["C_ACCTSCHEMA_ID"])}";
                            int no = DB.ExecuteQuery(sql, null, inventory.Get_Trx());
                            if (no <= 0)
                            {
                                message = "Cost not updated for the FG Product in the inventory - " + inventory.GetDocumentNo();
                                inventory.SetProcessMsg(message);
                            }
                        }
                    }
                }
                return message;
            }
            return message;
        }

        public int GetAD_Client_ID()
        {
            return AD_Client_ID;
        }

        public void Initialize(ModelValidationEngine engine, int ClientId)
        {
            AD_Client_ID = ClientId;
            engine.AddDocValidate(X_M_Inventory.Table_Name, this);
        }

        public string Login(int AD_Org_ID, int AD_Role_ID, int AD_User_ID)
        {
            return "";
        }

        public string ModelChange(PO po, int changeType)
        {
            return "";
        }
    }
}
