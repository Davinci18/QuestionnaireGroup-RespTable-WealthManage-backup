using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;
using Sage.CRM.Wrapper;

namespace Wealth_Management
{
    public class RiskPage : Web
    {
        public override void BuildContents()
        {
            //Add your content here!      
            GetTabs();
            var something = GetContextInfo("Session", "Session_Number");
            AddContent("something" + something);
            AddContent("<BR>");
            AddContent("My <strong>Risk</strong> Page");

            AddContent("<BR>");

            //how to show translated values - maybe
            AddContent(Metadata.GetTranslation(Sage.Captions.sFam_GenMessages, "HelloWorld"));

            AddContent("<BR>");

            //how to check sys param values
            AddContent("The Base Currency is: " + Metadata.GetParam(Sage.ParamNames.BaseCurrency));

            AddContent("<BR>");

            //This is a sage crm list which can not be designed much
            Sage.CRM.Controls.List myList = new Sage.CRM.Controls.List("QuestionnaireUserGrid");
            myList.Filter = $"Ques_Deleted IS NULL AND ques_QuestionType = 'RiskProfiling'";
            AddContent(HTML.Form());
            AddContent(HTML.InputHidden("HiddenMode", ((int)Sage.Mode.Save).ToString()));
            AddContent(myList);

            AddContent("<BR>");
            AddContent("<BR>");

            //This is a custom list which can be designed and changed
            /*Sage.CRM.Data.QuerySelect query = new Sage.CRM.Data.QuerySelect();
            query.SQLCommand = "SELECT Ques_QuestionnaireID, ques_Question, ques_QuestionType FROM Questionnaire WHERE ques_QuestionType = 'RiskProfiling' AND Ques_Deleted IS NULL";
            query.ExecuteReader();

            string question = UrlDotNet("Questionnaire", "RunQuestionnaireListPage");

            StringBuilder tableHtml = new StringBuilder();
            tableHtml.Append("<table border='5' width='80%'><tr><th>ID</th><th>Question</th><th>Type</th></tr>");
            // Generate the URL once
            while (!query.Eof())
            {
                string questionID = query.FieldValue("Ques_QuestionnaireID");
                string questionText = query.FieldValue("ques_Question");
                string questionType = query.FieldValue("ques_QuestionType");

                tableHtml.Append("<tr>");
                tableHtml.Append("<td>" + questionID + "</td>");
                // Link the Question Name to your existing Questionnaire Page URL
                tableHtml.Append("<td><a href='" + question + "'>" + questionText + "</a></td>");
                tableHtml.Append("<td>" + questionType + "</td>");
                tableHtml.Append("</tr>");

                query.Next();
            }

            tableHtml.Append("</table>");

            AddContent(tableHtml.ToString());*/

            //buttons maybe for navigation
            //only the questions page
            string questions = UrlDotNet("Questionnaire", "RunQuestionnaireListPage")
                   + "&Key4=" + CurrentUser.UserId + "&J=Questionnaire&T=User";
            AddUrlButton("Questions Page", "new.gif", questions);


            //this goes to the questionnaires a company has chosen
            string questionnaire = UrlDotNet("CompanyQuestionLink", "RunCompanyQuestionList")
                     + "&Key4=" + CurrentUser.UserId
                     + "&J=CompanyQuestionLink&T=User";
            AddUrlButton("Questionnaire Page", "new.gif", questionnaire);


            string questionnaireGroup = UrlDotNet("QuestionnaireGroup", "RunQuestionnaireGroupListPage")
                          + "&Key4=" + CurrentUser.UserId
                          + "&J=QuestionnaireGroup&T=User";
            AddUrlButton("Takes you to QuestionnaireGroup", "new.gif", questionnaireGroup);

            AddContent("<BR>");
            AddContent("<BR>");
            AddContent("<BR>");
            AddContent("<BR>");

            AddContent("<h1>Here are the questionnaires companies have chosen: </h1>");
            Sage.CRM.Controls.List questionnaires = new Sage.CRM.Controls.List("CompanyQuesLinkList");
            AddContent(HTML.Form());
            AddContent(HTML.InputHidden("HiddenMode", ((int)Sage.Mode.Save).ToString()));
            AddContent(questionnaires);

            

        }
    }
}
