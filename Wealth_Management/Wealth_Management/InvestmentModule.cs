using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;

namespace Wealth_Management
{
    public class InvestmentPage : Web
    {

        public override void BuildContents()
        {
            //Add your content here!      
            GetTabs();

            AddContent("My <strong>Investment</strong> Page");

            AddContent("<BR>");

            //how to show translated values - maybe
            AddContent(Metadata.GetTranslation(Sage.Captions.sFam_GenMessages, "HelloWorld"));

            AddContent("<BR>");

            //how to check sys param values
            AddContent("The Base Currency is: " + Metadata.GetParam(Sage.ParamNames.BaseCurrency));

            AddContent("<BR>");
            AddContent("<BR>");
            AddContent("<BR>");
            AddContent("<BR>");


            AddContent("<h1>Here are the product providers: </h1>");
            AddContent("<BR>");
            AddContent("<BR>");
            Sage.CRM.Controls.List providers = new Sage.CRM.Controls.List("ProviderUserGrid");
            providers.Filter = $"Prov_Deleted IS NULL";
            AddContent(HTML.Form());
            AddContent(HTML.InputHidden("HiddenMode", ((int)Sage.Mode.Save).ToString()));
            AddContent(providers);

            AddContent("<BR>");
            AddContent("<BR>");
            AddContent("<h1>This is where the portfolios can go: </h1>");







        }



    }

}

