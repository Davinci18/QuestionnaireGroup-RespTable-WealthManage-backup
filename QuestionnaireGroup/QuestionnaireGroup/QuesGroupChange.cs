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
    public class QuesGroupChange : DataPageEdit
    {

        /* Constructor needs EntityName, IdField and ScreenName 
        */
        public QuesGroupChange()
        : base("QuestionnaireGroup", "queg_QuestionnaireGroupID", "QuestionnaireGroupSummaryScreen")
        {
            this.UseEntityTabs = true;
            this.UseWorkflow = true;

            this.CancelMethod = "RunSummaryPage";  // Goes back to summary
            this.SaveMethod = "RunSummaryPage";    // After saving, show summary again
            this.DeleteMethod = "RunQuesGroupDelete";


        }

    }
}