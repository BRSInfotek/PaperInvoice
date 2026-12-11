/** 
  *    Sample Class for Callout
       BRS07--> refers to Module Prefix Code
  */
/*Module Name space initialization*/
; BRS07 = window.BRS07 || {};

; (function (BRS07, $) {

    var Level = VIS.Logging.Level;
    var Util = VIS.Utility.Util;

    //1
    /* Sample Start */


    /**
    *  Callout Class
      -   must call this function
             VIS.CalloutEngine.call(this, [className]);
    */
    function BRS07CalloutInventory() {
        VIS.CalloutEngine.call(this, "BRS07.BRS07CalloutInventory"); // must call base class (CalloutEngine)
    };
    /**
     * Inherit CalloutEngine Class 
     *VIS.Utility.inheritPrototype([Callout class Name], VIS.CalloutEngine)
     */
    VIS.Utility.inheritPrototype(BRS07CalloutInventory, VIS.CalloutEngine);//must inheirt Base class CalloutEngine



    BRS07CalloutInventory.prototype.GetDocTypeDetail = function (ctx, windowNo, mTab, mField, value, oldValue) {
        if (this.isCalloutActive() || value == null || value.toString() == "") {
            return "";
        }
        this.setCalloutActive(true);
        try {
            var paramString = value.toString();
            var dr = VIS.dataContext.getJSONRecord("BRS07Inventory/GetDocumentTypeInfo", paramString);
            if (dr != null) {
                mTab.setValue("BRS07_IsProductionConsumption", Util.getValueOfBoolean(dr["BRS07_IsProductionConsumption"]));
            }
            this.setCalloutActive(false);
        }
        catch (err) {
            this.setCalloutActive(false);
            if (dr != null) {
                dr = null;
            }
            this.log.log(Level.SEVERE, "", err);
            return err.message;
        }
        ctx = windowNo = mTab = mField = value = oldValue = null;
        return "";
    };


    BRS07CalloutInventory.prototype.setProductionOrderDetail = function (ctx, windowNo, mTab, mField, value, oldValue) {
        if (this.isCalloutActive() || value == null || value.toString() == "") {
            mTab.setValue("M_Product_ID", null);
            mTab.setValue("M_AttributeSetInstance_ID", null);
            return "";
        }
        this.setCalloutActive(true);
        try {
            var paramString = value.toString();
            var dr = VIS.dataContext.getJSONRecord("BRS07Inventory/GetProductionOrderInfo", paramString);
            if (dr != null) {
                mTab.setValue("M_Product_ID", Util.getValueOfInt(dr["M_Product_ID"]));
                mTab.setValue("M_AttributeSetInstance_ID", Util.getValueOfInt(dr["M_AttributeSetInstance_ID"]));
            }
            this.setCalloutActive(false);
        }
        catch (err) {
            this.setCalloutActive(false);
            if (dr != null) {
                dr = null;
            }
            this.log.log(Level.SEVERE, "", err);
            return err.message;
        }
        ctx = windowNo = mTab = mField = value = oldValue = null;
        return "";
    };

    BRS07.Model = BRS07.Model || {};
    BRS07.Model.BRS07CalloutInventory = BRS07CalloutInventory;

})(BRS07, jQuery);