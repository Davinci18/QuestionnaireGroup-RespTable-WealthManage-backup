using System;
using System.Collections.Generic;
using System.Text;
using Sage.CRM.WebObject;
using Sage.CRM.Wrapper;

namespace Wealth_Management
{

        public class MyCustomPage : ListPage
        {
            /* Constructor needs EntityName, ListName, IdField, FilterByField, FilterContext and ScreenName 
            */

            public MyCustomPage()
            : base("ResponseTable", "SummaryResponseTableClientProfile", "ResponseFilterBox")
            {
            GetTabs();
            AddContent("This page is to show a list of the <strong>Response</strong> details.");
            }

            public override void AddNewButton()
            {
                string newUrl = UrlDotNet("ResponseTable", "RunNewClient");

                AddUrlButton("New Client", "new.gif", newUrl);
            }


        }



    

}

