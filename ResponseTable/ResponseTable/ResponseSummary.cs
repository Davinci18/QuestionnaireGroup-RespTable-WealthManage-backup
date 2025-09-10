using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;
using Sage.CRM.Blocks;
using Sage.CRM.Controls;
using Sage.CRM.Data;
using Sage.CRM.HTML;
using Sage.CRM.Utils;
using Sage.CRM.Graphics;
using Sage.CRM.UI;

namespace ResponseTable
{
    public class ResponseSummary : DataPage
    {
        /* Constructor needs EntityName, IdField and ScreenName */
        public ResponseSummary()
        : base("ResponseTable", "Resp_ResponseTableID", "ResponseTableSummaryScreen")
        {
            this.UseEntityTabs = true;
            this.UseWorkflow = true;

            this.EditMethod = "RunResponseChange";
            ContinueButton = false;
            
        }

        public override void BuildContents()
        {

            base.BuildContents();


            // Continue Button
            string returnUrlMainSumPage = UrlDotNet("ResponseTable", "RunResponseView") +
                               "&Key0=4&Key4=" + GetContextInfo("User", "User_UserId") +
                               "&dotnetdll=ResponseTable&dotnetfunc=RunResponseView&J=ResponseTable&T=User";
            AddUrlButton("Continue", "continue.gif", returnUrlMainSumPage);

            

        }
    }
}
