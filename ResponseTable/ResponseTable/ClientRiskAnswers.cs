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
    public class RiskAnswers : DataPage
    {
        private string _clientId;

        public RiskAnswers()
            : base("", "", "")
        {

            GetTabs();
            _clientId = GetContextInfo("ResponseTable", fieldname: "resp_ClientPerson");
            ContinueButton = false;

            var ResponseRecord = FindCurrentRecord("ResponseTable");
            
            int ResponseClientID = ResponseRecord.GetFieldAsInt("resp_ClientPerson");

            QuerySelect query = new QuerySelect();
            query.SQLCommand = "SELECT Pers_FirstName FROM Person WHERE Pers_PersonId =" + ResponseClientID;
            query.ExecuteReader(); // Runs the query against the database

            string ClientName = query.FieldValue("Pers_FirstName").ToString();
            AddContent("<h1>Here are all <span style='color: red; font-weight: bold; font-size: 24px;'>" + ClientName + "</span> answers: </h1>");


            AddContent(HTML.Form());
            AddContent(HTML.InputHidden("HiddenMode", ((int)Sage.Mode.Save).ToString()));
        }

        public override void BuildContents()
        {
            HorizontalPanel listPannel = new HorizontalPanel();
            List ResponseQuestionList = new List("Specific Response Summary");
            ResponseQuestionList.Filter = $"resp_ClientPerson = {_clientId} AND resp_primaryQuesGroupMasterID IS NOT NULL";
            ResponseQuestionList.PadBottom = false;
            ResponseQuestionList.RowsPerScreen = 10;
            listPannel.Add(ResponseQuestionList);
            listPannel.AddAttribute(name: "width", "100%");
            AddContent(listPannel);


            base.BuildContents();
        }

    }
}


