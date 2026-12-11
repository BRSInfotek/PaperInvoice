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
    public class BRS07MInventory : ModelActions
    {
        private MInventory mInventory;
        private static VLogger _log = VLogger.GetVLogger(typeof(BRS07MInventory).FullName);
        public BRS07MInventory(PO inventory)
        {
            mInventory = (MInventory)inventory;
        }

        /**
         * before save method
         */
        public override bool BeforeSave(bool newRecord, out bool skipBase)
        {
            skipBase = false;
            return true;
        }

        public override bool AfterSave(bool newRecord, bool success, out bool skipBase)
        {
            skipBase = false;
            if (!success)
            {
                return success;
            }
            return true;
        }

        public override Ctx GetCtx()
        {
            throw new NotImplementedException();
        }

        public override Trx GetTrx()
        {
            throw new NotImplementedException();
        }
    }
}
