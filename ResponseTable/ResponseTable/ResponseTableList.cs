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


namespace ResponseTable
{
    public class ResponseDetails : ListPage
    {
        /* Constructor needs EntityName, ListName, IdField, FilterByField, FilterContext and ScreenName 
        */
        public ResponseDetails()
        : base("ResponseTable", "ResponseTableUserGrid", "ResponseFilterBox")
        {

            AddContent("This page is to show a list of the <strong>Response</strong> details.");
        }

        public override void AddNewButton()
        {
            string newUrl = UrlDotNet("ResponseTable", "RunResponseNew");

            AddUrlButton("New", "new.gif", newUrl);
        }





    }
}
