using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;
using Sage.CRM.Blocks;
using Sage.CRM.Controls;
using Sage.CRM.Data;
using Sage.CRM.HTML;
using Sage.CRM.Utils;
using Sage.CRM.Graphics;
using System;

namespace QuestionnaireGroup
{
    public class QuesGroupDelete : Web
    {
        public override void BuildContents()
        {
            string id = GetContextInfo("QuestionnaireGroup", "queg_QuestionnaireGroupID");

            if (!string.IsNullOrEmpty(id))
            {
                Record product = FindCurrentRecord("QuestionnaireGroup");

                if (product != null)
                {
                    product.DeleteRecord = true;
                    product.SaveChanges();
                }

            }

            Dispatch.Redirect(UrlDotNet("QuestionnaireGroup", "RunQuestionnaireGroupListPage") +
               "&Key0=4&Key4=" + GetContextInfo("User", "User_UserId") +
               "&F=QuestionnaireGroup&J1=Questionnaire&dotnetdll=QuestionnaireGroup&dotnetfunc=RunQuestionnaireGroupListPage&J=QuestionnaireGroup&T=User");

        }



    }
}




