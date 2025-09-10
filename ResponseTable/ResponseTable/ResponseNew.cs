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
    public class ResponseNew : DataPageNew
    {
        /* Constructor needs EntityName, IdField and ScreenName 
        */
        public ResponseNew()
        : base("ResponseTable", "Resp_ResponseTableID", "ResponseTableNewEntry")
        {
            this.SaveMethod = "RunResponseSummary";
            this.UseWorkflow = true;
            this.WorkflowName = "Entity Workflow";
            this.WorkflowState = "NewRecord";
            CancelButton = false;

        }


        public override void BuildContents()
        {
            base.BuildContents();

            string returnUrl = UrlDotNet("ResponseTable", "RunResponseView") +
                               "&Key0=4&Key4=" + GetContextInfo("User", "User_UserId") +
                               "&dotnetdll=ResponseTable&dotnetfunc=RunResponseView&J=ResponseTable&T=User";

            AddUrlButton("Cancel", "cancel.gif", returnUrl);


        }


    }
}   
        /*public override void AfterSave(EntryGroup screen)
        {
            base.AfterSave(screen);

            // Safely get the Response ID from context
            var responseId = GetContextInfo("ResponseTable", "Resp_ResponseTableID");

            string redirectUrl = UrlDotNet("ResponseTable", "RunFullQuestionnaireEntry") +
                                 "&Key37=" + responseId +
                                 "&dotnetdll=ResponseTable&dotnetfunc=RunFullQuestionnaireEntry";

            Dispatch.Redirect(redirectUrl);
        }*/
