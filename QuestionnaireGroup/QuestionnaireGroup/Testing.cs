using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;
using Sage.CRM.Blocks;
using Sage.CRM.Controls;
using Sage.CRM.Data;
using Sage.CRM.UI;
using Sage.CRM.HTML;
using Sage.CRM.Utils;
using Sage.CRM.Graphics;
using System.ComponentModel;
using Sage.CRM;
using System;
using Sage.CRM.Wrapper;
using System.Linq;


namespace QuestionnaireGroup
{

    public class Testing : Web
    {
        public override void BuildContents()
        {
            GetTabs();

            var LinkRecord = FindCurrentRecord("QuestionnaireGroup");
            int questionnaireID = LinkRecord.GetFieldAsInt("queg_QuestionnaireGroupID");
            int questionId = LinkRecord.GetFieldAsInt("queg_PrimaryQuestionnaireID");
            string userName = LinkRecord.GetFieldAsString("queg_UserId");
            int quesmasterID = LinkRecord.GetFieldAsInt("queg_PrimaryQuesGroupMaster");


            AddContent("The id for this questionnaire group is :" + questionnaireID);
            AddContent("The questionnaire group master id is: " + LinkRecord.GetFieldAsInt("queg_PrimaryQuesGroupMaster"));
            if (questionnaireID <= 0)
            {
                AddContent("<p><b>Error:</b> No questionnaireGroup ID was found or it was invalid.</p>");
                return;
            }

            Record quesGroupMaster = FindRecord("QuesGroupMaster", "qgm_QuesGroupMasterID=" + quesmasterID);
            string questionnaireName = quesGroupMaster != null ? quesGroupMaster.GetFieldAsString("qgm_Name") : "Unknown";

            //To Get already-linked question IDs
            HashSet<string> linkedQuestions = new HashSet<string>();
            QuerySelect linkQry = new QuerySelect();
            linkQry.SQLCommand = $"SELECT queg_PrimaryQuestionnaireID FROM QuestionnaireGroup WHERE queg_PrimaryQuesGroupMaster = {quesmasterID} AND queg_questionChose = 'Y'";
            linkQry.ExecuteReader();

            while (!linkQry.Eof())
            {
                linkedQuestions.Add(linkQry.FieldValue("queg_PrimaryQuestionnaireID"));
                linkQry.Next();
            }

            //Save method handling
            if (Dispatch.ContentField("SaveQuestions") != null)
            {
                // Clear existing links first 
                QuerySelect deleteQry = new QuerySelect();
                deleteQry.SQLCommand = $"DELETE FROM QuestionnaireGroup WHERE queg_PrimaryQuesGroupMaster = {quesmasterID} AND queg_PrimaryQuestionnaireID IS NOT NULL";
                deleteQry.ExecuteReader();

                // Loop through all questions and check which were selected
                QuerySelect questionQry = new QuerySelect();
                questionQry.SQLCommand = "SELECT Ques_QuestionnaireID FROM Questionnaire WHERE Ques_Deleted IS NULL";
                questionQry.ExecuteReader();

                while (!questionQry.Eof())
                {
                    string quesId = questionQry.FieldValue("Ques_QuestionnaireID");
                    string fieldName = "question_" + quesId;

                    if (!string.IsNullOrEmpty(Dispatch.ContentField(fieldName)) && Dispatch.ContentField(fieldName) == "on")
                    {
                        Record newLink = new Record("QuestionnaireGroup");
                        newLink.SetField("queg_QuestionnaireGroupID", questionnaireID);
                        newLink.SetField("queg_PrimaryQuestionnaireID", quesId);
                        newLink.SetField("queg_UserId", userName);
                        newLink.SetField("queg_PrimaryQuesGroupMaster", quesmasterID);
                        newLink.SaveChanges();
                    }

                    questionQry.Next();
                }

                //redirecting after processing is done
                Dispatch.Redirect(UrlDotNet("QuestionnaireGroup", "RunQuestionnaireGroupListPage") +
                   "&Key0=4&Key4=" + GetContextInfo("User", "User_UserId") +
                   "&F=QuestionnaireGroup&J1=Questionnaire&dotnetdll=QuestionnaireGroup&dotnetfunc=RunQuestionnaireGroupListPage&J=QuestionnaireGroup&T=User");

            }

            //Form start
            AddContent("<h2>Select Questions for Questionnaire Group: <span style='color: red'>" + questionnaireName + "</span></h2>");
            AddContent(HTML.Form());
            AddContent($"<input type='hidden' name='questionnaireId' value='{questionnaireID}' />");
            AddContent("<table style='width: 100%; border-spacing: 10px;'>");

            //Display checkboxes
            QuerySelect displayQry = new QuerySelect();
            displayQry.SQLCommand = "SELECT Ques_QuestionnaireID, ques_Question, ques_QuestionType FROM Questionnaire WHERE Ques_Deleted IS NULL ORDER BY ques_QuestionType, ques_Question";
            displayQry.ExecuteReader();

            string lastType = "";

            while (!displayQry.Eof())
            {
                string quesId = displayQry.FieldValue("Ques_QuestionnaireID");
                string quesText = displayQry.FieldValue("Ques_Question");
                string quesType = displayQry.FieldValue("ques_QuestionType");
                string fieldName = "question_" + quesId;

                bool isChecked = linkedQuestions.Contains(quesId);
                string checkbox = $"<input type='checkbox' name='{fieldName}' {(isChecked ? "checked" : "")} />";

                // If the question type changes, show a header row
                if (quesType != lastType)
                {
                    AddContent($@"
                        <tr>
                            <td colspan='2' style='background-color: #f0f8ff; padding: 10px; font-size: 16px; font-weight: bold; border-top: 2px solid #007acc;'>
                            {FormatType(quesType)}
                            </td>
                        </tr>");
                    lastType = quesType;
                }

                // Showing the questions per question type
                AddContent($@"
                    <tr>
                        <td style='padding: 4px 10px;'>{checkbox}</td>
                        <td style='padding: 4px 10px;'>{quesText} (ID: {quesId})</td>
                    </tr>");

                displayQry.Next();
            }


            AddContent("</table>");
            AddContent("<p><input type='submit' name='SaveQuestions' value='Save Selected Questions' class='Button' /></p>");
            AddContent("</form>");
        }

        private string FormatType(string rawType)
        {
            // adding a space before each capital letter to make it neater
            return System.Text.RegularExpressions.Regex.Replace(rawType, "(\\B[A-Z])", " $1");
        }

    }

    }
