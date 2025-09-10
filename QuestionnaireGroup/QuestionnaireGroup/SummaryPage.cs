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

namespace QuestionnaireGroup
{
    public class SummaryPage : DataPage
    {
        /* Constructor needs EntityName, IdField and ScreenName */
        public SummaryPage()
        : base("QuestionnaireGroup", "queg_QuestionnaireGroupID", "QuestionnaireGroupSummaryScreen")
        {
            this.UseEntityTabs = true;
            this.UseWorkflow = true;

            this.EditMethod = "RunQuesGroupChange";
            ContinueButton = false;
        }

        public override void BuildContents()
        {

            base.BuildContents();

            // Continue Button
            string returnUrlMainSumPage = UrlDotNet("QuestionnaireGroup", "RunQuestionnaireGroupListPage") +
                               "&Key0=4&Key4=" + GetContextInfo("User", "User_UserId") +
                               "&F=QuestionnaireGroup&J1=Questionnaire&dotnetdll=QuestionnaireGroup&dotnetfunc=RunQuestionnaireGroupListPage&J=QuestionnaireGroup&T=User";
            AddUrlButton("Continue", "continue.gif", returnUrlMainSumPage);
           
        }
    }
}
