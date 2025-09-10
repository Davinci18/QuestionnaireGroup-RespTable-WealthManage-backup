using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;
using Sage.CRM.Blocks;
using Sage.CRM.Controls;
using Sage.CRM.Data;
using Sage.CRM.HTML;
using Sage.CRM.Utils;
using Sage.CRM.Graphics;
using System.ComponentModel;
using System;
using Sage.CRM.Wrapper;

namespace QuestionnaireGroup
{
    public class CustomQuestions : ListPage
    {
        public CustomQuestions()
        : base("Questionnaire", "QuestionnaireUserGrid", "QuestionnaireFilterBox")
        {


        }

        public override void BuildContents()
        {

            try
            {
                var LinkRecord = FindCurrentRecord("QuestionnaireGroup");
                int questionnaireID = LinkRecord.GetFieldAsInt("queg_QuestionnaireGroupID");
                int questionId = LinkRecord.GetFieldAsInt("queg_PrimaryQuestionnaireID");
                string userName = LinkRecord.GetFieldAsString("queg_UserId");
                int quesmasterID = LinkRecord.GetFieldAsInt("queg_PrimaryQuesGroupMaster");



                //The code below is to create an entry screen where we can grab the ID from another entity
                Record masterRec = FindRecord("QuesGroupMaster", "qgm_QuesGroupMasterID =" + quesmasterID);

                EntryGroup masterScreen = new EntryGroup("QuesGroupMasterNewEntry");
                masterScreen.Add(new Entry("qgm_QuesGroupMasterID") { Caption = "Ques Group Master ID" });
                masterScreen.Fill(masterRec);

                AddContent(masterScreen.ToHtml());

                AddContent("<br><br>");

                var masterID = quesmasterID;

                var myCheckBox = new GridColCheckBox("queg_questionChose");
                myCheckBox.ReadOnly = false;
                ResultsGrid.Add(myCheckBox);


                base.BuildContents();

            }

            catch (Exception ex)
            {
                AddError(ex.Message);
            }
        }


    }
}
