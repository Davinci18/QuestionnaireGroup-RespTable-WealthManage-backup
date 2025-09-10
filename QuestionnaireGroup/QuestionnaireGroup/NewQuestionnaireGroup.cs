using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;
using Sage.CRM.Blocks;
using Sage.CRM.Controls;
using Sage.CRM.Data;
using Sage.CRM.HTML;
using Sage.CRM.Utils;
using Sage.CRM.Graphics;

namespace QuestionnaireGroup
{
    public class NewQuestionnaireGroup : DataPageNew
    {

        public NewQuestionnaireGroup()
        : base("QuestionnaireGroup", "queg_QuestionnaireGroupID", "QuestionnaireGroupNewEntry")
        {
            this.SaveMethod = "RunSummaryPage";
            this.UseWorkflow = true;
            this.WorkflowName = "Entity Workflow";
            this.WorkflowState = "NewRecord";
            CancelButton = false;

        }


        public override void BuildContents()
        {
            base.BuildContents();

            string returnUrl = UrlDotNet("QuestionnaireGroup", "RunQuestionnaireGroupListPage") +
                               "&Key0=4&Key4=" + GetContextInfo("User", "User_UserId") +
                               "&F=QuestionnaireGroup&J1=Questionnaire&dotnetdll=QuestionnaireGroup&dotnetfunc=RunQuestionnaireGroupListPage&J=QuestionnaireGroup&T=User";

            AddUrlButton("Cancel", "cancel.gif", returnUrl);


        }


    }
}

