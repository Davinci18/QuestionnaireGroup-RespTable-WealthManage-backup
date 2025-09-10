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

namespace ResponseTable
{
    public class FullQuestionnaireEntry : Web
    {
        public FullQuestionnaireEntry() { }

        public override void BuildContents()
        {
            if (Dispatch.ContentField("save") == "Save All Answers")
            {
                HandleSave(); // Save and redirect
                return; // Stop further content rendering
            }

            ShowForm(); // Render form normally
        }

        private void HandleSave()
        {
           
            var ResponseRecord = FindCurrentRecord("ResponseTable");

            int ResponseClientID = ResponseRecord.GetFieldAsInt("resp_primaryclientID");
            int ResponseUserId = ResponseRecord.GetFieldAsInt("Resp_UserId");
            int ResponsePersonId = ResponseRecord.GetFieldAsInt("resp_primaryPersonId");
            //string responseRegion = ResponseRecord.GetFieldAsString("resp_region");
            //string responseAnswerComplete = ResponseRecord.GetFieldAsString("resp_AnswerComplete");

            QuerySelect questionQry = new QuerySelect();
            questionQry.SQLCommand = "SELECT * FROM Questionnaire WHERE Ques_Deleted IS NULL";
            questionQry.ExecuteReader();

            while (!questionQry.Eof())
            {
                string questionId = questionQry.FieldValue("Ques_QuestionnaireID");
                string answer = Dispatch.ContentField("question_" + questionId);

                if (!string.IsNullOrWhiteSpace(answer))
                {
                    Record response = new Record("ResponseTable");
                    response.SetField("resp_primaryquestionID", questionId);
                    response.SetField("resp_answer", answer);
                    response.SetField("Resp_UserId", ResponseUserId);
                    //response.SetField("resp_region", responseRegion);
                    //response.SetField("resp_AnswerComplete", responseAnswerComplete);
                    response.SetField("resp_primaryPersonId", ResponsePersonId);
                    response.SetField("resp_primaryclientID", ResponseClientID);
                    response.SaveChanges();
                }

                questionQry.Next();
            }

            //redirecting after processing is done
            Dispatch.Redirect(UrlDotNet("ResponseTable", "RunResponseView") +
               "&Key0=4&Key4=" + GetContextInfo("User", "User_UserId") +
               "&dotnetdll=ResponseTable&dotnetfunc=RunResponseView&J=ResponseTable&T=User");
        }

        private void ShowForm()
        {

            GetTabs();
            var ResponseRecord = FindCurrentRecord("ResponseTable");

            int ResponseClientID = ResponseRecord.GetFieldAsInt("resp_primaryclientID");
            Record clientRecord = FindRecord("Client", "Cli_ClientID=" + ResponseClientID);
            string clientName = clientRecord.GetFieldAsString("Cli_Name");

            //string responseRegion = ResponseRecord.GetFieldAsString("resp_region");
            //string responseAnswerComplete = ResponseRecord.GetFieldAsString("resp_AnswerComplete");

            int ResponseUserId = ResponseRecord.GetFieldAsInt("Resp_UserId");
            Record userRecord = FindRecord("Users", "User_UserId=" + ResponseUserId);
            string userName = userRecord.GetFieldAsString("User_FirstName");

            int ResponsePersonId = ResponseRecord.GetFieldAsInt("resp_primaryPersonId");
            Record PersonRecord = FindRecord("Person", "Pers_personId=" + ResponsePersonId);
            string personName = PersonRecord.GetFieldAsString("Pers_FirstName");

            AddContent("<h2>Answer the Questionnaire</h2>");
            AddContent(HTML.Form());
            AddContent("<table style='width: 100%; border-spacing: 10px;'>");

            QuerySelect displayQry = new QuerySelect();
            displayQry.SQLCommand = "SELECT * FROM Questionnaire WHERE Ques_Deleted IS NULL";
            displayQry.ExecuteReader();

            while (!displayQry.Eof())
            {
                string questionText = displayQry.FieldValue("ques_Question");
                string questionId = displayQry.FieldValue("Ques_QuestionnaireID");

                AddContent($@"
                    <tr>
                        <td style='width: 20%; font-weight: bold;'>{questionText}</td>
                        <td>
                            <input type='text' name='question_{questionId}' style='width: 300px;' />
                        </td>
                    </tr>");

                displayQry.Next();
            }

            AddContent("</table><br>");
            AddContent("<input type='submit' name='save' value='Save All Answers' style='padding: 10px 20px; font-size: 16px;' />");
            AddContent("</form>");
        }
    }
}
