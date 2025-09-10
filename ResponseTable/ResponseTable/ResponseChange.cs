using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;
using Sage.CRM.Blocks;
using Sage.CRM.Controls;
using Sage.CRM.Data;
using Sage.CRM.HTML;
using Sage.CRM.Utils;
using Sage.CRM.Graphics;

namespace ResponseTable
{
    public class ResponseChange : DataPageEdit
    {

        /* Constructor needs EntityName, IdField and ScreenName 
        */
        public ResponseChange()
        : base("ResponseTable", "Resp_ResponseTableID", "ResponseTableSummaryScreen")
        {
            this.UseEntityTabs = true;
            this.UseWorkflow = true;

            this.CancelMethod = "RunResponseSummary";  // Goes back to summary
            this.SaveMethod = "RunResponseSummary";    // After saving, show summary again
            this.DeleteMethod = "RunResponseDelete";


        }

    }
}