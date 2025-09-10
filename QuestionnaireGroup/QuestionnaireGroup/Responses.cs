using System.Collections.Generic;
using Sage.CRM.WebObject;
using Sage.CRM.Data;
using Sage.CRM.HTML;
using Sage.CRM.Wrapper;
using System;

namespace QuestionnaireGroup
{
    public class QuesGroupMasterAnswerPage : Web
    {
        public override void BuildContents()
        {
            GetTabs();

            // Getting Selected QuesGroupMaster ID
            Record quesGroupRec = FindCurrentRecord("QuestionnaireGroup");
            int quesGroupMasterID = quesGroupRec.GetFieldAsInt("queg_PrimaryQuesGroupMaster");

            if (quesGroupMasterID <= 0)
            {
                AddContent("<p><b>Error:</b> No Questionnaire Group Master selected.</p>");
                return;
            }

            // Get the QuesGroupMaster Name
            Record quesGroupMaster = FindRecord("QuesGroupMaster", "qgm_QuesGroupMasterID=" + quesGroupMasterID);
            string masterName = quesGroupMaster != null ? quesGroupMaster.GetFieldAsString("qgm_Name") : "Unknown";

            AddContent("<h2>Answer Questionnaire for Group: <span style='color: red'>" + masterName + "</span></h2>");

            // Collect linked question IDs
            HashSet<string> linkedQuestionIDs = new HashSet<string>();
            QuerySelect linkQry = new QuerySelect();
            linkQry.SQLCommand = $"SELECT queg_PrimaryQuestionnaireID FROM QuestionnaireGroup WHERE queg_PrimaryQuesGroupMaster = {quesGroupMasterID} AND queg_PrimaryQuestionnaireID IS NOT NULL AND queg_questionChose = 'Y' ";
            linkQry.ExecuteReader();
            while (!linkQry.Eof())
            {
                linkedQuestionIDs.Add(linkQry.FieldValue("queg_PrimaryQuestionnaireID"));
                linkQry.Next();
            }

            // Start ONE unified form
            AddContent(HTML.Form());

            // Client Selector
            string selectedPersonId = Dispatch.ContentField("SelectedPersonId");
            AddContent("<label><b>Select Client:</b></label><br/>");
            AddContent("<select name='SelectedPersonId'>");
            QuerySelect personQry = new QuerySelect();
            personQry.SQLCommand = "SELECT Pers_PersonId, Pers_FirstName, Pers_LastName FROM Person WHERE Pers_Deleted IS NULL AND pers_typeperson = 'Client' AND pers_advisor IS NOT NULL ORDER BY Pers_LastName";
            personQry.ExecuteReader();

            int clientCounter = 0;
            while (!personQry.Eof())
            {
                string personId = personQry.FieldValue("Pers_PersonId");
                string personName = personQry.FieldValue("Pers_FirstName") + " " + personQry.FieldValue("Pers_LastName");
                string selected = (personId == selectedPersonId) ? "selected" : "";
                AddContent($"<option value='{personId}' {selected}>{personName}</option>");
                clientCounter++;
                personQry.Next();
            }
            AddContent("</select>");
            AddContent("<br/><br/>");

            // Save Answers (before displaying questions)
            if (Dispatch.ContentField("SaveAnswers") != null && !string.IsNullOrEmpty(selectedPersonId))
            {
                Record personRec = FindRecord("Person", "Pers_PersonId=" + selectedPersonId);
                int advisorId = personRec.GetFieldAsInt("pers_advisor");


                foreach (var questionID in linkedQuestionIDs)
                {
                    string answer = Dispatch.ContentField("answer_" + questionID);

                    if (!string.IsNullOrEmpty(answer))
                    {
                        // Check if answer already exists
                        QuerySelect checkQry = new QuerySelect();
                        checkQry.SQLCommand = $"SELECT Resp_ResponseTableID FROM ResponseTable " +
                            $"WHERE resp_ClientPerson = {selectedPersonId} " +
                            $"AND resp_primaryquestionID = {questionID} " +
                            $"AND resp_primaryQuesGroupMasterId = {quesGroupMasterID}";
                        checkQry.ExecuteReader();

                        if (!checkQry.Eof())
                        {
                            // Answer exists - Update it
                            int responseID = Convert.ToInt32(checkQry.FieldValue("Resp_ResponseTableID"));
                            Record updateResponse = FindRecord("ResponseTable", "Resp_ResponseTableID=" + responseID);
                            updateResponse.SetField("resp_answer", answer);
                            updateResponse.SaveChanges();
                        }
                        else
                        {
                            // No answers exist for this question insert one
                            Record newResponse = new Record("ResponseTable");
                            newResponse.SetField("resp_ClientPerson", selectedPersonId);
                            newResponse.SetField("resp_primaryquestionID", questionID);
                            newResponse.SetField("resp_primaryAdvisor", advisorId);
                            newResponse.SetField("resp_answer", answer);
                            newResponse.SetField("resp_primaryQuesGroupMasterId", quesGroupMasterID);
                            newResponse.SetField("Resp_UserId", CurrentUser.UserId);
                            newResponse.SaveChanges();
                        }
                    }
                    // Basically if the answer is blank dont delete anything, keep answers as is
                }

                AddContent("<p><b>Answers Saved Successfully!</b></p>");
            }

            // Display Questions
            if (linkedQuestionIDs.Count == 0)
            {
                AddContent("<p><b>No questions linked to this Questionnaire Group Master yet.</b></p>");
            }
            else
            {
                AddContent("<h3>Questions:</h3>");
                AddContent($"<input type='hidden' name='qgm_id' value='{quesGroupMasterID}' />");
                AddContent("<table style='width: 100%; border-spacing: 10px;'>");
                foreach (var questionID in linkedQuestionIDs)
                {
                    QuerySelect questionQry = new QuerySelect();
                    questionQry.SQLCommand = $"SELECT ques_Question FROM Questionnaire WHERE Ques_QuestionnaireID = {questionID}";
                    questionQry.ExecuteReader();

                    if (!questionQry.Eof())
                    {
                        string questionText = questionQry.FieldValue("ques_Question");
                        AddContent($@"
                            <tr>
                                <td style='padding: 4px 10px;'><b>{questionText}</b></td>
                            </tr>
                            <tr>
                                <td style='padding: 4px 10px;'>
                                    <input type='text' name='answer_{questionID}' style='width: 300px;' />
                                </td>
                            </tr>");
                    }
                }
                AddContent("</table>");
            }

            // Submit Button
            AddContent("<p><input type='submit' name='SaveAnswers' value='Save Answers' class='Button' /></p>");
            AddContent("</form>");

            // Additional Info
            AddContent($"<p><b>Total Clients Found:</b> {clientCounter}</p>");
            AddContent($"<p><b>The selected client/ person id is :</b> {selectedPersonId}</p>");
            AddContent($"<p><b>The risk questionnaire you are in is :</b> {quesGroupMasterID}</p>");
        }
    }
}
