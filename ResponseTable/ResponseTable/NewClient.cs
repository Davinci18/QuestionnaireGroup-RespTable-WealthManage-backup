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
    public class NewClient : DataPageNew
    {
        /* Constructor needs EntityName, IdField and ScreenName 
        */
        public NewClient()
        : base("Client", "Cli_ClientID", "ClientNewEntry")
        {
            this.SaveMethod = "RunResponseNew";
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