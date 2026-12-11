using BaseLibrary.CloudService;
using BRS07Svc.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VAdvantage.DataBase;
using VAdvantage.Logging;
using VAdvantage.Utility;

namespace BRS07Svc.Common
{
    public class CommonSQL
    {
        private static VLogger _log = VLogger.GetVLogger(typeof(CommonSQL).FullName);
        public static DataSet GetMaterialProductCost(int client_Id, int org_Id, int C_AcctSchema_ID, int product_id, int M_ASI_Id,
           Trx trxName, int M_Warehouse_ID)
        {
            string sql = "";
            DataSet cost = new DataSet();
            try
            {
                sql = @"SELECT ROUND(CST.CURRENTCOSTPRICE, 10) AS CURRENTCOSTPRICE,
                               CST.AD_Org_ID, 
                               NVL(CST.M_AttributeSetInstance_ID,0) AS M_AttributeSetInstance_ID,
                               NVL(CST.M_Warehouse_ID , 0) AS M_Warehouse_ID,
                               CST.M_COSTELEMENT_ID,
                               CST.M_CostType_ID,
                               CST.C_ACCTSCHEMA_ID, 
                               CST.CurrentQty
                       FROM M_PRODUCT P   
                       INNER JOIN M_COST CST ON P.M_PRODUCT_ID=CST.M_PRODUCT_ID
                       LEFT JOIN M_PRODUCT_CATEGORY PC ON P.M_PRODUCT_CATEGORY_ID=PC.M_PRODUCT_CATEGORY_ID
                       INNER JOIN C_ACCTSCHEMA ACC ON CST.C_ACCTSCHEMA_ID=ACC.C_ACCTSCHEMA_ID
                       INNER JOIN M_CostType ct ON ct.M_CostType_ID = acc.M_CostType_ID AND ct.M_CostType_ID = cst.M_CostType_ID 
                       INNER JOIN M_COSTELEMENT CE  ON CST.M_COSTELEMENT_ID=CE.M_COSTELEMENT_ID
                       WHERE ((   CASE WHEN PC.COSTINGMETHOD IS NOT NULL  AND PC.COSTINGMETHOD   = 'C'  THEN (SELECT CAST( Cel.M_Ref_Costelement AS INTEGER)
                                                  FROM M_CostElement ced  INNER JOIN M_Costelementline Cel ON Ced.M_Costelement_Id = CAST( Cel.M_Ref_Costelement AS INTEGER)
                                                  WHERE Ced.Ad_Client_Id  =" + client_Id + @" AND Ced.Isactive ='Y' AND ced.CostElementType ='M'
                                                  AND Cel.Isactive ='Y' AND Cel.M_Costelement_Id=PC.M_costelement_id AND ced.CostingMethod  IS NOT NULL )
                                            WHEN PC.COSTINGMETHOD IS NOT NULL  THEN (SELECT M_CostElement_ID FROM M_costelement 
                                                  WHERE COSTINGMETHOD = pc.COSTINGMETHOD AND ad_client_id    = " + client_Id + @" )
                                            WHEN ACC.COSTINGMETHOD IS NOT NULL AND ACC.COSTINGMETHOD   = 'C' THEN (SELECT CAST( Cel.M_Ref_Costelement AS INTEGER)
                                                  FROM M_CostElement ced  INNER JOIN M_Costelementline Cel ON Ced.M_Costelement_Id = CAST( Cel.M_Ref_Costelement AS INTEGER)
                                                  WHERE Ced.Ad_Client_Id  =" + client_Id + @" AND Ced.Isactive ='Y' AND ced.CostElementType ='M'
                                                  AND Cel.Isactive ='Y' AND Cel.M_Costelement_Id= ACC.M_costelement_id AND ced.CostingMethod  IS NOT NULL ) 
                                            ELSE
                                                  (SELECT M_CostElement_ID FROM M_costelement WHERE COSTINGMETHOD = acc.COSTINGMETHOD 
                                                  AND ad_client_id    = " + client_Id + @" ) END) = ce.M_COSTELEMENT_id)
                             AND ((    CASE WHEN PC.COSTINGLEVEL IS NOT NULL  AND PC.COSTINGLEVEL   IN ('A' , 'O' , 'W' , 'D')  THEN " + org_Id + @"
                                            WHEN PC.COSTINGLEVEL IS NOT NULL  AND PC.COSTINGLEVEL   IN ('B' , 'C')  THEN 0 
                                            WHEN ACC.COSTINGLEVEL IS NOT NULL AND ACC.COSTINGLEVEL   IN ('A' , 'O' , 'W' , 'D') THEN " + org_Id + @"
                                            ELSE 0  END) = CST.AD_Org_ID)
                            AND ((     CASE WHEN PC.COSTINGLEVEL IS NOT NULL  AND PC.COSTINGLEVEL   IN ('A' , 'B', 'D')  THEN " + M_ASI_Id + @"
                                            WHEN PC.COSTINGLEVEL IS NOT NULL  AND PC.COSTINGLEVEL   IN ('C' , 'O', 'W')  THEN 0 
                                            WHEN ACC.COSTINGLEVEL IS NOT NULL AND ACC.COSTINGLEVEL   IN ('A' , 'B', 'D') THEN " + M_ASI_Id + @"
                                            ELSE 0   END) = NVL(CST.M_AttributeSetInstance_ID , 0))
                             AND ((     CASE WHEN PC.COSTINGLEVEL IS NOT NULL  AND PC.COSTINGLEVEL   IN ('W' ,'D')  THEN " + M_Warehouse_ID + @"
                                             WHEN PC.COSTINGLEVEL IS NOT NULL  AND PC.COSTINGLEVEL   IN ('A' ,'B' , 'C' ,'O')  THEN 0 
                                             WHEN ACC.COSTINGLEVEL IS NOT NULL AND ACC.COSTINGLEVEL   IN ('W' ,'D') THEN " + M_Warehouse_ID + @"
                                            ELSE 0   END) = NVL(CST.M_Warehouse_ID , 0))
                            AND P.M_PRODUCT_ID      =" + product_id;
                if (C_AcctSchema_ID == 0)
                {
                    sql += " AND CST.C_ACCTSCHEMA_ID = (SELECT c_acctschema1_id FROM ad_clientinfo WHERE ad_client_id = " + client_Id + ")";
                }
                else
                {
                    sql += " AND CST.C_ACCTSCHEMA_ID = " + C_AcctSchema_ID;
                }

                cost = DB.ExecuteDataset(sql, null, trxName);
            }
            catch(Exception ex)
            {
                _log.Info("GetproductCosts : " + sql);
                _log.Log(Level.SEVERE, "Error in getting cost from BRS07-> GetMaterialProductCost", ex);
                throw new ArgumentException("Error in getting cost from BRS07-> GetMaterialProductCost");
            }
            return cost;
        }
    }
}
