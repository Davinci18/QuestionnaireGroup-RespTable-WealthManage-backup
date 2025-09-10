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
using System.Security.Policy;
using System;
using Sage.CRM.Wrapper;


namespace QuestionnaireGroup
{
    public class QuestionnaireGroupListPage : ListPage
    {

        public QuestionnaireGroupListPage()
        : base("QuestionnaireGroup", "QuestionnaireGroupUserGrid", "QuestionnaireGroupFilterBox")
        {

            AddContent("This page is to show a list of the <strong>Questionnaire Group</strong> details.");
        }

        public override void AddNewButton()
        {
            string newUrl = UrlDotNet("QuestionnaireGroup", "RunNewQuestionnaireGroup");

            AddUrlButton("Select Questionnaire Group", "new.gif", newUrl);

            string newUrls = UrlDotNet("QuestionnaireGroup", "RunCreateNewQuesMaster");

            AddUrlButton("Create new ques group master", "new.gif", newUrls);
        }




    }
}
