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
    public class ClientAna : Web
    {
        public override void BuildContents()
        {
            GetTabs();

            AddContent("<h1>This page could be a page which displays graphs or data about people who answered this Questionnaire.</h1>");


        }
    }

}
