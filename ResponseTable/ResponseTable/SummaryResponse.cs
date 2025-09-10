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
using Sage.CRM.UI;


namespace ResponseTable
{
    public class SummaryResponse : ListPage
    {
        /* Constructor needs EntityName, ListName, IdField, FilterByField, FilterContext and ScreenName 
        */
        private string _clientId;
        public SummaryResponse()
        : base("ResponseTable", "Specific Response Summary", "ResponseFilterBox")
        {
            
            _clientId = GetContextInfo("ResponseTable", fieldname: "resp_ClientPerson");
            AddContent("This page is to show a list of the <strong>Response</strong> details.");
            
        }

        public override void AddNewButton()
        {
            string newUrl = UrlDotNet("ResponseTable", "RunResponseNew");

            AddUrlButton("New", "new.gif", newUrl);
        }

       public override void BuildContents()
        {
            
            HorizontalPanel listPannel = new HorizontalPanel();
            List ResponseQuestionList = new List("Specific Response Summary");
            ResponseQuestionList.Filter = $"resp_ClientPerson = {_clientId}";
            ResponseQuestionList.PadBottom = false;
            ResponseQuestionList.RowsPerScreen = 3;
            listPannel.Add(ResponseQuestionList);
            listPannel.AddAttribute(name: "width", "100%");
            AddContent(listPannel);


            base.BuildContents();
        }



    }
}
